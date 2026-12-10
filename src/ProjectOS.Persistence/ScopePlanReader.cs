using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed class ScopePlanReader(IServiceScopeFactory scopes, WorkspaceDatabase database) : IScopePlanReader
{
    public Task<PlanHeads?> GetHeadsAsync(Guid workspaceId, Guid projectId, CancellationToken cancellationToken = default) =>
        ReadAsync<PlanHeads?>(async db =>
        {
            var row = await db.Database.SqlQuery<ScopePlanHeadRow>($"""
                SELECT h.original_baseline_id AS Original, h.selected_baseline_id AS Selected, h.current_plan_id AS Current,
                    coalesce(h.revision,0) AS Revision FROM project p LEFT JOIN plan_head h ON h.project_id = p.id
                WHERE p.id = {projectId.ToString("D")} AND p.workspace_id = {workspaceId.ToString("D")}
                """).SingleOrDefaultAsync(cancellationToken).ConfigureAwait(false);
            return row is null ? null : new(ParseGuid(row.Original), ParseGuid(row.Selected), ParseGuid(row.Current), row.Revision);
        }, cancellationToken);

    public Task<ApprovedPlan?> GetRevisionAsync(Guid workspaceId, Guid projectId, Guid revisionId,
        CancellationToken cancellationToken = default) => ReadAsync<ApprovedPlan?>(async db =>
        {
            var rows = await db.Database.SqlQuery<PlanRow>($"""
                SELECT r.version AS Version, r.parent_id AS ParentId, r.kind AS Kind, r.reason AS Reason,
                    r.approved_at AS ApprovedAt, r.approved_by AS ApprovedBy, m.id AS PlanMilestoneId,
                    m.milestone_id AS MilestoneId, m.timezone AS TimeZone, m.weight_mode AS WeightMode,
                    m.start_date AS StartDate, m.due_date AS DueDate, m.due_exclusive AS DueExclusive,
                    m.rollup_weight AS RollupWeight, m.required AS MilestoneRequired, m.acceptance_spec AS AcceptanceSpec,
                    l.id AS LeafId, l.task_id AS TaskId, l.weight AS Weight, l.planned_completion_date AS PlannedCompletionDate,
                    l.planned_completion_exclusive AS PlannedCompletionExclusive, l.required AS LeafRequired,
                    l.deliverable_spec AS DeliverableSpec
                FROM plan_revision r JOIN project p ON p.id = r.project_id
                LEFT JOIN plan_milestone m ON m.plan_revision_id = r.id
                LEFT JOIN plan_leaf l ON l.plan_milestone_id = m.id
                WHERE r.id = {revisionId.ToString("D")} AND p.id = {projectId.ToString("D")}
                    AND p.workspace_id = {workspaceId.ToString("D")} AND r.status = 'Approved'
                ORDER BY m.milestone_id,l.task_id
                """).ToListAsync(cancellationToken).ConfigureAwait(false);
            if (rows.Count == 0)
            {
                return null;
            }

            var revision = rows[0];
            var milestones = rows.Where(row => row.PlanMilestoneId is not null).GroupBy(row => row.PlanMilestoneId)
                .Select(ToPlanMilestone).ToArray();
            return new(revisionId, revision.Version, ParseGuid(revision.ParentId), Enum.Parse<PlanRevisionKind>(revision.Kind),
                revision.Reason, DateTimeOffset.FromUnixTimeMilliseconds(revision.ApprovedAt), revision.ApprovedBy, milestones);
        }, cancellationToken);

    public Task<IReadOnlyList<BaselineLeafDelivery>> GetBaselineDeliveryAsync(Guid workspaceId, Guid projectId,
        Guid baselineId, Guid currentPlanId, CancellationToken cancellationToken = default) =>
        ReadAsync<IReadOnlyList<BaselineLeafDelivery>>(async db =>
        {
            var rows = await db.Database.SqlQuery<DeliveryRow>($"""
                SELECT l.id AS LeafId, l.weight AS Weight, coalesce(b.mode,'Unknown') AS Mode,
                    EXISTS (SELECT 1 FROM plan_leaf_acceptance a WHERE a.leaf_id = l.id
                        AND (b.mode <> 'Removed' OR a.acceptance_id = b.removed_acceptance_id))
                        AS OriginalAccepted, member.replacement_leaf_id AS ReplacementId,
                    EXISTS (SELECT 1 FROM plan_leaf_acceptance a WHERE a.leaf_id = member.replacement_leaf_id)
                        AS ReplacementAccepted
                FROM plan_revision r JOIN project p ON p.id = r.project_id
                JOIN plan_revision live ON live.project_id = p.id
                JOIN plan_milestone m ON m.plan_revision_id = r.id JOIN plan_leaf l ON l.plan_milestone_id = m.id
                LEFT JOIN latest_baseline_mapping b ON b.original_leaf_id = l.id AND b.current_plan_id = live.id
                LEFT JOIN baseline_mapping_member member ON member.mapping_id = b.id
                WHERE r.id = {baselineId.ToString("D")} AND live.id = {currentPlanId.ToString("D")}
                    AND p.id = {projectId.ToString("D")} AND p.workspace_id = {workspaceId.ToString("D")}
                    AND r.kind = 'Baseline' AND live.kind = 'Current' AND r.status = 'Approved' AND live.status = 'Approved'
                ORDER BY l.id,member.replacement_leaf_id
                """).ToListAsync(cancellationToken).ConfigureAwait(false);
            return rows.GroupBy(row => row.LeafId).Select(group =>
            {
                var leaf = group.First();
                var members = group.Where(row => row.ReplacementId is not null).ToArray();
                var mode = Enum.Parse<BaselineMappingMode>(leaf.Mode);
                return new BaselineLeafDelivery(Guid.Parse(leaf.LeafId), leaf.Weight, mode,
                    members.Select(row => Guid.Parse(row.ReplacementId!)).ToArray(),
                    BaselineDelivery.IsEarned(mode, leaf.OriginalAccepted, members.Select(row => row.ReplacementAccepted).ToArray()));
            }).ToArray();
        }, cancellationToken);

    private Task<T> ReadAsync<T>(Func<WorkspaceDbContext, Task<T>> query, CancellationToken cancellationToken) =>
        Task.Run(() => database.WithAccessAsync(async () =>
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
            await db.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
            await WorkspaceDatabase.CheckSchemaAsync(db.Database.GetDbConnection(), null, false, cancellationToken)
                .ConfigureAwait(false);
            return await query(db).ConfigureAwait(false);
        }, true, cancellationToken), cancellationToken);

    private static PlanMilestone ToPlanMilestone(IEnumerable<PlanRow> rows)
    {
        var milestone = rows.First();
        var leaves = rows.Where(row => row.LeafId is not null).Select(row =>
            new PlanLeaf(Guid.Parse(row.LeafId!), Guid.Parse(row.TaskId!), row.Weight, ParseDate(row.PlannedCompletionDate),
                ParseInstant(row.PlannedCompletionExclusive), row.LeafRequired!.Value,
                JsonSerializer.Deserialize<PlanDeliverable>(row.DeliverableSpec!)!)).ToArray();
        return new(Guid.Parse(milestone.PlanMilestoneId!), Guid.Parse(milestone.MilestoneId!), milestone.TimeZone!,
            Enum.Parse<PlanWeightMode>(milestone.WeightMode!), ParseDate(milestone.StartDate), ParseDate(milestone.DueDate),
            ParseInstant(milestone.DueExclusive), milestone.RollupWeight, milestone.MilestoneRequired!.Value,
            JsonSerializer.Deserialize<PlanDeliverable>(milestone.AcceptanceSpec!)!, leaves);
    }

    private static Guid? ParseGuid(string? id) => id is null ? null : Guid.Parse(id);
    private static DateOnly? ParseDate(string? date) =>
        date is null ? null : DateOnly.ParseExact(date, "O", CultureInfo.InvariantCulture);
    private static DateTimeOffset? ParseInstant(long? milliseconds) =>
        milliseconds is null ? null : DateTimeOffset.FromUnixTimeMilliseconds(milliseconds.Value);

    private sealed record DeliveryRow(string LeafId, int? Weight, string Mode, bool OriginalAccepted,
        string? ReplacementId, bool ReplacementAccepted);

    private sealed class PlanRow
    {
        public long Version { get; init; }
        public string? ParentId { get; init; }
        public required string Kind { get; init; }
        public required string Reason { get; init; }
        public long ApprovedAt { get; init; }
        public required string ApprovedBy { get; init; }
        public string? PlanMilestoneId { get; init; }
        public string? MilestoneId { get; init; }
        public string? TimeZone { get; init; }
        public string? WeightMode { get; init; }
        public string? StartDate { get; init; }
        public string? DueDate { get; init; }
        public long? DueExclusive { get; init; }
        public int? RollupWeight { get; init; }
        public bool? MilestoneRequired { get; init; }
        public string? AcceptanceSpec { get; init; }
        public string? LeafId { get; init; }
        public string? TaskId { get; init; }
        public int? Weight { get; init; }
        public string? PlannedCompletionDate { get; init; }
        public long? PlannedCompletionExclusive { get; init; }
        public bool? LeafRequired { get; init; }
        public string? DeliverableSpec { get; init; }
    }
}
