using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class WorkItemStore
{
    private async Task<(string Before, string After)> ApproveScopeAsync(ApproveScopeRevision change,
        string project, string id, Guid commandId, long now, CancellationToken ct)
    {
        TextRequired(change.Reason);
        if (!Enum.IsDefined(change.Kind) || change.Milestones is null || change.Mappings is null)
        {
            throw new WorkItemWriteException("A valid scope, revision kind and mapping list are required.");
        }

        var heads = await db.Database.SqlQuery<ScopePlanHeadRow>($"""
            SELECT original_baseline_id AS Original, selected_baseline_id AS Selected, current_plan_id AS Current,
                revision AS Revision FROM plan_head WHERE project_id = {project}
            """).SingleOrDefaultAsync(ct).ConfigureAwait(false) ?? new(null, null, null, 0);
        if (heads.Revision != change.ExpectedHeadRevision)
        {
            throw new WorkItemWriteException("The plan head changed since the scope was reviewed.");
        }

        var baseline = change.Kind == PlanRevisionKind.Baseline;
        if (baseline && change.Mappings.Count > 0)
        {
            throw new WorkItemWriteException("Supply replacement mappings when approving a current plan.");
        }

        var scope = await CapturePlanAsync(change.Milestones, project, baseline, now, ct).ConfigureAwait(false);
        var version = await db.Database.SqlQuery<long>($"""
            SELECT coalesce(max(version),0) + 1 AS Value FROM plan_revision WHERE project_id = {project}
            """).SingleAsync(ct).ConfigureAwait(false);
        await InsertPlanAsync(id, project, version, baseline ? heads.Selected : heads.Current,
            change.Kind, change.Reason, scope, now, ct).ConfigureAwait(false);

        var original = heads.Original ?? (baseline ? id : null);
        var selected = baseline ? id : heads.Selected;
        var current = baseline ? heads.Current : id;
        if (current is null)
        {
            current = Guid.NewGuid().ToString("D");
            await InsertPlanAsync(current, project, version + 1, id, PlanRevisionKind.Current,
                change.Reason, scope, now, ct).ConfigureAwait(false);
        }

        var mappings = await WriteBaselineMappingsAsync(baseline ? [id] : new[] { original, selected }.OfType<string>().Distinct(),
            current, baseline ? null : heads.Current, change.Mappings, now, ct).ConfigureAwait(false);
        var signedOff = current != heads.Current
            ? await db.Database.SqlQuery<string>($"""
                SELECT a.node_id AS Value FROM effective_acceptance a JOIN milestone m ON m.id = a.node_id
                WHERE a.project_id = {project}
                """).ToListAsync(ct).ConfigureAwait(false)
            : [];

        var revision = heads.Revision + 1;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO plan_head(project_id,original_baseline_id,selected_baseline_id,current_plan_id,revision)
            VALUES ({project},{original},{selected},{current},{revision})
            ON CONFLICT(project_id) DO UPDATE SET original_baseline_id = excluded.original_baseline_id,
                selected_baseline_id = excluded.selected_baseline_id, current_plan_id = excluded.current_plan_id,
                revision = excluded.revision
            """, ct).ConfigureAwait(false);

        var needsReview = new List<string>();
        foreach (var milestone in signedOff)
        {
            var stillEffective = await db.Database.SqlQuery<int>($"""
                SELECT EXISTS (SELECT 1 FROM effective_acceptance WHERE node_id = {milestone}) AS Value
                """).SingleAsync(ct).ConfigureAwait(false);
            if (stillEffective == 0)
            {
                // A prior milestone may already have flagged this one for review, but its original
                // sign-off still belongs to the prior node revision.
                await InvalidateSignOffAsync(milestone, commandId, change.Reason, now, ct).ConfigureAwait(false);
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE milestone SET revision = revision + 1, acceptance_review_required = 1 WHERE id = {milestone}
                    """, ct).ConfigureAwait(false);
                await FlagDownstreamAsync(milestone, now, ct).ConfigureAwait(false);
                needsReview.Add(milestone);
            }
        }

        return (JsonSerializer.Serialize(heads), JsonSerializer.Serialize(new
        {
            Original = original, Selected = selected, Current = current, Revision = revision,
            ApprovedRevision = id, change.Reason, Mappings = mappings, MilestonesRequiringReview = needsReview
        }));
    }

    private async Task<List<PlanMilestone>> CapturePlanAsync(IReadOnlyList<PlanMilestoneInput> inputs, string project,
        bool baseline, long now, CancellationToken ct)
    {
        if (baseline && inputs.Count == 0)
        {
            throw new WorkItemWriteException("A baseline requires a scoped milestone.");
        }

        var milestones = new List<PlanMilestone>();
        var milestoneIds = new HashSet<Guid>();
        var taskIds = new HashSet<Guid>();
        foreach (var input in inputs)
        {
            if (input is null || input.Leaves is null || !milestoneIds.Add(input.MilestoneId) ||
                !Enum.IsDefined(input.WeightMode) || input.RollupWeight is <= 0 || input.StartDate > input.DueDate ||
                (baseline && (input.StartDate is null || input.DueDate is null || input.Leaves.Count == 0)))
            {
                throw new WorkItemWriteException("The milestone is duplicated or its weights or schedule are invalid.");
            }

            var milestone = input.MilestoneId.ToString("D");
            var zone = GetPlanTimeZone(input.TimeZone);
            var node = await db.Database.SqlQuery<PlanNodeRow>($"""
                SELECT m.title AS Title, NULL AS Scope, m.deliverable AS Deliverable
                FROM milestone m JOIN work_node n ON n.id = m.id
                WHERE m.id = {milestone} AND m.project_id = {project} AND n.retired_at IS NULL
                """).SingleOrDefaultAsync(ct).ConfigureAwait(false)
                ?? throw new WorkItemWriteException("The scoped milestone is unavailable in this project.");

            var spec = await CaptureDeliverableAsync(milestone, node, baseline, now, input.ScheduleException, ct)
                .ConfigureAwait(false);
            var leaves = new List<PlanLeaf>();
            foreach (var leaf in input.Leaves)
            {
                if (leaf is null || !taskIds.Add(leaf.TaskId) || leaf.Weight is <= 0 ||
                    (baseline && (leaf.Weight is null || leaf.PlannedCompletionDate is null)) ||
                    leaf.PlannedCompletionDate < input.StartDate ||
                    (leaf.PlannedCompletionDate > input.DueDate && string.IsNullOrWhiteSpace(input.ScheduleException)))
                {
                    throw new WorkItemWriteException("The plan leaf is duplicated or its weight or schedule is invalid.");
                }

                var taskId = leaf.TaskId.ToString("D");
                var task = await db.Database.SqlQuery<PlanNodeRow>($"""
                    SELECT t.title AS Title, t.scope AS Scope, t.output_spec AS Deliverable
                    FROM task t JOIN work_node n ON n.id = t.id
                    WHERE t.id = {taskId} AND t.project_id = {project} AND t.milestone_id = {milestone}
                        AND n.retired_at IS NULL AND t.is_container = 0
                        AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id)
                    """).SingleOrDefaultAsync(ct).ConfigureAwait(false)
                    ?? throw new WorkItemWriteException("The task must be an executable leaf in the scoped milestone.");
                var taskSpec = await CaptureDeliverableAsync(taskId, task, baseline, now, null, ct).ConfigureAwait(false);
                leaves.Add(new(Guid.NewGuid(), leaf.TaskId, leaf.Weight, leaf.PlannedCompletionDate,
                    PlanDateExclusive(leaf.PlannedCompletionDate, zone), leaf.Required, taskSpec));
            }

            milestones.Add(new(Guid.NewGuid(), input.MilestoneId, zone.Id, input.WeightMode, input.StartDate,
                input.DueDate, PlanDateExclusive(input.DueDate, zone), input.RollupWeight, input.Required, spec, leaves));
        }

        // The WorkItem writer checks the graph at insertion. Also check whether a scoped node
        // belongs to an existing cycle, following paths that can cross project boundaries.
        var scopedNodes = JsonSerializer.Serialize(milestoneIds.Concat(taskIds));
        await RequireAsync($"""
            WITH RECURSIVE paths(root,node) AS (
                SELECT d.prerequisite_node_id,d.dependent_node_id FROM dependency d
                WHERE d.retired_at IS NULL AND d.prerequisite_node_id IN (SELECT value FROM json_each({scopedNodes}))
                UNION
                SELECT p.root,d.dependent_node_id FROM paths p JOIN dependency d ON d.prerequisite_node_id = p.node
                WHERE d.retired_at IS NULL
            )
            SELECT NOT EXISTS (SELECT 1 FROM paths WHERE root = node) AS Value
            """, "An active dependency cycle prevents approving scope.", ct).ConfigureAwait(false);
        return milestones;
    }

    private async Task<PlanDeliverable> CaptureDeliverableAsync(string id, PlanNodeRow node, bool baseline,
        long now, string? scheduleException, CancellationToken ct)
    {
        var criteria = await db.Database.SqlQuery<PlanCriterionRow>($"""
            SELECT id AS Id, mandatory AS Mandatory FROM current_criterion_revision WHERE node_id = {id} ORDER BY id
            """).ToListAsync(ct).ConfigureAwait(false);
        if (baseline && criteria.Count == 0)
        {
            throw new WorkItemWriteException("Every baseline milestone and leaf requires an acceptance criterion.");
        }

        return new(node.Title, node.Scope, node.Deliverable,
            criteria.Select(row => new PinnedCriterion(Guid.Parse(row.Id), row.Mandatory)).ToArray(),
            DateTimeOffset.FromUnixTimeMilliseconds(now), scheduleException);
    }

    private static TimeZoneInfo GetPlanTimeZone(string id)
    {
        TextRequired(id);
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        catch (Exception exception) when (exception is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            throw new WorkItemWriteException("Use a valid milestone timezone.", exception);
        }
    }

    private static DateTimeOffset? PlanDateExclusive(DateOnly? date, TimeZoneInfo zone)
    {
        if (date is null)
        {
            return null;
        }

        if (date.Value >= DateOnly.MaxValue.AddDays(-1) || date.Value == DateOnly.MinValue)
        {
            throw new WorkItemWriteException("The plan date cannot be converted to an exclusive UTC deadline.");
        }

        var local = date.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
        while (zone.IsInvalidTime(local))
        {
            local = local.AddMinutes(1);
        }

        var offset = zone.IsAmbiguousTime(local) ? zone.GetAmbiguousTimeOffsets(local).Max() : zone.GetUtcOffset(local);
        return new DateTimeOffset(local, offset).ToUniversalTime();
    }

    private async Task InsertPlanAsync(string id, string project, long version, string? parent,
        PlanRevisionKind kind, string reason, IReadOnlyList<PlanMilestone> milestones, long now, CancellationToken ct)
    {
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO plan_revision(id,project_id,version,parent_id,kind,status,reason,created_at)
            VALUES ({id},{project},{version},{parent},{kind.ToString()},'Draft',{reason},{now})
            """, ct).ConfigureAwait(false);
        foreach (var milestone in milestones)
        {
            // B0 and the first current plan share facts, but each owns its own membership IDs.
            var milestoneId = Guid.NewGuid().ToString("D");
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO plan_milestone(id,plan_revision_id,project_id,milestone_id,start_date,due_date,
                    due_exclusive,timezone,weight_mode,rollup_weight,required,acceptance_spec)
                VALUES ({milestoneId},{id},{project},{milestone.MilestoneId.ToString("D")},
                    {milestone.StartDate?.ToString("O", CultureInfo.InvariantCulture)},
                    {milestone.DueDate?.ToString("O", CultureInfo.InvariantCulture)},
                    {milestone.DueExclusive?.ToUnixTimeMilliseconds()},{milestone.TimeZone},{milestone.WeightMode.ToString()},
                    {milestone.RollupWeight},{milestone.Required},{JsonSerializer.Serialize(milestone.Spec)})
                """, ct).ConfigureAwait(false);
            foreach (var leaf in milestone.Leaves)
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO plan_leaf(id,plan_milestone_id,project_id,task_id,weight,planned_completion_date,
                        planned_completion_exclusive,required,deliverable_spec)
                    VALUES ({Guid.NewGuid().ToString("D")},{milestoneId},{project},{leaf.TaskId.ToString("D")},{leaf.Weight},
                        {leaf.PlannedCompletionDate?.ToString("O", CultureInfo.InvariantCulture)},
                        {leaf.PlannedCompletionExclusive?.ToUnixTimeMilliseconds()},{leaf.Required},
                        {JsonSerializer.Serialize(leaf.Spec)})
                    """, ct).ConfigureAwait(false);
            }
        }

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE plan_revision SET status = 'Approved', approved_at = {now}, approved_by = 'Owner' WHERE id = {id}
            """, ct).ConfigureAwait(false);
    }

    private sealed record PlanNodeRow(string Title, string? Scope, string? Deliverable);
    private sealed record PlanCriterionRow(string Id, bool Mandatory);
}

internal sealed record ScopePlanHeadRow(string? Original, string? Selected, string? Current, long Revision);
