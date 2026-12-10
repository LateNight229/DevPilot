using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class WorkItemStore
{
    private async Task<(string, string?, string)> ApplyAcceptanceChangeAsync(AcceptanceChange change,
        Guid commandId, string workspace, string project, string id, long now, CancellationToken ct)
    {
        switch (change)
        {
            case AddMilestoneCriterion add:
                var milestone = add.MilestoneId.ToString("D");
                await PrepareCriterionEditAsync(project, milestone, "Milestone", now, ct).ConfigureAwait(false);
                var code = Code(add.Code, add.Statement);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO criterion(id,node_id,code) VALUES ({id},{milestone},{code})
                    """, ct).ConfigureAwait(false);
                var revision = await InsertCriterionRevisionAsync(id, add.Statement, add.Mandatory, null, now, ct)
                    .ConfigureAwait(false);
                return ("Criterion", null, JsonSerializer.Serialize(new { add.MilestoneId, Code = code, RevisionId = revision }));

            case ReviseCriterion revise:
                TextRequired(revise.Statement, revise.Reason);
                var revised = await LoadCriterionTargetAsync(id, project, now, ct).ConfigureAwait(false);
                var next = await InsertCriterionRevisionAsync(id, revise.Statement, revise.Mandatory, revise.Reason, now, ct)
                    .ConfigureAwait(false);
                return ("Criterion", null, JsonSerializer.Serialize(new { revised.NodeId, RevisionId = next, revise.Reason }));

            case RetireCriterion retire:
                TextRequired(retire.Reason);
                var retired = await LoadCriterionTargetAsync(id, project, now, ct).ConfigureAwait(false);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE criterion SET retired_at = {now} WHERE id = {id}
                    """, ct).ConfigureAwait(false);
                return ("Criterion", null, JsonSerializer.Serialize(new { retired.NodeId, RetiredAt = now, retire.Reason }));

            case RecordMilestoneEvidence evidence:
                TextRequired(evidence.Reference);
                await RequireMilestoneAsync(project, evidence.MilestoneId.ToString("D"), ct).ConfigureAwait(false);
                return await InsertEvidenceAsync(id, evidence.MilestoneId, evidence.Reference, now, ct).ConfigureAwait(false);

            case AcceptTask task:
                return await SignOffAsync(id, project, workspace, commandId, task.ExpectedNodeRevision,
                    task.Reason, task.Results, false, now, ct).ConfigureAwait(false);

            case AcceptMilestone accept:
                return await SignOffAsync(id, project, workspace, commandId, accept.ExpectedNodeRevision,
                    accept.Reason, accept.Results, true, now, ct).ConfigureAwait(false);

            case ReopenMilestone reopen:
                TextRequired(reopen.Reason);
                await RequireMilestoneAsync(project, id, ct).ConfigureAwait(false);
                await InvalidateSignOffAsync(id, commandId, reopen.Reason, now, ct).ConfigureAwait(false);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE milestone SET revision = revision + 1, acceptance_review_required = 0 WHERE id = {id}
                    """, ct).ConfigureAwait(false);
                var milestoneImpact = await FlagDownstreamAsync(id, now, ct).ConfigureAwait(false);
                return ("Milestone", null, JsonSerializer.Serialize(new { reopen.Reason, milestoneImpact }));

            default:
                return await TransitionTaskAsync(change, commandId, workspace, project, id, now, ct).ConfigureAwait(false);
        }
    }

    private async Task<(string, string?, string)> SignOffAsync(string id, string project, string workspace,
        Guid commandId, long expectedRevision, string reason, IReadOnlyList<CriterionResult> results,
        bool milestone, long now, CancellationToken ct)
    {
        TextRequired(reason);
        string? before = null;
        long revision;
        if (milestone)
        {
            await RequireMilestoneAsync(project, id, ct).ConfigureAwait(false);
            var current = await db.Database.SqlQuery<MilestoneSignOffRow>($"""
                SELECT revision AS Revision, state AS State FROM milestone_acceptance_state WHERE id = {id}
                """).SingleAsync(ct).ConfigureAwait(false);
            if (current.State == nameof(MilestoneAcceptanceState.Accepted) || current.Revision != expectedRevision)
            {
                throw new WorkItemWriteException("The milestone is already accepted or its revision changed.");
            }

            await RequireAsync($"""
                SELECT EXISTS (SELECT 1 FROM milestone_ready_for_acceptance WHERE milestone_id = {id}) AS Value
                """, "All required current milestone leaves must have effective acceptance.", ct).ConfigureAwait(false);
            revision = current.Revision + 1;
            before = JsonSerializer.Serialize(current);
        }
        else
        {
            var current = await LoadTaskAsync(project, id, ct).ConfigureAwait(false);
            if (current.Revision != expectedRevision ||
                (current.Status != "InReview" && !(current.Status == "Done" && current.ReviewRequired)))
            {
                throw new WorkItemWriteException("The task must be in review at the expected revision.");
            }

            revision = current.Revision + 1;
            before = TaskState(current);
        }

        if (!await AcceptanceDependenciesSatisfiedAsync(workspace, id, ct).ConfigureAwait(false))
        {
            throw new WorkItemWriteException("Open blockers or unsatisfied prerequisites prevent acceptance.");
        }

        var criteria = await db.Database.SqlQuery<CriterionRevisionRow>($"""
            SELECT id AS Id, mandatory AS Mandatory FROM current_criterion_revision WHERE node_id = {id}
            """).ToListAsync(ct).ConfigureAwait(false);
        var plan = await db.Database.SqlQuery<SignOffPlanRow>($"""
            SELECT h.current_plan_id AS RevisionId, m.acceptance_spec AS Spec
            FROM plan_head h JOIN plan_milestone m ON m.plan_revision_id = h.current_plan_id
            WHERE h.project_id = {project} AND m.milestone_id = {id}
            UNION ALL
            SELECT h.current_plan_id AS RevisionId, l.deliverable_spec AS Spec
            FROM plan_head h JOIN plan_milestone m ON m.plan_revision_id = h.current_plan_id
            JOIN plan_leaf l ON l.plan_milestone_id = m.id
            WHERE h.project_id = {project} AND l.task_id = {id}
            """).SingleOrDefaultAsync(ct).ConfigureAwait(false);
        if (plan is not null)
        {
            var pinned = JsonSerializer.Deserialize<PlanDeliverable>(plan.Spec)!.Criteria.ToHashSet();
            if (!pinned.SetEquals(criteria.Select(row => new PinnedCriterion(Guid.Parse(row.Id), row.Mandatory))))
            {
                throw new WorkItemWriteException("The checklist changed since plan approval. Approve a current scope revision first.");
            }
        }

        var byId = criteria.ToDictionary(row => Guid.Parse(row.Id));
        var seen = new HashSet<Guid>();
        if (criteria.Count == 0 || results is null)
        {
            throw new WorkItemWriteException("An acceptance checklist and its results are required.");
        }

        foreach (var result in results)
        {
            if (result is null || result.EvidenceIds is null || !byId.TryGetValue(result.CriterionRevisionId, out var criterion) ||
                !seen.Add(result.CriterionRevisionId) || !result.SupportsAcceptance(criterion.Mandatory) ||
                result.EvidenceIds.Distinct().Count() != result.EvidenceIds.Count)
            {
                throw new WorkItemWriteException("A criterion result is failed, invalid, duplicate or stale.");
            }
        }

        if (byId.Any(entry => entry.Value.Mandatory && !seen.Contains(entry.Key)) ||
            !results.Any(result => result.Outcome is AcceptanceOutcome.Pass or AcceptanceOutcome.Attested))
        {
            throw new WorkItemWriteException("Every mandatory criterion requires a passing result or Owner attestation.");
        }

        var acceptanceId = Guid.NewGuid().ToString("D");
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO acceptance(id,node_id,node_revision,accepted_at,actor,reason,command_id,plan_revision_id)
            VALUES ({acceptanceId},{id},{revision},{now},'Owner',{reason},{commandId.ToString("D")},{plan?.RevisionId})
            """, ct).ConfigureAwait(false);
        foreach (var result in results)
        {
            // The Owner sign-off verifies the selected, live evidence for this node.
            foreach (var evidenceId in result.EvidenceIds)
            {
                var affected = await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE evidence SET verification_state = 'Verified', verified_at = coalesce(verified_at,{now})
                    WHERE id = {evidenceId.ToString("D")} AND node_id = {id} AND invalidated_at IS NULL
                        AND verification_state IN ('Unverified','Verified')
                    """, ct).ConfigureAwait(false);
                if (affected != 1)
                {
                    throw new WorkItemWriteException("Evidence must be active and belong to the accepted work item.");
                }
            }

            var refs = JsonSerializer.Serialize(result.EvidenceIds.Select(evidenceId => new { EvidenceId = evidenceId, Verified = true }));
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO acceptance_result(id,acceptance_id,criterion_revision_id,result,attestation,evidence_refs,recorded_at)
                VALUES ({Guid.NewGuid().ToString("D")},{acceptanceId},{result.CriterionRevisionId.ToString("D")},
                    {result.Outcome.ToString()},{result.Attestation},{refs},{now})
                """, ct).ConfigureAwait(false);
        }

        if (milestone)
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE milestone SET revision = {revision}, acceptance_review_required = 0 WHERE id = {id}
                """, ct).ConfigureAwait(false);
        }
        else
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE task SET status = 'Done', remaining_minutes = 0, revision = {revision}, updated_at = {now},
                    acceptance_review_required = 0, readiness_confirmed_revision = NULL WHERE id = {id}
                """, ct).ConfigureAwait(false);
        }

        return (milestone ? "Milestone" : "Task", before, JsonSerializer.Serialize(new
        {
            AcceptanceId = acceptanceId, Revision = revision, Status = milestone ? "Accepted" : "Done",
            Criteria = seen, Reason = reason, PlanRevisionId = plan?.RevisionId
        }));
    }

    private async Task<(string, string?, string)> TransitionTaskAsync(AcceptanceChange change, Guid commandId,
        string workspace, string project, string id, long now, CancellationToken ct)
    {
        var current = await LoadTaskAsync(project, id, ct).ConfigureAwait(false);
        var remaining = current.RemainingMinutes;
        string[] downstream = [];
        string status;
        string reason;
        switch (change)
        {
            case SubmitTaskReview submit when current.Status == "InProgress":
                reason = submit.Reason;
                status = "InReview";
                break;
            case ReturnTaskForRework rework when current.Status == "InReview":
                reason = rework.Reason;
                status = await CanEnterExecutionAsync(workspace, project, id, ct).ConfigureAwait(false)
                    ? "InProgress" : "Backlog";
                break;
            case ReopenTask reopen when current.Status == "Done" && reopen.RemainingMinutes > 0:
                reason = reopen.Reason;
                TextRequired(reason);
                remaining = reopen.RemainingMinutes;
                status = await CanEnterExecutionAsync(workspace, project, id, ct).ConfigureAwait(false)
                    ? "InProgress" : "Backlog";
                await InvalidateSignOffAsync(id, commandId, reason, now, ct).ConfigureAwait(false);
                downstream = await FlagDownstreamAsync(id, now, ct).ConfigureAwait(false);
                break;
            case CancelTask cancel when current.Status is not ("Done" or "Cancelled"):
                reason = cancel.Reason;
                status = "Cancelled";
                break;
            case RestoreCancelledTask restore when current.Status == "Cancelled":
                reason = restore.Reason;
                status = "Backlog";
                break;
            default:
                throw new WorkItemWriteException("The task state or remaining work does not permit the transition.");
        }

        TextRequired(reason);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE task SET status = {status}, remaining_minutes = {remaining}, updated_at = {now},
                revision = revision + 1, readiness_confirmed_revision = NULL, acceptance_review_required = 0,
                dependency_reviewed = CASE WHEN {status} = 'Backlog' THEN 0 ELSE dependency_reviewed END
            WHERE id = {id}
            """, ct).ConfigureAwait(false);
        return ("Task", TaskState(current), JsonSerializer.Serialize(new
        {
            Status = status, Revision = current.Revision + 1, RemainingMinutes = remaining, Reason = reason, Downstream = downstream
        }));
    }

    private async Task<bool> AcceptanceDependenciesSatisfiedAsync(string workspace, string id, CancellationToken ct) =>
        (await ListUnsatisfiedPrerequisitesAsync(workspace, id, ct).ConfigureAwait(false)).Count == 0 &&
        await db.Database.SqlQuery<int>($"""
            SELECT NOT EXISTS (SELECT 1 FROM blocker WHERE node_id = {id} AND resolved_at IS NULL) AS Value
            """).SingleAsync(ct).ConfigureAwait(false) == 1;

    private async Task InvalidateSignOffAsync(string id, Guid commandId, string reason, long now, CancellationToken ct)
    {
        var affected = await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO acceptance_invalidation(id,acceptance_id,reason,invalidated_at,actor,command_id)
            SELECT lower(hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-' || hex(randomblob(2)) || '-' ||
                hex(randomblob(2)) || '-' || hex(randomblob(6))), a.id,{reason},{now},'Owner',{commandId.ToString("D")}
            FROM acceptance a LEFT JOIN task t ON t.id = a.node_id LEFT JOIN milestone m ON m.id = a.node_id
            WHERE a.node_id = {id} AND a.node_revision = coalesce(t.revision,m.revision) AND a.actor = 'Owner'
                AND NOT EXISTS (SELECT 1 FROM acceptance_invalidation i WHERE i.acceptance_id = a.id)
            """, ct).ConfigureAwait(false);
        if (affected == 0)
        {
            throw new WorkItemWriteException("There is no current Owner sign-off to reopen.");
        }
    }

    private async Task<string[]> FlagDownstreamAsync(string id, long now, CancellationToken ct)
    {
        var downstream = await db.Database.SqlQuery<string>($"""
            WITH RECURSIVE impacted(id) AS (
                SELECT {id}
                UNION
                SELECT d.dependent_node_id FROM dependency d JOIN impacted i ON d.prerequisite_node_id = i.id
                WHERE d.retired_at IS NULL
                UNION
                SELECT leaf.milestone_id FROM current_required_leaf leaf JOIN impacted i ON leaf.task_id = i.id
            )
            SELECT i.id AS Value FROM impacted i JOIN work_node n ON n.id = i.id
            WHERE i.id <> {id} AND n.retired_at IS NULL ORDER BY i.id
            """).ToListAsync(ct).ConfigureAwait(false);
        var refs = JsonSerializer.Serialize(downstream);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE milestone SET acceptance_review_required = 1
            WHERE id IN (SELECT value FROM json_each({refs}))
                AND EXISTS (SELECT 1 FROM acceptance a WHERE a.node_id = milestone.id
                    AND a.node_revision = milestone.revision AND a.actor = 'Owner'
                    AND NOT EXISTS (SELECT 1 FROM acceptance_invalidation i WHERE i.acceptance_id = a.id));
            UPDATE task SET acceptance_review_required = 1
            WHERE status = 'Done' AND id IN (SELECT value FROM json_each({refs}));
            UPDATE task SET status = 'Blocked', revision = revision + 1, updated_at = {now},
                readiness_confirmed_revision = NULL
            WHERE status IN ('Ready','InProgress','InReview') AND id IN (SELECT value FROM json_each({refs}));
            """, ct).ConfigureAwait(false);
        return downstream.ToArray();
    }

    private async Task<CriterionTargetRow> LoadCriterionTargetAsync(string id, string project, long now, CancellationToken ct)
    {
        var target = await db.Database.SqlQuery<CriterionTargetRow>($"""
            SELECT c.node_id AS NodeId, n.kind AS Kind FROM criterion c JOIN work_node n ON n.id = c.node_id
            WHERE c.id = {id} AND c.retired_at IS NULL AND n.retired_at IS NULL AND n.project_id = {project}
            """).SingleOrDefaultAsync(ct).ConfigureAwait(false)
            ?? throw new WorkItemWriteException("The active criterion is unavailable in this project.");
        await PrepareCriterionEditAsync(project, target.NodeId, target.Kind, now, ct).ConfigureAwait(false);
        return target;
    }

    private async Task PrepareCriterionEditAsync(string project, string id, string kind, long now, CancellationToken ct)
    {
        if (kind == "Task")
        {
            var task = await LoadTaskAsync(project, id, ct).ConfigureAwait(false);
            if (task.Status == "InProgress")
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE task SET revision = revision + 1, updated_at = {now},
                        readiness_confirmed_revision = NULL WHERE id = {id}
                    """, ct).ConfigureAwait(false);
            }
            else
            {
                await InvalidateDraftAsync(id, now, ct).ConfigureAwait(false);
            }
            return;
        }

        await RequireMilestoneAsync(project, id, ct).ConfigureAwait(false);
        var affected = await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE milestone SET revision = revision + 1 WHERE id = {id}
                AND NOT EXISTS (SELECT 1 FROM acceptance a WHERE a.node_id = milestone.id
                    AND a.node_revision = milestone.revision AND a.actor = 'Owner'
                    AND NOT EXISTS (SELECT 1 FROM acceptance_invalidation i WHERE i.acceptance_id = a.id))
            """, ct).ConfigureAwait(false);
        if (affected != 1)
        {
            throw new WorkItemWriteException("Reopen a signed-off milestone before editing its criteria.");
        }
    }

    private async Task<string> InsertCriterionRevisionAsync(string id, string statement, bool mandatory, string? reason,
        long now, CancellationToken ct)
    {
        var revision = Guid.NewGuid().ToString("D");
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO criterion_revision(id,criterion_id,version,statement,mandatory,created_at,reason)
            SELECT {revision},{id},coalesce(max(version),0) + 1,{statement},{mandatory},{now},{reason}
            FROM criterion_revision WHERE criterion_id = {id}
            """, ct).ConfigureAwait(false);
        return revision;
    }

    private async Task<(string, string?, string)> InsertEvidenceAsync(string id, Guid nodeId, string reference,
        long now, CancellationToken ct)
    {
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO evidence(id,node_id,kind,safe_ref,verification_state,recorded_at)
            VALUES ({id},{nodeId.ToString("D")},'Manual',{reference},'Unverified',{now})
            """, ct).ConfigureAwait(false);
        return ("Evidence", null, JsonSerializer.Serialize(new { NodeId = nodeId, State = "Unverified" }));
    }

    private sealed class CriterionTargetRow
    {
        public string NodeId { get; init; } = "";
        public string Kind { get; init; } = "";
    }

    private sealed class CriterionRevisionRow
    {
        public string Id { get; init; } = "";
        public bool Mandatory { get; init; }
    }

    private sealed record SignOffPlanRow(string RevisionId, string Spec);

    private sealed class MilestoneSignOffRow
    {
        public long Revision { get; init; }
        public string State { get; init; } = "";
    }
}

internal sealed partial class WorkItemReader
{
    public Task<MilestoneAcceptanceState> GetMilestoneAcceptanceStateAsync(Guid workspaceId, Guid projectId,
        Guid milestoneId, CancellationToken cancellationToken = default) =>
        ReadAcceptanceAsync(async db =>
        {
            var state = await db.Database.SqlQuery<string>($"""
                SELECT m.state AS Value FROM milestone_acceptance_state m JOIN project p ON p.id = m.project_id
                WHERE p.workspace_id = {workspaceId.ToString("D")} AND p.id = {projectId.ToString("D")}
                    AND m.id = {milestoneId.ToString("D")}
                """).SingleOrDefaultAsync(cancellationToken).ConfigureAwait(false)
                ?? throw new WorkItemWriteException("The milestone is unavailable in the project.");
            return Enum.Parse<MilestoneAcceptanceState>(state);
        }, cancellationToken);

    public Task<AcceptanceChecklist> GetAcceptanceChecklistAsync(Guid workspaceId, Guid projectId,
        Guid nodeId, CancellationToken cancellationToken = default) =>
        ReadAcceptanceAsync(async db =>
        {
            var rows = await db.Database.SqlQuery<ChecklistRow>($"""
                SELECT coalesce(t.revision,m.revision) AS Revision, r.id AS CriterionRevisionId,
                    c.id AS CriterionId, c.code AS Code, r.statement AS Statement, r.mandatory AS Mandatory
                FROM work_node n JOIN project p ON p.id = n.project_id
                LEFT JOIN task t ON t.id = n.id LEFT JOIN milestone m ON m.id = n.id
                LEFT JOIN current_criterion_revision r ON r.node_id = n.id
                LEFT JOIN criterion c ON c.id = r.criterion_id
                WHERE p.workspace_id = {workspaceId.ToString("D")} AND p.id = {projectId.ToString("D")}
                    AND n.id = {nodeId.ToString("D")} AND n.retired_at IS NULL
                    AND (m.id IS NOT NULL OR (t.is_container = 0
                        AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id)))
                ORDER BY c.code
                """).ToListAsync(cancellationToken).ConfigureAwait(false);
            if (rows.Count == 0)
            {
                throw new WorkItemWriteException("The acceptance target is unavailable in the project.");
            }

            return new AcceptanceChecklist(rows[0].Revision, rows.Where(row => row.CriterionRevisionId is not null)
                .Select(row => new AcceptanceCriterion(Guid.Parse(row.CriterionId!), Guid.Parse(row.CriterionRevisionId!),
                    row.Code!, row.Statement!, row.Mandatory!.Value)).ToArray());
        }, cancellationToken);

    private Task<T> ReadAcceptanceAsync<T>(Func<WorkspaceDbContext, Task<T>> read, CancellationToken ct) =>
        Task.Run(() => database.WithAccessAsync(async () =>
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
            await db.Database.OpenConnectionAsync(ct).ConfigureAwait(false);
            await WorkspaceDatabase.CheckSchemaAsync(db.Database.GetDbConnection(), null, false, ct).ConfigureAwait(false);
            return await read(db).ConfigureAwait(false);
        }, true, ct), ct);

    private sealed class ChecklistRow
    {
        public long Revision { get; init; }
        public string? CriterionRevisionId { get; init; }
        public string? CriterionId { get; init; }
        public string? Code { get; init; }
        public string? Statement { get; init; }
        public bool? Mandatory { get; init; }
    }
}
