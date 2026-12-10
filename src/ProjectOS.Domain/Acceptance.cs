namespace ProjectOS.Domain;

public enum AcceptanceOutcome { Pass, Fail, Attested, NotApplicable }

public enum MilestoneAcceptanceState { Incomplete, PendingAcceptance, Accepted, ReviewRequired }

public sealed record CriterionResult(Guid CriterionRevisionId, AcceptanceOutcome Outcome,
    IReadOnlyList<Guid> EvidenceIds, string? Attestation = null)
{
    public bool SupportsAcceptance(bool mandatory) => Outcome switch
    {
        AcceptanceOutcome.Pass => EvidenceIds.Count > 0,
        AcceptanceOutcome.Attested => !string.IsNullOrWhiteSpace(Attestation),
        AcceptanceOutcome.NotApplicable => !mandatory,
        _ => false
    };
}
