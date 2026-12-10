using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class WorkItemStore
{
    private async Task<(string Kind, string? Before, string After)> ApplyReadinessChangeAsync(
        WorkItemChange change, string workspace, string project, string id, long now, CancellationToken ct)
    {
        switch (change)
        {
            case AddDependency edge:
                await AddDependencyAsync(edge, workspace, project, id, now, ct).ConfigureAwait(false);
                return ("Dependency", null, JsonSerializer.Serialize(edge));

            case RetireDependency:
                var dependent = await db.Database.SqlQuery<string>($"""
                    SELECT dependent_node_id AS Value FROM dependency WHERE id = {id} AND retired_at IS NULL
                    """).SingleOrDefaultAsync(ct).ConfigureAwait(false)
                    ?? throw new WorkItemWriteException("The active dependency is unavailable.");
                await LoadTaskAsync(project, dependent, ct).ConfigureAwait(false);
                await InvalidateDraftAsync(dependent, now, ct).ConfigureAwait(false);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE dependency SET retired_at = {now} WHERE id = {id}
                    """, ct).ConfigureAwait(false);
                return ("Dependency", JsonSerializer.Serialize(new { Dependent = dependent }),
                    JsonSerializer.Serialize(new { RetiredAt = now }));

            case UpdateTaskDraft update:
                var current = await LoadTaskAsync(project, id, ct).ConfigureAwait(false);
                var draft = update.Draft;
                if (draft is null || draft.EstimateMinutes is < 0 || draft.RemainingMinutes is < 0)
                {
                    throw new WorkItemWriteException("Task draft data is invalid.");
                }

                await InvalidateDraftAsync(id, now, ct).ConfigureAwait(false);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE task SET goal = {draft.Goal}, scope = {draft.Scope}, input_spec = {draft.InputSpec},
                        output_spec = {draft.OutputSpec}, next_action = {draft.NextAction},
                        estimate_minutes = {draft.EstimateMinutes}, remaining_minutes = {draft.RemainingMinutes}
                    WHERE id = {id}
                    """, ct).ConfigureAwait(false);
                return ("Task", TaskState(current), JsonSerializer.Serialize(new { Revision = current.Revision + 1 }));

            case AddTaskCriterion criterion:
                var target = criterion.TaskId.ToString("D");
                await LoadTaskAsync(project, target, ct).ConfigureAwait(false);
                var code = Code(criterion.Code, criterion.Statement);
                await InvalidateDraftAsync(target, now, ct).ConfigureAwait(false);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO criterion(id,node_id,code) VALUES ({id},{target},{code});
                    INSERT INTO criterion_revision(id,criterion_id,version,statement,created_at)
                    VALUES ({Guid.NewGuid().ToString("D")},{id},1,{criterion.Statement},{now});
                    """, ct).ConfigureAwait(false);
                return ("Criterion", null, JsonSerializer.Serialize(new { criterion.TaskId, Code = code }));

            case MarkTaskReady mark:
                return await ChangeReadinessStateAsync(project, workspace, id, now, mark, ct).ConfigureAwait(false);

            case StartTask:
                return await ChangeReadinessStateAsync(project, workspace, id, now, null, ct).ConfigureAwait(false);

            case OpenTaskBlocker blocker:
                return await OpenBlockerAsync(blocker, project, id, now, ct).ConfigureAwait(false);

            case ResolveTaskBlocker resolve:
                TextRequired(resolve.Resolution);
                var blockerTarget = await db.Database.SqlQuery<string>($"""
                    SELECT node_id AS Value FROM blocker WHERE id = {id} AND resolved_at IS NULL
                    """).SingleOrDefaultAsync(ct).ConfigureAwait(false)
                    ?? throw new WorkItemWriteException("The open blocker is unavailable.");
                await LoadTaskAsync(project, blockerTarget, ct).ConfigureAwait(false);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE blocker SET resolved_at = {now}, resolution = {resolve.Resolution}, revision = revision + 1
                    WHERE id = {id}
                    """, ct).ConfigureAwait(false);
                return ("Blocker", JsonSerializer.Serialize(new { TaskId = blockerTarget }),
                    JsonSerializer.Serialize(new { ResolvedAt = now }));

            case AddTaskAction action:
                TextRequired(action.IssueKey, action.Title);
                if (!Enum.IsDefined(action.Kind) || action.EstimateMinutes <= 0)
                {
                    throw new WorkItemWriteException("The action kind or estimate is invalid.");
                }

                var actionTarget = action.TaskId.ToString("D");
                await LoadTaskAsync(project, actionTarget, ct).ConfigureAwait(false);
                var issue = JsonSerializer.Serialize(new { action.TaskId, action.Kind, Key = action.IssueKey.Trim() });
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO work_node(id,project_id,kind,created_at) VALUES ({id},{project},'Action',{now});
                    INSERT INTO action_item(id,project_id,target_node_id,kind,issue_key,title,estimate_minutes,status,created_at)
                    VALUES ({id},{project},{actionTarget},{action.Kind.ToString()},{issue},{action.Title},
                        {action.EstimateMinutes},'Open',{now});
                    """, ct).ConfigureAwait(false);
                return ("Action", null, JsonSerializer.Serialize(new { action.TaskId, action.Kind }));

            case RecordTaskEvidence evidence:
                TextRequired(evidence.Reference);
                var evidenceTarget = evidence.TaskId.ToString("D");
                await LoadTaskAsync(project, evidenceTarget, ct).ConfigureAwait(false);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO evidence(id,node_id,kind,safe_ref,verification_state,recorded_at)
                    VALUES ({id},{evidenceTarget},'Manual',{evidence.Reference},'Unverified',{now})
                    """, ct).ConfigureAwait(false);
                return ("Evidence", null, JsonSerializer.Serialize(new { evidence.TaskId, State = "Unverified" }));

            default:
                throw new WorkItemWriteException("Unknown work item change.");
        }
    }

    private async Task AddDependencyAsync(AddDependency edge, string workspace, string project, string id,
        long now, CancellationToken ct)
    {
        var prerequisite = edge.PrerequisiteId.ToString("D");
        var dependent = edge.DependentId.ToString("D");
        if (prerequisite == dependent)
        {
            throw new DependencyCycleException([edge.DependentId, edge.DependentId]);
        }

        await LoadTaskAsync(project, dependent, ct).ConfigureAwait(false);
        await RequireAsync($"""
            SELECT EXISTS (
                SELECT 1 FROM work_node n JOIN project p ON p.id = n.project_id
                WHERE n.id = {prerequisite} AND n.retired_at IS NULL AND p.workspace_id = {workspace}
                    AND ((n.kind = 'Milestone' AND EXISTS (SELECT 1 FROM milestone m WHERE m.id = n.id))
                      OR (n.kind = 'Task' AND EXISTS (
                          SELECT 1 FROM task t WHERE t.id = n.id AND t.is_container = 0
                              AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id))))
            ) AS Value
            """, "The prerequisite must be a leaf or milestone in this workspace.", ct).ConfigureAwait(false);

        var edges = await db.Database.SqlQuery<DependencyRow>($"""
            WITH RECURSIVE reachable(id) AS (
                SELECT {dependent}
                UNION
                SELECT d.dependent_node_id FROM dependency d JOIN reachable r ON r.id = d.prerequisite_node_id
                WHERE d.retired_at IS NULL
            )
            SELECT d.prerequisite_node_id AS Prerequisite, d.dependent_node_id AS Dependent
            FROM dependency d JOIN reachable r ON r.id = d.prerequisite_node_id
            WHERE d.retired_at IS NULL ORDER BY d.dependent_node_id
            """).ToListAsync(ct).ConfigureAwait(false);
        var outgoing = edges.ToLookup(row => row.Prerequisite, row => row.Dependent);
        var parent = new Dictionary<string, string?> { [dependent] = null };
        var pending = new Queue<string>();
        pending.Enqueue(dependent);
        while (pending.TryDequeue(out var node))
        {
            if (node == prerequisite)
            {
                var path = new List<Guid> { edge.DependentId };
                for (string? step = node; step is not null; step = parent[step])
                {
                    path.Add(Guid.Parse(step));
                }

                path.Reverse();
                throw new DependencyCycleException(path);
            }

            foreach (var next in outgoing[node])
            {
                if (parent.TryAdd(next, node))
                {
                    pending.Enqueue(next);
                }
            }
        }

        await InvalidateDraftAsync(dependent, now, ct).ConfigureAwait(false);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO dependency(id,prerequisite_node_id,dependent_node_id,created_at,reason)
            VALUES ({id},{prerequisite},{dependent},{now},{edge.Reason})
            """, ct).ConfigureAwait(false);
    }

    private async Task<(string, string, string)> ChangeReadinessStateAsync(string project, string workspace,
        string id, long now, MarkTaskReady? mark, CancellationToken ct)
    {
        var task = await LoadTaskAsync(project, id, ct).ConfigureAwait(false);
        if (mark is null ? task.Status != "Ready" || task.ConfirmedRevision != task.Revision
            : task.Status is not ("Backlog" or "Blocked"))
        {
            throw new WorkItemWriteException("The task state or readiness revision does not permit the transition.");
        }

        var reviewed = mark?.DependenciesReviewed ?? task.DependencyReviewed;
        var readiness = await EvaluateReadinessAsync(workspace, id, task, reviewed, ct).ConfigureAwait(false);
        if (!readiness.CanReady)
        {
            throw new TaskReadinessException(readiness);
        }

        if (mark is null)
        {
            await RequireAsync($"""
                SELECT EXISTS (
                    SELECT 1 FROM project p
                    JOIN workspace_settings s ON s.workspace_id = p.workspace_id
                    JOIN rule_set r ON r.id = s.active_rule_id AND r.workspace_id = s.workspace_id
                    WHERE p.id = {project} AND p.lifecycle = 'Active' AND r.schema_version = {RuleConfiguration.SchemaVersion}
                        AND typeof(json_extract(r.config,'$.MaxInProgressTasks')) = 'integer'
                        AND json_extract(r.config,'$.MaxInProgressTasks') BETWEEN 1 AND 20
                        AND (
                            SELECT count(*) FROM task running
                            JOIN work_node n ON n.id = running.id
                            JOIN project owner ON owner.id = running.project_id
                            WHERE owner.workspace_id = {workspace} AND running.status = 'InProgress'
                                AND n.retired_at IS NULL AND running.is_container = 0
                                AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = running.id)
                        ) < json_extract(r.config,'$.MaxInProgressTasks')
                ) AS Value
                """, "Start requires an active project and available workspace WIP capacity.", ct).ConfigureAwait(false);
        }

        var status = mark is null ? "InProgress" : "Ready";
        var revision = task.Revision + 1;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE task SET status = {status}, revision = {revision}, updated_at = {now},
                dependency_reviewed = {reviewed}, readiness_confirmed_revision = {revision}
            WHERE id = {id}
            """, ct).ConfigureAwait(false);
        return ("Task", TaskState(task), JsonSerializer.Serialize(new { Status = status, Revision = revision }));
    }

    private async Task<TaskReadiness> EvaluateReadinessAsync(string workspace, string id, ExecutionTaskRow task,
        bool reviewed, CancellationToken ct)
    {
        var unsatisfied = await db.Database.SqlQuery<string>($"""
            WITH RECURSIVE upstream(id) AS (
                SELECT prerequisite_node_id FROM dependency WHERE dependent_node_id = {id} AND retired_at IS NULL
                UNION
                SELECT d.prerequisite_node_id FROM dependency d JOIN upstream u ON u.id = d.dependent_node_id
                WHERE d.retired_at IS NULL
            )
            SELECT u.id AS Value FROM upstream u
            WHERE u.id = {id} OR NOT EXISTS (
                SELECT 1 FROM work_node n JOIN project p ON p.id = n.project_id
                JOIN acceptance a ON a.node_id = n.id
                LEFT JOIN task t ON t.id = n.id
                LEFT JOIN milestone m ON m.id = n.id
                WHERE n.id = u.id AND p.workspace_id = {workspace} AND n.retired_at IS NULL
                    AND a.actor = 'Owner' AND trim(a.reason) <> ''
                    AND NOT EXISTS (SELECT 1 FROM acceptance_invalidation i WHERE i.acceptance_id = a.id)
                    AND ((n.kind = 'Task' AND t.status = 'Done' AND t.is_container = 0
                          AND t.acceptance_review_required = 0 AND a.node_revision = t.revision
                          AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id))
                      OR (n.kind = 'Milestone' AND m.acceptance_review_required = 0 AND a.node_revision = m.revision))
            )
            ORDER BY u.id
            """).ToListAsync(ct).ConfigureAwait(false);
        var blockers = await db.Database.SqlQuery<string>($"""
            SELECT id AS Value FROM blocker WHERE node_id = {id} AND resolved_at IS NULL ORDER BY id
            """).ToListAsync(ct).ConfigureAwait(false);
        var criterion = await db.Database.SqlQuery<int>($"""
            SELECT EXISTS (
                SELECT 1 FROM criterion c JOIN criterion_revision r ON r.criterion_id = c.id
                WHERE c.node_id = {id} AND c.retired_at IS NULL AND trim(r.statement) <> ''
                    AND r.version = (SELECT max(latest.version) FROM criterion_revision latest WHERE latest.criterion_id = c.id)
            ) AS Value
            """).SingleAsync(ct).ConfigureAwait(false);
        return TaskReadiness.Evaluate(new(task.Goal, task.Scope, task.InputSpec, task.OutputSpec,
            task.NextAction, task.EstimateMinutes, task.RemainingMinutes), reviewed, criterion == 1,
            unsatisfied.Select(Guid.Parse).ToArray(), blockers.Select(Guid.Parse).ToArray());
    }

    private async Task<(string, string, string)> OpenBlockerAsync(OpenTaskBlocker blocker, string project,
        string id, long now, CancellationToken ct)
    {
        TextRequired(blocker.Summary, blocker.NextAction);
        var target = blocker.TaskId.ToString("D");
        var task = await LoadTaskAsync(project, target, ct).ConfigureAwait(false);
        if (task.Status is "Done" or "Cancelled")
        {
            throw new WorkItemWriteException("The task cannot be blocked in its current state.");
        }

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO blocker(id,node_id,kind,summary,severity,next_action,opened_at)
            VALUES ({id},{target},'Manual',{blocker.Summary},'Blocking',{blocker.NextAction},{now});
            UPDATE task SET status = 'Blocked', revision = revision + 1, updated_at = {now},
                readiness_confirmed_revision = NULL WHERE id = {target};
            """, ct).ConfigureAwait(false);
        return ("Blocker", TaskState(task), JsonSerializer.Serialize(new { blocker.TaskId, Status = "Blocked" }));
    }

    private async Task<ExecutionTaskRow> LoadTaskAsync(string project, string id, CancellationToken ct) =>
        await db.Database.SqlQuery<ExecutionTaskRow>($"""
            SELECT t.status AS Status, t.revision AS Revision, t.readiness_confirmed_revision AS ConfirmedRevision,
                t.dependency_reviewed AS DependencyReviewed, t.goal AS Goal, t.scope AS Scope,
                t.input_spec AS InputSpec, t.output_spec AS OutputSpec, t.next_action AS NextAction,
                t.estimate_minutes AS EstimateMinutes, t.remaining_minutes AS RemainingMinutes
            FROM task t JOIN work_node n ON n.id = t.id
            WHERE t.id = {id} AND t.project_id = {project} AND n.kind = 'Task'
                AND n.retired_at IS NULL AND t.is_container = 0
                AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id)
            """).SingleOrDefaultAsync(ct).ConfigureAwait(false)
            ?? throw new WorkItemWriteException("An active task leaf in the project is required.");

    private async Task InvalidateDraftAsync(string id, long now, CancellationToken ct)
    {
        var affected = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE task SET status = CASE WHEN status = 'Ready' THEN 'Backlog' ELSE status END,
                revision = revision + 1, updated_at = {now}, dependency_reviewed = 0, readiness_confirmed_revision = NULL
            WHERE id = {id} AND status IN ('Backlog','Ready','Blocked')
            """, ct).ConfigureAwait(false);
        if (affected != 1)
        {
            throw new WorkItemWriteException("The task cannot be edited in its current state.");
        }
    }

    private static void TextRequired(params string[] values)
    {
        if (values.Any(string.IsNullOrWhiteSpace))
        {
            throw new WorkItemWriteException("Required text is missing.");
        }
    }

    private static string TaskState(ExecutionTaskRow task) => JsonSerializer.Serialize(new { task.Status, task.Revision });

    private sealed class DependencyRow
    {
        public string Prerequisite { get; init; } = "";
        public string Dependent { get; init; } = "";
    }

    private sealed class ExecutionTaskRow
    {
        public string Status { get; init; } = "";
        public long Revision { get; init; }
        public long? ConfirmedRevision { get; init; }
        public bool DependencyReviewed { get; init; }
        public string? Goal { get; init; }
        public string? Scope { get; init; }
        public string? InputSpec { get; init; }
        public string? OutputSpec { get; init; }
        public string? NextAction { get; init; }
        public int? EstimateMinutes { get; init; }
        public int? RemainingMinutes { get; init; }
    }
}
