using ProjectOS.Domain;

namespace ProjectOS.Application;

public sealed record PlanLeafInput(Guid TaskId, int? Weight, DateOnly? PlannedCompletionDate, bool Required = true);

public sealed record PlanMilestoneInput(Guid MilestoneId, string TimeZone, PlanWeightMode WeightMode,
    DateOnly? StartDate, DateOnly? DueDate, IReadOnlyList<PlanLeafInput> Leaves,
    int? RollupWeight = null, bool Required = true, string? ScheduleException = null);

// Replacement task IDs must occur in the new current scope. The source ID is the frozen baseline leaf ID.
public sealed record BaselineMappingInput(Guid OriginalLeafId, BaselineMappingMode Mode,
    IReadOnlyList<Guid> ReplacementTaskIds, string Reason);

public sealed record ApproveScopeRevision(Guid Id, long ExpectedHeadRevision, PlanRevisionKind Kind, string Reason,
    IReadOnlyList<PlanMilestoneInput> Milestones, IReadOnlyList<BaselineMappingInput> Mappings) : WorkItemChange(Id);

public sealed record PlanHeads(Guid? OriginalBaselineId, Guid? SelectedBaselineId, Guid? CurrentPlanId, long Revision);
public sealed record PinnedCriterion(Guid Id, bool Mandatory);
public sealed record PlanDeliverable(string Title, string? Scope, string? Deliverable,
    IReadOnlyList<PinnedCriterion> Criteria, DateTimeOffset CapturedAt, string? ScheduleException = null);
public sealed record PlanLeaf(Guid Id, Guid TaskId, int? Weight, DateOnly? PlannedCompletionDate,
    DateTimeOffset? PlannedCompletionExclusive, bool Required, PlanDeliverable Spec);
public sealed record PlanMilestone(Guid Id, Guid MilestoneId, string TimeZone, PlanWeightMode WeightMode,
    DateOnly? StartDate, DateOnly? DueDate, DateTimeOffset? DueExclusive,
    int? RollupWeight, bool Required, PlanDeliverable Spec, IReadOnlyList<PlanLeaf> Leaves);
public sealed record ApprovedPlan(Guid Id, long Version, Guid? ParentId, PlanRevisionKind Kind, string Reason,
    DateTimeOffset ApprovedAt, string ApprovedBy, IReadOnlyList<PlanMilestone> Milestones);

public sealed record BaselineLeafDelivery(Guid LeafId, int? Weight, BaselineMappingMode Mode,
    IReadOnlyList<Guid> ReplacementLeafIds, bool? Earned);

public interface IScopePlanReader
{
    Task<PlanHeads?> GetHeadsAsync(Guid workspaceId, Guid projectId, CancellationToken cancellationToken = default);
    Task<ApprovedPlan?> GetRevisionAsync(Guid workspaceId, Guid projectId, Guid revisionId,
        CancellationToken cancellationToken = default);
    // Reports effective acceptance at read time for the selected pair of approved revision IDs.
    Task<IReadOnlyList<BaselineLeafDelivery>> GetBaselineDeliveryAsync(Guid workspaceId, Guid projectId,
        Guid baselineId, Guid currentPlanId, CancellationToken cancellationToken = default);
}
