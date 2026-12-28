using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class ProjectReader(IServiceScopeFactory scopes, WorkspaceDatabase database, TimeProvider clock) : IProjectReader
{
    public Task<RoadmapPreview> PreviewNodeAsync(Guid workspace, Guid project, long revision, SaveRoadmapNode change,
        CancellationToken token) => QueryAsync(async db =>
        {
            var snapshot = await ProjectStore.ReadAsync(db, workspace, project, token, database.WebProjects);
            return await ProjectStore.PlanNodeAsync(db, snapshot, revision, change, token);
        }, token);

    public Task<ProjectActivity[]> ActivityAsync(Guid workspace, Guid project, CancellationToken token) =>
        QueryAsync(async db =>
        {
            var rows = await db.Database.SqlQuery<ActivityRow>($"""
                WITH target AS (
                    SELECT id FROM project WHERE workspace_id={workspace.ToString("D")} AND id={project.ToString("D")}
                ), entities AS (
                    SELECT 'Project' AS kind,id FROM target
                    UNION ALL SELECT 'Goal',id FROM goal WHERE project_id IN target
                    UNION ALL SELECT kind,id FROM dp05_node WHERE project_id IN target
                )
                SELECT a.id AS Id, CASE WHEN a.entity_kind='Task' THEN a.entity_id END AS TaskId,
                    a.operation AS Operation, a.occurred_at AS At, a.actor AS Actor, a.source AS Source,
                    a.reason AS Reason, json_extract(a.before_json,'$.State') AS BeforeState,
                    json_extract(a.after_json,'$.Task.State') AS AfterState
                FROM audit_event a JOIN entities e ON e.kind=a.entity_kind AND e.id=a.entity_id
                WHERE a.workspace_id={workspace.ToString("D")}
                ORDER BY a.occurred_at DESC,a.rowid DESC
                """).ToListAsync(token);
            return rows.Select(r => new ProjectActivity(Guid.Parse(r.Id), r.TaskId is null ? null : Guid.Parse(r.TaskId),
                r.Operation, r.At, r.Actor, r.Source, r.Reason, r.BeforeState, r.AfterState)).ToArray();
        }, token);

    private sealed record ActivityRow(string Id, string? TaskId, string Operation, long At, string Actor,
        string Source, string? Reason, string? BeforeState, string? AfterState);

    public Task<AcceptanceEvent[]> AcceptanceHistoryAsync(Guid workspace, Guid project, Guid task, CancellationToken token) =>
        QueryAsync(async db =>
        {
            if (!database.WebProjects) throw new ProjectWriteException("Web project required.");
            var key = task.ToString("D");
            var owner = project.ToString("D");
            var rows = await db.Database.SqlQuery<HistoryRow>($"""
                WITH target AS (
                    SELECT n.id,n.project_id FROM dp05_node n JOIN project p ON p.id=n.project_id
                    WHERE n.id={key} AND n.kind='Task' AND p.id={owner} AND p.workspace_id={workspace.ToString("D")}
                )
                SELECT 'Legacy' AS Action,a.accepted_at AS At,a.reason AS Reason,
                    (SELECT group_concat(DISTINCT e.safe_ref) FROM acceptance_result r JOIN json_each(r.evidence_refs) ref
                     JOIN evidence e ON e.id=json_extract(ref.value,'$.EvidenceId') AND e.node_id=t.id
                     WHERE r.acceptance_id=a.id AND json_extract(ref.value,'$.Verified')=1
                         AND e.verification_state='Verified' AND e.invalidated_at IS NULL) AS EvidenceRef,
                    a.node_revision AS ContentRevision,a.actor AS Owner
                FROM target t JOIN dp03_task m ON m.id=t.id JOIN acceptance a ON a.id=m.acceptance_id
                UNION ALL
                SELECT json_extract(s.diff,'$.operation'),s.approved_at,s.reason,
                    json_extract(s.diff,'$.After.EvidenceRef'),
                    coalesce(json_extract(s.diff,'$.Before.ContentRevision'),json_extract(s.diff,'$.After.Task.ContentRevision'),0),
                    s.approved_by
                FROM target t JOIN dp07_scope s ON s.project_id=t.project_id
                WHERE json_extract(s.diff,'$.entity')=t.id AND json_extract(s.diff,'$.operation') IN ('Accept','Reopen','Cancel','Restore')
                UNION ALL
                SELECT 'Invalidate',s.approved_at,s.reason,NULL,entry.value,s.approved_by
                FROM target t JOIN dp07_scope s ON s.project_id=t.project_id
                JOIN json_each(s.diff,'$.Invalidated') entry ON entry.key=t.id
                ORDER BY At DESC
                """).ToListAsync(token);
            return rows.Select(r => new AcceptanceEvent(r.Action, r.At, r.Reason, r.EvidenceRef, r.ContentRevision, r.Owner)).ToArray();
        }, token);

    private sealed record HistoryRow(string Action, long At, string Reason, string? EvidenceRef, long ContentRevision, string Owner);

    public Task<ScopePreview> PreviewScopeAsync(Guid workspace, Guid project, Guid task, string action, CancellationToken token) =>
        QueryAsync(async db => ProjectStore.PreviewScope(
            await ProjectStore.ReadAsync(db, workspace, project, token, database.WebProjects), task, action), token);

    public Task<ScopeRevision[]> ScopeHistoryAsync(Guid workspace, Guid project, CancellationToken token) =>
        QueryAsync(async db =>
        {
            if (!database.WebProjects) throw new ProjectWriteException("Web project required.");
            var rows = await db.Database.SqlQuery<ScopeRow>($"""
                SELECT s.id AS Id,s.parent_id AS ParentId,s.revision AS Revision,s.snapshot AS Snapshot,
                    s.diff AS Diff,s.before_counts AS BeforeCounts,s.after_counts AS AfterCounts,
                    s.reason AS Reason,s.approved_by AS ApprovedBy,s.approved_at AS ApprovedAt
                FROM dp07_scope s JOIN project p ON p.id=s.project_id
                WHERE p.workspace_id={workspace.ToString("D")} AND p.id={project.ToString("D")}
                ORDER BY s.revision
                """).ToListAsync(token);
            return rows.Select(s => new ScopeRevision(Guid.Parse(s.Id), s.ParentId is null ? null : Guid.Parse(s.ParentId),
                s.Revision, JsonSerializer.Deserialize<JsonElement>(s.Snapshot), JsonSerializer.Deserialize<JsonElement>(s.Diff),
                JsonSerializer.Deserialize<RoadmapProgress[]>(s.BeforeCounts)!, JsonSerializer.Deserialize<RoadmapProgress[]>(s.AfterCounts)!,
                s.Reason, Guid.Parse(s.ApprovedBy), s.ApprovedAt)).ToArray();
        }, token);

    private sealed record ScopeRow(string Id, string? ParentId, long Revision, string Snapshot, string Diff,
        string BeforeCounts, string AfterCounts, string Reason, string ApprovedBy, long ApprovedAt);

    public Task<RoadmapPreview> PreviewAsync(Guid workspace, Guid project, string document, CancellationToken token) =>
        QueryAsync(async db =>
        {
            var snapshot = await ProjectStore.ReadAsync(db, workspace, project, token, database.WebProjects);
            return await ProjectStore.PlanAsync(db, snapshot, document, token);
        }, token);

    public Task<ProjectSnapshot?> ReadAsync(Guid workspaceId, Guid projectId, CancellationToken cancellationToken) =>
        QueryAsync(db => ProjectStore.ReadAsync(db, workspaceId, projectId, cancellationToken, database.WebProjects), cancellationToken);

    public Task<IReadOnlyList<PortfolioProject>> ListAsync(Guid workspaceId, CancellationToken cancellationToken) =>
        QueryAsync<IReadOnlyList<PortfolioProject>>(async db =>
        {
            var rows = await db.Database.SqlQuery<PortfolioRow>($"""
                SELECT id AS Id, code AS Code, name AS Name, lifecycle AS Lifecycle, tags_json AS Tags
                FROM project WHERE workspace_id = {workspaceId.ToString("D")}
                ORDER BY name COLLATE NOCASE, code
                """).ToListAsync(cancellationToken).ConfigureAwait(false);
            return rows.Select(row => new PortfolioProject(Guid.Parse(row.Id), row.Code, row.Name,
                Enum.Parse<ProjectLifecycle>(row.Lifecycle), JsonSerializer.Deserialize<string[]>(row.Tags)!)).ToArray();
        }, cancellationToken);

    private Task<T> QueryAsync<T>(Func<WorkspaceDbContext, Task<T>> query, CancellationToken cancellationToken) =>
        Task.Run(() => database.WithAccessAsync(async () =>
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
            await db.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
            await database.CheckProjectSchemaAsync(db.Database.GetDbConnection(), null, cancellationToken)
                .ConfigureAwait(false);
            return await query(db).ConfigureAwait(false);
        }, true, cancellationToken), cancellationToken);

    private sealed record PortfolioRow(string Id, string Code, string Name, string Lifecycle, string Tags);
}

internal sealed partial class ProjectStore(WorkspaceDbContext db, TimeProvider clock, WorkspaceDatabase database) : IWorkspaceWriteHandler<CommitProjectChange>
{
    public async Task<JsonElement> HandleAsync(CommitProjectChange command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var workspace = request.WorkspaceId.ToString("D");
        var project = request.ProjectId.ToString("D");
        var device = request.DeviceId.ToString("D");
        if (command.CommandId == Guid.Empty || request.WorkspaceId == Guid.Empty || request.ProjectId == Guid.Empty ||
            request.DeviceId == Guid.Empty || request.CorrelationId == Guid.Empty || request.ExpectedRevision < 0)
        {
            throw new ProjectWriteException("Project command identity or revision is invalid.");
        }

        var authorized = await db.Database.SqlQuery<int>($"""
            SELECT count(*) AS Value FROM device
            WHERE id = {device} AND workspace_id = {workspace} AND revoked_at IS NULL
            """).SingleAsync(cancellationToken).ConfigureAwait(false);
        if (authorized != 1)
        {
            throw new ProjectWriteException("The local workspace device is unavailable.");
        }

        var before = await ReadAsync(db, request.WorkspaceId, request.ProjectId, cancellationToken, database.WebProjects).ConfigureAwait(false);
        var now = clock.GetUtcNow().ToUnixTimeMilliseconds();
        Guid? goalId = null;
        string? reason = null;

        if (request.Change is RegisterProject registration)
        {
            Validate(registration.Details);
            if (before is not null || request.ExpectedRevision != 0 || string.IsNullOrWhiteSpace(registration.Code) ||
                registration.InitialGoals is null)
            {
                throw new ProjectWriteException("The project identity, code, or initial revision is invalid.");
            }

            var code = registration.Code.Trim().ToUpperInvariant();
            var duplicate = await db.Database.SqlQuery<int>($"""
                SELECT count(*) AS Value FROM project WHERE workspace_id = {workspace} AND code = {code}
                """).SingleAsync(cancellationToken).ConfigureAwait(false);
            if (duplicate != 0)
            {
                throw new ProjectWriteException("The project code already exists in this workspace.");
            }

            var details = registration.Details;
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO project(id, workspace_id, code, name, description, lifecycle, value_rating, tags_json,
                    next_review_date, planned_hours_per_week, created_at, updated_at)
                VALUES ({project}, {workspace}, {code}, {details.Name}, {details.Description}, 'Draft',
                    {details.ValueRating}, {JsonSerializer.Serialize(details.Tags)}, {FormatDate(details.NextReviewDate)},
                    {details.PlannedHoursPerWeek}, {now}, {now})
                """, cancellationToken).ConfigureAwait(false);
            foreach (var goal in registration.InitialGoals)
            {
                await InsertGoalAsync(project, goal, cancellationToken).ConfigureAwait(false);
            }
        }
        else
        {
            if (before is null || before.Revision != request.ExpectedRevision)
            {
                throw new ProjectWriteException("The project is missing or its revision changed.");
            }

            if (before.Lifecycle == ProjectLifecycle.Archived && request.Change is not ChangeProjectLifecycle)
            {
                throw new ProjectWriteException("An archived project is read-only until restored.");
            }

            switch (request.Change)
            {
                case CollectSnapshot batch:
                    return await CollectAsync(command, before, batch, now, cancellationToken);
                case ConfigureSource config:
                    await ConfigureAsync(before, config, cancellationToken);
                    reason = config.Enabled ? "Bật nguồn" : "Tắt nguồn";
                    break;
                case AddActivityNote note:
                    if (!database.WebProjects || string.IsNullOrWhiteSpace(note.Text) || note.Text.Length > 2000 ||
                        (note.TaskId is Guid taskId && before.Roadmap!.All(t => t.Id != taskId || t.Kind != "Task")))
                        throw new ProjectWriteException("Ghi chú hoặc task không hợp lệ.");
                    reason = note.Text.Trim();
                    break;
                case TaskDecision decision:
                    await DecideAsync(before, decision, device, now, cancellationToken);
                    reason = decision.Reason.Trim();
                    break;
                case ImportRoadmap import:
                    reason = import.Reason;
                    await ApplyAsync(before, import, now, cancellationToken);
                    break;
                case SaveRoadmapNode roadmap:
                    var plan = await PlanNodeAsync(db, before, request.ExpectedRevision, roadmap, cancellationToken);
                    await ApplyPlanAsync(before, plan, roadmap.Hash, roadmap.Proof, roadmap.Confirmed, roadmap.Reason, now, cancellationToken);
                    reason = roadmap.Reason;
                    break;
                case EditProject edit:
                    var details = edit.Details;
                    Validate(details);
                    if (before.Lifecycle == ProjectLifecycle.Paused && details.NextReviewDate is null)
                    {
                        throw new ProjectWriteException("A paused project requires a review date.");
                    }

                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        UPDATE project SET name = {details.Name}, description = {details.Description},
                            value_rating = {details.ValueRating}, tags_json = {JsonSerializer.Serialize(details.Tags)},
                            next_review_date = {FormatDate(details.NextReviewDate)}, planned_hours_per_week = {details.PlannedHoursPerWeek}
                        WHERE id = {project}
                        """, cancellationToken).ConfigureAwait(false);
                    break;

                case AddProjectGoal add:
                    goalId = await InsertGoalAsync(project, add.Details, cancellationToken).ConfigureAwait(false);
                    break;

                case EditProjectGoal edit:
                    CheckGoal(before, edit.GoalId, edit.ExpectedGoalRevision);
                    Validate(edit.Details);
                    goalId = edit.GoalId;
                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        UPDATE goal SET title = {edit.Details.Title}, description = {edit.Details.Description},
                            required = {edit.Details.Required}, revision = revision + 1
                        WHERE id = {edit.GoalId.ToString("D")}
                        """, cancellationToken).ConfigureAwait(false);
                    break;

                case RetireProjectGoal retire:
                    CheckGoal(before, retire.GoalId, retire.ExpectedGoalRevision);
                    goalId = retire.GoalId;
                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        UPDATE goal SET retired_at = {now}, revision = revision + 1
                        WHERE id = {retire.GoalId.ToString("D")}
                        """, cancellationToken).ConfigureAwait(false);
                    break;

                case ChangeProjectLifecycle transition:
                    await ChangeLifecycleAsync(before, transition, now, cancellationToken).ConfigureAwait(false);
                    reason = transition.Review.Reason;
                    break;

                default:
                    throw new ProjectWriteException("Unknown project change.");
            }

            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE project SET updated_at = {now}, revision = revision + 1 WHERE id = {project}
                """, cancellationToken).ConfigureAwait(false);
        }

        var profile = request.Change switch
        {
            RegisterProject register => register.Details.Profile,
            EditProject edit => edit.Details.Profile,
            _ => null
        };
        if (profile is not null)
        {
            if (!database.WebProjects) throw new ProjectWriteException("Web project required.");
            await SaveProfileAsync(project, profile, before, cancellationToken).ConfigureAwait(false);
        }
        var after = (await ReadAsync(db, request.WorkspaceId, request.ProjectId, cancellationToken, database.WebProjects)
            .ConfigureAwait(false))!;
        var auditId = Guid.NewGuid();
        var operation = request.Change.GetType().Name;
        var entity = goalId?.ToString("D") ?? project;
        var kind = goalId is null ? "Project" : "Goal";
        var beforeJson = AuditSnapshot(before, goalId, includeGoals: false);
        var afterJson = AuditSnapshot(after, goalId, includeGoals: before is null);
        if (request.Change is AddActivityNote noteChange)
        {
            kind = noteChange.TaskId is null ? "Project" : "Task";
            entity = noteChange.TaskId?.ToString("D") ?? project;
            beforeJson = afterJson = null;
        }
        if (request.Change is TaskDecision decisionChange)
        {
            kind = "Task";
            entity = decisionChange.TaskId.ToString("D");
            operation = decisionChange.Action;
            beforeJson = JsonSerializer.Serialize(before!.Leaves!.SingleOrDefault(t => t.Id == decisionChange.TaskId));
            afterJson = JsonSerializer.Serialize(new { Task = after.Leaves!.SingleOrDefault(t => t.Id == decisionChange.TaskId),
                decisionChange.EvidenceRef, decisionChange.PreviewHash });
        }
        if (request.Change is ImportRoadmap importChange)
        {
            beforeJson = JsonSerializer.Serialize(before!.Roadmap);
            afterJson = JsonSerializer.Serialize(new { after.Roadmap, importChange.Hash, importChange.Reason });
        }
        if (request.Change is SaveRoadmapNode change)
        {
            entity = change.Node.Id.ToString("D");
            kind = change.Node.Kind;
            beforeJson = change.Create ? null : JsonSerializer.Serialize(before!.Roadmap!.Single(n => n.Id == change.Node.Id));
            afterJson = JsonSerializer.Serialize(after.Roadmap!.Single(n => n.Id == change.Node.Id));
        }
        if (request.Change is SaveRoadmapNode or ImportRoadmap or TaskDecision)
        {
            var scopeReason = reason ?? throw new ProjectWriteException("Cần lý do.");
            var invalidated = new Dictionary<Guid, long>();
            if (request.Change is SaveRoadmapNode or ImportRoadmap)
            {
                var accepted = Accepted(after);
                invalidated = before!.Leaves!.Where(t => t.AcceptedAt is not null && !accepted.Contains(t.Id))
                    .ToDictionary(t => t.Id, t => t.ContentRevision);
            }
            var diff = JsonSerializer.Serialize(new { operation, entity, Invalidated = invalidated,
                Before = JsonSerializer.Deserialize<JsonElement>(beforeJson ?? "null"),
                After = JsonSerializer.Deserialize<JsonElement>(afterJson!) });
            await RecordScopeAsync(before!, after, device, now, scopeReason, diff, cancellationToken);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE workspace SET revision = revision + 1 WHERE id = {workspace};
            INSERT INTO audit_event(id, workspace_id, device_id, command_id, correlation_id, actor, source,
                entity_kind, entity_id, operation, occurred_at, recorded_at, before_json, after_json, reason)
            VALUES ({auditId.ToString("D")}, {workspace}, {device}, {command.CommandId.ToString("D")},
                {request.CorrelationId.ToString("D")}, 'Owner', 'Local', {kind}, {entity}, {operation},
                {now}, {now}, {beforeJson}, {afterJson}, {reason});
            """, cancellationToken).ConfigureAwait(false);

        return JsonSerializer.SerializeToElement(new
        {
            ProjectId = after.Id, after.Revision, GoalId = goalId, AuditId = auditId,
            ReplanRequested = before?.Lifecycle == ProjectLifecycle.Paused && after.Lifecycle == ProjectLifecycle.Active
        });
    }

    private static string? AuditSnapshot(ProjectSnapshot? snapshot, Guid? goalId, bool includeGoals)
    {
        if (snapshot is null)
        {
            return null;
        }

        if (goalId is not null)
        {
            var goal = snapshot.Goals.SingleOrDefault(candidate => candidate.Id == goalId);
            return goal is null ? null : JsonSerializer.Serialize(new
            {
                ProjectId = snapshot.Id, ProjectRevision = snapshot.Revision, Goal = goal
            });
        }

        return JsonSerializer.Serialize(snapshot with { Goals = includeGoals ? snapshot.Goals : [], Leaves = null, Roadmap = null });
    }

    private async Task ChangeLifecycleAsync(ProjectSnapshot before, ChangeProjectLifecycle change, long now,
        CancellationToken cancellationToken)
    {
        var review = change.Review;
        var current = before.Lifecycle;
        var target = change.Target;
        if (database.WebProjects && target == ProjectLifecycle.Completed &&
            (before.Leaves!.Length == 0 || before.Leaves.Any(leaf => leaf.State != "Done" || leaf.AcceptedAt is null)))
            throw new ProjectWriteException("Cần ít nhất một leaf và tất cả phải được Owner nghiệm thu.");
        if (!ProjectLifecycleRules.Allows(current, before.PreviousLifecycle, target, before.Details.NextReviewDate,
            before.Goals.Any(goal => goal.RetiredAt is null), review))
        {
            throw new ProjectWriteException("The lifecycle transition or its required review is invalid.");
        }

        var restoring = current == ProjectLifecycle.Archived;
        var archiving = target == ProjectLifecycle.Archived;
        var previous = archiving ? current.ToString() : null;
        var date = archiving || restoring ? before.Details.NextReviewDate :
            review.NextReviewDate ?? before.Details.NextReviewDate;
        var pauseReason = archiving || restoring ? before.PauseReason :
            target == ProjectLifecycle.Paused ? review.Reason : null;
        var activation = current == ProjectLifecycle.Draft && target == ProjectLifecycle.Active
            ? now : before.ActivatedAt?.ToUnixTimeMilliseconds();
        var resumption = current == ProjectLifecycle.Paused && target == ProjectLifecycle.Active
            ? now : before.ResumedAt?.ToUnixTimeMilliseconds();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE project SET lifecycle = {target.ToString()}, previous_lifecycle = {previous},
                next_review_date = {FormatDate(date)}, pause_reason = {pauseReason},
                activated_at = {activation}, resumed_at = {resumption}
            WHERE id = {before.Id.ToString("D")}
            """, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> InsertGoalAsync(string project, GoalDetails details, CancellationToken cancellationToken)
    {
        Validate(details);
        var id = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO goal(id, project_id, title, description, required)
            VALUES ({id.ToString("D")}, {project}, {details.Title}, {details.Description}, {details.Required})
            """, cancellationToken).ConfigureAwait(false);
        return id;
    }

    private static void CheckGoal(ProjectSnapshot project, Guid goalId, long revision)
    {
        if (!project.Goals.Any(goal => goal.Id == goalId && goal.Revision == revision && goal.RetiredAt is null))
        {
            throw new ProjectWriteException("The goal is missing, retired, or its revision changed.");
        }
    }

    private static void Validate(ProjectDetails details)
    {
        if (details is null || string.IsNullOrWhiteSpace(details.Name) || details.ValueRating is < 1 or > 5 ||
            details.Tags is null || details.Tags.Any(string.IsNullOrWhiteSpace) ||
            (details.PlannedHoursPerWeek is double hours && (!double.IsFinite(hours) || hours < 0)))
        {
            throw new ProjectWriteException("Project details are invalid.");
        }
    }

    private static void Validate(GoalDetails details)
    {
        if (details is null || string.IsNullOrWhiteSpace(details.Title))
        {
            throw new ProjectWriteException("A goal title is required.");
        }
    }

    private static string? FormatDate(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    private static DateTimeOffset? Utc(long? timestamp) =>
        timestamp is long value ? DateTimeOffset.FromUnixTimeMilliseconds(value) : null;

    internal static async Task<ProjectSnapshot?> ReadAsync(WorkspaceDbContext db, Guid workspaceId, Guid projectId,
        CancellationToken cancellationToken, bool web = false)
    {
        var row = await db.Database.SqlQuery<ProjectReadRow>($"""
            SELECT code AS Code, name AS Name, description AS Description, lifecycle AS Lifecycle,
                previous_lifecycle AS PreviousLifecycle, value_rating AS ValueRating, tags_json AS Tags,
                next_review_date AS NextReviewDate, planned_hours_per_week AS PlannedHoursPerWeek, pause_reason AS PauseReason, created_at AS CreatedAt,
                updated_at AS UpdatedAt, activated_at AS ActivatedAt, resumed_at AS ResumedAt, revision AS Revision
            FROM project WHERE id = {projectId.ToString("D")} AND workspace_id = {workspaceId.ToString("D")}
            """).SingleOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            return null;
        }

        var goals = await db.Database.SqlQuery<GoalReadRow>($"""
            SELECT id AS Id, title AS Title, description AS Description, required AS Required,
                retired_at AS RetiredAt, revision AS Revision
            FROM goal WHERE project_id = {projectId.ToString("D")}
            ORDER BY id
            """).ToListAsync(cancellationToken).ConfigureAwait(false);

        var details = new ProjectDetails(row.Name, row.Description, row.ValueRating,
            JsonSerializer.Deserialize<string[]>(row.Tags)!,
            row.NextReviewDate is null ? null : DateOnly.ParseExact(row.NextReviewDate, "yyyy-MM-dd",
                CultureInfo.InvariantCulture), row.PlannedHoursPerWeek);
        var snapshot = new ProjectSnapshot(projectId, workspaceId, row.Code, details,
            Enum.Parse<ProjectLifecycle>(row.Lifecycle),
            row.PreviousLifecycle is null ? null : Enum.Parse<ProjectLifecycle>(row.PreviousLifecycle),
            row.PauseReason, DateTimeOffset.FromUnixTimeMilliseconds(row.CreatedAt),
            DateTimeOffset.FromUnixTimeMilliseconds(row.UpdatedAt), Utc(row.ActivatedAt), Utc(row.ResumedAt),
            row.Revision, goals.Select(goal => new ProjectGoalSnapshot(Guid.Parse(goal.Id),
                new GoalDetails(goal.Title, goal.Description, goal.Required), Utc(goal.RetiredAt), goal.Revision)).ToArray());
        return web ? await ReadProfileAsync(db, snapshot, cancellationToken).ConfigureAwait(false) : snapshot;
    }

    private sealed class ProjectReadRow
    {
        public required string Code { get; init; }
        public required string Name { get; init; }
        public string? Description { get; init; }
        public required string Lifecycle { get; init; }
        public string? PreviousLifecycle { get; init; }
        public int? ValueRating { get; init; }
        public required string Tags { get; init; }
        public string? NextReviewDate { get; init; }
        public double? PlannedHoursPerWeek { get; init; }
        public string? PauseReason { get; init; }
        public long CreatedAt { get; init; }
        public long UpdatedAt { get; init; }
        public long? ActivatedAt { get; init; }
        public long? ResumedAt { get; init; }
        public long Revision { get; init; }
    }

    private sealed class GoalReadRow
    {
        public required string Id { get; init; }
        public required string Title { get; init; }
        public string? Description { get; init; }
        public bool Required { get; init; }
        public long? RetiredAt { get; init; }
        public long Revision { get; init; }
    }
}
