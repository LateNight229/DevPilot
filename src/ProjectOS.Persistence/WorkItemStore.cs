using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;

namespace ProjectOS.Persistence;

internal sealed partial class WorkItemStore(WorkspaceDbContext db, TimeProvider clock)
    : IWorkspaceWriteHandler<CommitWorkItemChange>
{
    public async Task<JsonElement> HandleAsync(CommitWorkItemChange command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var change = request.Change;
        if (request.ProjectId == Guid.Empty || request.DeviceId == Guid.Empty || request.CorrelationId == Guid.Empty ||
            change is null || change.Id == Guid.Empty || request.ExpectedWorkspaceRevision < 0)
        {
            throw new WorkItemWriteException("Work item command identity or revision is invalid.");
        }

        var workspace = request.WorkspaceId.ToString("D");
        var project = request.ProjectId.ToString("D");
        var device = request.DeviceId.ToString("D");
        var id = change.Id.ToString("D");
        var now = clock.GetUtcNow().ToUnixTimeMilliseconds();

        await RequireAsync($"""
            SELECT EXISTS (
                SELECT 1 FROM project p
                JOIN workspace w ON w.id = p.workspace_id
                JOIN device d ON d.workspace_id = w.id
                WHERE p.id = {project} AND w.id = {workspace} AND d.id = {device} AND d.revoked_at IS NULL
                    AND p.lifecycle <> 'Archived' AND w.revision = {request.ExpectedWorkspaceRevision}
            ) AS Value
            """, "The project or device is unavailable, or the workspace revision changed.", cancellationToken)
            .ConfigureAwait(false);

        string kind;
        string? before = null;
        string after;
        try
        {
            switch (change)
            {
                case AddMilestone milestone:
                    kind = "Milestone";
                    var goal = milestone.GoalId?.ToString("D");
                    if (goal is not null)
                    {
                        await RequireAsync($"""
                            SELECT EXISTS (SELECT 1 FROM goal WHERE id = {goal} AND project_id = {project}
                                AND retired_at IS NULL) AS Value
                            """, "The goal is unavailable in the project.", cancellationToken).ConfigureAwait(false);
                    }

                    var milestoneCode = Code(milestone.Code, milestone.Title);
                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        INSERT INTO work_node(id, project_id, kind, created_at) VALUES ({id}, {project}, 'Milestone', {now});
                        INSERT INTO milestone(id, project_id, goal_id, code, title, deliverable)
                        VALUES ({id}, {project}, {goal}, {milestoneCode}, {milestone.Title}, {milestone.Deliverable});
                        """, cancellationToken).ConfigureAwait(false);
                    after = JsonSerializer.Serialize(new { request.ProjectId, milestone.GoalId, Revision = 0 });
                    break;

                case AddPhase phase:
                    kind = "Phase";
                    if (string.IsNullOrWhiteSpace(phase.Name))
                    {
                        throw new WorkItemWriteException("A phase name is required.");
                    }

                    var phaseMilestone = phase.MilestoneId.ToString("D");
                    await RequireMilestoneAsync(project, phaseMilestone, cancellationToken).ConfigureAwait(false);
                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        INSERT INTO phase(id, milestone_id, name, sort_order)
                        VALUES ({id}, {phaseMilestone}, {phase.Name}, {phase.SortOrder});
                        """, cancellationToken).ConfigureAwait(false);
                    after = JsonSerializer.Serialize(new { request.ProjectId, phase.MilestoneId, phase.SortOrder });
                    break;

                case AddTaskDraft task:
                    kind = "Task";
                    await InsertTaskAsync(task, project, id, now, cancellationToken).ConfigureAwait(false);
                    after = JsonSerializer.Serialize(new
                    {
                        request.ProjectId, task.Placement, task.IsContainer, Status = "Backlog", Revision = 0
                    });
                    break;

                case ChangeTaskParent move:
                    kind = "Task";
                    var current = await db.Database.SqlQuery<TaskParentRow>($"""
                        SELECT t.milestone_id AS MilestoneId, t.parent_task_id AS ParentId, t.revision AS Revision
                        FROM task t JOIN work_node n ON n.id = t.id
                        WHERE t.id = {id} AND t.project_id = {project} AND t.status = 'Backlog' AND n.retired_at IS NULL
                        """).SingleOrDefaultAsync(cancellationToken).ConfigureAwait(false)
                        ?? throw new WorkItemWriteException("The task is unavailable as a project draft.");

                    var newParent = move.ParentTaskId?.ToString("D");
                    await RequireParentAsync(project, current.MilestoneId, id, newParent, cancellationToken)
                        .ConfigureAwait(false);
                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        UPDATE task SET parent_task_id = {newParent}, updated_at = {now}, revision = revision + 1
                        WHERE id = {id};
                        """, cancellationToken).ConfigureAwait(false);
                    before = JsonSerializer.Serialize(new { request.ProjectId, current.ParentId, current.Revision });
                    after = JsonSerializer.Serialize(new { request.ProjectId, ParentId = newParent, Revision = current.Revision + 1 });
                    break;

                case ApproveScopeRevision scope:
                    (before, after) = await ApproveScopeAsync(scope, project, id, command.CommandId, now, cancellationToken)
                        .ConfigureAwait(false);
                    kind = "PlanRevision";
                    break;

                case AcceptanceChange acceptance:
                    (kind, before, after) = await ApplyAcceptanceChangeAsync(acceptance, command.CommandId,
                        workspace, project, id, now, cancellationToken).ConfigureAwait(false);
                    break;

                default:
                    (kind, before, after) = await ApplyReadinessChangeAsync(change, workspace, project, id, now,
                        cancellationToken).ConfigureAwait(false);
                    break;
            }
        }
        catch (SqliteException exception) when (exception.SqliteExtendedErrorCode is 1555 or 2067)
        {
            throw new WorkItemWriteException("A work item with this identity or project code already exists.", exception);
        }

        var auditId = Guid.NewGuid();
        var nextRevision = request.ExpectedWorkspaceRevision + 1;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE workspace SET revision = {nextRevision} WHERE id = {workspace};
            INSERT INTO audit_event(id, workspace_id, device_id, command_id, correlation_id, actor, source,
                entity_kind, entity_id, operation, occurred_at, recorded_at, before_json, after_json)
            VALUES ({auditId.ToString("D")}, {workspace}, {device}, {command.CommandId.ToString("D")},
                {request.CorrelationId.ToString("D")}, 'Owner', 'Local', {kind}, {id}, {change.GetType().Name},
                {now}, {now}, {before}, {after});
            """, cancellationToken).ConfigureAwait(false);

        return JsonSerializer.SerializeToElement(new { change.Id, WorkspaceRevision = nextRevision, AuditId = auditId });
    }

    private async Task InsertTaskAsync(AddTaskDraft task, string project, string id, long now,
        CancellationToken cancellationToken)
    {
        var code = Code(task.Code, task.Title);
        var draft = task.Draft;
        if (task.Placement is null || draft is null || draft.EstimateMinutes is < 0 || draft.RemainingMinutes is < 0)
        {
            throw new WorkItemWriteException("Task placement or draft data is invalid.");
        }

        var milestone = task.Placement.MilestoneId?.ToString("D");
        var phase = task.Placement.PhaseId?.ToString("D");
        var parent = task.Placement.ParentTaskId?.ToString("D");

        if (milestone is not null)
        {
            await RequireMilestoneAsync(project, milestone, cancellationToken).ConfigureAwait(false);
            await RequireAsync($"""
                SELECT NOT EXISTS (SELECT 1 FROM milestone_acceptance_state
                    WHERE id = {milestone} AND state IN ('Accepted','ReviewRequired')) AS Value
                """, "Reopen the accepted milestone before adding a task.", cancellationToken).ConfigureAwait(false);
        }

        if (phase is not null)
        {
            await RequireAsync($"""
                SELECT EXISTS (SELECT 1 FROM phase WHERE id = {phase} AND milestone_id = {milestone}
                    AND retired_at IS NULL) AS Value
                """, "The phase is unavailable in the task milestone.", cancellationToken).ConfigureAwait(false);
        }

        await RequireParentAsync(project, milestone, id, parent, cancellationToken).ConfigureAwait(false);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO work_node(id, project_id, kind, created_at) VALUES ({id}, {project}, 'Task', {now});
            INSERT INTO task(id, project_id, milestone_id, phase_id, parent_task_id, code, title, is_container, status,
                goal, scope, input_spec, output_spec, next_action, estimate_minutes, remaining_minutes, created_at, updated_at)
            VALUES ({id}, {project}, {milestone}, {phase}, {parent}, {code}, {task.Title}, {task.IsContainer}, 'Backlog',
                {draft.Goal}, {draft.Scope}, {draft.InputSpec}, {draft.OutputSpec}, {draft.NextAction},
                {draft.EstimateMinutes}, {draft.RemainingMinutes}, {now}, {now});
            """, cancellationToken).ConfigureAwait(false);
    }

    private Task RequireMilestoneAsync(string project, string milestone, CancellationToken cancellationToken) =>
        RequireAsync($"""
            SELECT EXISTS (SELECT 1 FROM milestone m JOIN work_node n ON n.id = m.id
                WHERE m.id = {milestone} AND m.project_id = {project} AND n.retired_at IS NULL) AS Value
            """, "The milestone is unavailable in the project.", cancellationToken);

    private async Task RequireParentAsync(string project, string? milestone, string id, string? parent,
        CancellationToken cancellationToken)
    {
        if (parent is null)
        {
            return;
        }

        if (parent == id)
        {
            throw new WorkItemWriteException("A task cannot be its own parent.");
        }

        await RequireAsync($"""
            SELECT EXISTS (SELECT 1 FROM task t JOIN work_node n ON n.id = t.id
                WHERE t.id = {parent} AND t.project_id = {project} AND t.milestone_id IS {milestone}
                    AND t.is_container = 1 AND n.retired_at IS NULL) AS Value
            """, "The parent must be a container in the same project and milestone.", cancellationToken)
            .ConfigureAwait(false);
        await RequireAsync($"""
            WITH RECURSIVE ancestors(id, parent_id) AS (
                SELECT id, parent_task_id FROM task WHERE id = {parent}
                UNION
                SELECT t.id, t.parent_task_id FROM task t JOIN ancestors a ON t.id = a.parent_id
            )
            SELECT NOT EXISTS (SELECT 1 FROM ancestors WHERE id = {id}) AS Value
            """, "The parent change would create a task hierarchy cycle.", cancellationToken).ConfigureAwait(false);
    }

    private async Task RequireAsync(FormattableString query, string reason, CancellationToken cancellationToken)
    {
        // Materialize directly: the recursive CTE is a complete statement.
        var result = await db.Database.SqlQuery<int>(query).ToListAsync(cancellationToken).ConfigureAwait(false);
        if (result.Single() != 1)
        {
            throw new WorkItemWriteException(reason);
        }
    }

    private static string Code(string code, string title)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(title))
        {
            throw new WorkItemWriteException("A work item code and title are required.");
        }

        return code.Trim().ToUpperInvariant();
    }

    private sealed class TaskParentRow
    {
        public string? MilestoneId { get; init; }
        public string? ParentId { get; init; }
        public long Revision { get; init; }
    }
}

internal sealed partial class WorkItemReader(IServiceScopeFactory scopeFactory, WorkspaceDatabase database) : IWorkItemReader
{
    public Task<IReadOnlyList<Guid>> ListScopeLeafIdsAsync(Guid workspaceId, Guid projectId,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => database.WithAccessAsync(() => ReadAsync(workspaceId, projectId, cancellationToken),
            true, cancellationToken), cancellationToken);

    private async Task<IReadOnlyList<Guid>> ReadAsync(Guid workspaceId, Guid projectId, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
        await db.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await WorkspaceDatabase.CheckSchemaAsync(db.Database.GetDbConnection(), null, false, cancellationToken)
            .ConfigureAwait(false);
        var ids = await db.Database.SqlQuery<string>($"""
            SELECT l.task_id AS Value
            FROM project p JOIN plan_head h ON h.project_id = p.id
            JOIN plan_milestone pm ON pm.plan_revision_id = h.current_plan_id
            JOIN plan_leaf l ON l.plan_milestone_id = pm.id
            WHERE p.id = {projectId.ToString("D")} AND p.workspace_id = {workspaceId.ToString("D")}
            UNION ALL
            SELECT t.id AS Value FROM task t JOIN project p ON p.id = t.project_id
            LEFT JOIN plan_head h ON h.project_id = p.id
            JOIN work_node n ON n.id = t.id
            JOIN work_node m ON m.id = t.milestone_id
            WHERE p.id = {projectId.ToString("D")} AND p.workspace_id = {workspaceId.ToString("D")}
                AND h.current_plan_id IS NULL AND n.retired_at IS NULL AND m.retired_at IS NULL AND t.is_container = 0
                AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id)
            ORDER BY Value
            """).ToListAsync(cancellationToken).ConfigureAwait(false);
        return ids.Select(Guid.Parse).ToArray();
    }
}
