namespace ProjectOS.Domain;

public sealed record TaskPlacement(Guid? MilestoneId = null, Guid? PhaseId = null, Guid? ParentTaskId = null);

public sealed record TaskDraft(string? Goal = null, string? Scope = null, string? InputSpec = null,
    string? OutputSpec = null, string? NextAction = null, int? EstimateMinutes = null, int? RemainingMinutes = null);

public enum TaskActionKind { Clarify, Unblock, Review }

public enum ReadinessCheck { Goal, Scope, InputOutput, Dependency, Acceptance, NextAction, Estimate }

public sealed record TaskReadiness(IReadOnlyList<ReadinessCheck> MissingChecks,
    IReadOnlyList<Guid> UnsatisfiedPrerequisites, IReadOnlyList<Guid> OpenBlockers)
{
    public int PassedChecks => 7 - MissingChecks.Count;
    public decimal ClarityPercent => 100m * PassedChecks / 7;
    public bool CanReady => MissingChecks.Count == 0 && UnsatisfiedPrerequisites.Count == 0 && OpenBlockers.Count == 0;

    public static TaskReadiness Evaluate(TaskDraft draft, bool dependenciesReviewed, bool hasCriterion,
        IReadOnlyList<Guid> unsatisfiedPrerequisites, IReadOnlyList<Guid> openBlockers)
    {
        var checks = new (ReadinessCheck Key, bool Passed)[]
        {
            (ReadinessCheck.Goal, HasText(draft.Goal)),
            (ReadinessCheck.Scope, HasText(draft.Scope)),
            (ReadinessCheck.InputOutput, HasText(draft.InputSpec) && HasText(draft.OutputSpec)),
            (ReadinessCheck.Dependency, dependenciesReviewed),
            (ReadinessCheck.Acceptance, hasCriterion),
            (ReadinessCheck.NextAction, HasText(draft.NextAction)),
            (ReadinessCheck.Estimate, draft.RemainingMinutes > 0)
        };
        return new(checks.Where(check => !check.Passed).Select(check => check.Key).ToArray(),
            unsatisfiedPrerequisites, openBlockers);
    }

    private static bool HasText(string? value) => !string.IsNullOrWhiteSpace(value);
}
