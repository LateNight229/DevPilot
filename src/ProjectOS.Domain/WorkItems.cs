namespace ProjectOS.Domain;

public sealed record TaskPlacement(Guid? MilestoneId = null, Guid? PhaseId = null, Guid? ParentTaskId = null);

public sealed record TaskDraft(string? Goal = null, string? Scope = null, string? InputSpec = null,
    string? OutputSpec = null, string? NextAction = null, int? EstimateMinutes = null, int? RemainingMinutes = null);
