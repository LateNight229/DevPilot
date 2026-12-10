using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class WorkItemStore
{
    private async Task<List<MappingAudit>> WriteBaselineMappingsAsync(IEnumerable<string> baselineIds, string current,
        string? previous, IReadOnlyList<BaselineMappingInput> inputs, long now, CancellationToken ct)
    {
        var baselineLeaves = await db.Database.SqlQuery<MappingLeaf>($"""
            SELECT l.id AS Id, l.task_id AS TaskId, json_remove(l.deliverable_spec,'$.CapturedAt') AS Spec
            FROM plan_leaf l JOIN plan_milestone m ON m.id = l.plan_milestone_id
            WHERE m.plan_revision_id IN (SELECT value FROM json_each({JsonSerializer.Serialize(baselineIds)}))
            ORDER BY l.id
            """).ToListAsync(ct).ConfigureAwait(false);
        var currentLeaves = await ReadMappingLeavesAsync(current, ct).ConfigureAwait(false);
        var currentByTask = currentLeaves.ToDictionary(leaf => Guid.Parse(leaf.TaskId));
        var baselineKeys = baselineLeaves.Select(leaf => Guid.Parse(leaf.Id)).ToHashSet();
        var requested = new Dictionary<Guid, BaselineMappingInput>();
        foreach (var input in inputs)
        {
            if (input is null || !baselineKeys.Contains(input.OriginalLeafId) ||
                !requested.TryAdd(input.OriginalLeafId, input) || !Enum.IsDefined(input.Mode) ||
                input.ReplacementTaskIds is null || string.IsNullOrWhiteSpace(input.Reason))
            {
                throw new WorkItemWriteException("A mapping must identify a unique leaf of B0 or the selected baseline.");
            }
        }

        var previousMappings = await db.Database.SqlQuery<PreviousMapping>($"""
            SELECT b.original_leaf_id AS OriginalId, b.mode AS Mode, b.reason AS Reason, l.task_id AS TaskId,
                b.removed_acceptance_id AS RemovedAcceptanceId,
                json_remove(l.deliverable_spec,'$.CapturedAt') AS Spec
            FROM latest_baseline_mapping b LEFT JOIN baseline_mapping_member member ON member.mapping_id = b.id
            LEFT JOIN plan_leaf l ON l.id = member.replacement_leaf_id
            WHERE b.current_plan_id = {previous}
            """).ToListAsync(ct).ConfigureAwait(false);
        var previousByLeaf = previousMappings.ToLookup(mapping => mapping.OriginalId);
        var audit = new List<MappingAudit>();
        foreach (var original in baselineLeaves)
        {
            var originalTask = Guid.Parse(original.TaskId);
            currentByTask.TryGetValue(originalTask, out var retained);
            var prior = previousByLeaf[original.Id].ToArray();
            var unchanged = retained?.Spec == original.Spec;
            BaselineMappingMode mode;
            string reason;
            string[] members = [];
            if (requested.TryGetValue(Guid.Parse(original.Id), out var input))
            {
                mode = input.Mode;
                reason = input.Reason;
                var replacements = input.ReplacementTaskIds.ToHashSet();
                if (replacements.Count != input.ReplacementTaskIds.Count ||
                    replacements.Any(task => !currentByTask.ContainsKey(task)) ||
                    (mode == BaselineMappingMode.ReplacementAll) != (replacements.Count > 0) ||
                    (mode == BaselineMappingMode.Unchanged && !unchanged) ||
                    (mode == BaselineMappingMode.Removed && retained is not null))
                {
                    throw new WorkItemWriteException("The mapping mode does not match its current scope members.");
                }
                members = input.ReplacementTaskIds.Select(task => currentByTask[task].Id).ToArray();
            }
            else if (unchanged)
            {
                mode = BaselineMappingMode.Unchanged;
                reason = "Same task and pinned deliverable.";
            }
            else if (prior.Length > 0 && prior[0].Mode == nameof(BaselineMappingMode.ReplacementAll) &&
                prior.All(member => member.TaskId is not null && currentByTask.TryGetValue(Guid.Parse(member.TaskId),
                    out var leaf) && leaf.Spec == member.Spec))
            {
                mode = BaselineMappingMode.ReplacementAll;
                reason = prior[0].Reason;
                members = prior.Select(member => currentByTask[Guid.Parse(member.TaskId!)].Id).ToArray();
            }
            else if (retained is null && prior.Length > 0 && prior[0].Mode == nameof(BaselineMappingMode.Removed))
            {
                mode = BaselineMappingMode.Removed;
                reason = prior[0].Reason;
            }
            else
            {
                mode = BaselineMappingMode.Unknown;
                reason = "Owner confirmation of the original deliverable is required.";
            }

            string? removedAcceptance = null;
            if (mode == BaselineMappingMode.Removed)
            {
                // Carry the exact sign-off across uninterrupted removal. Wall clock order alone
                // cannot distinguish removal and sign-off in the same millisecond or after clock drift.
                removedAcceptance = prior.Length > 0 && prior[0].Mode == nameof(BaselineMappingMode.Removed)
                    ? prior[0].RemovedAcceptanceId
                    : await db.Database.SqlQuery<string>($"""
                        SELECT acceptance_id AS Value FROM plan_leaf_acceptance
                        WHERE leaf_id = {original.Id} ORDER BY accepted_at DESC,acceptance_id LIMIT 1
                        """).SingleOrDefaultAsync(ct).ConfigureAwait(false);
            }

            var mapping = Guid.NewGuid().ToString("D");
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO baseline_mapping(id,original_leaf_id,current_plan_id,version,mode,reason,approved_at,approved_by,
                    removed_acceptance_id)
                VALUES ({mapping},{original.Id},{current},1,{mode.ToString()},{reason},{now},'Owner',{removedAcceptance})
                """, ct).ConfigureAwait(false);
            foreach (var member in members)
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO baseline_mapping_member(mapping_id,replacement_leaf_id) VALUES ({mapping},{member})
                    """, ct).ConfigureAwait(false);
            }
            audit.Add(new(original.Id, mapping, mode.ToString(), reason, members, removedAcceptance));
        }

        return audit;
    }

    private Task<List<MappingLeaf>> ReadMappingLeavesAsync(string revision, CancellationToken ct) =>
        db.Database.SqlQuery<MappingLeaf>($"""
            SELECT l.id AS Id, l.task_id AS TaskId, json_remove(l.deliverable_spec,'$.CapturedAt') AS Spec
            FROM plan_leaf l JOIN plan_milestone m ON m.id = l.plan_milestone_id WHERE m.plan_revision_id = {revision}
            """).ToListAsync(ct);

    private sealed record MappingLeaf(string Id, string TaskId, string Spec);
    private sealed record PreviousMapping(string OriginalId, string Mode, string Reason, string? TaskId, string? Spec,
        string? RemovedAcceptanceId);
    private sealed record MappingAudit(string OriginalLeafId, string MappingId, string Mode, string Reason, string[] Members,
        string? RemovedAcceptanceId);
}
