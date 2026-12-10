using ProjectOS.Domain;

namespace ProjectOS.Application;

public abstract record AcceptanceChange(Guid Id) : WorkItemChange(Id);

public sealed record AddMilestoneCriterion(Guid Id, Guid MilestoneId, string Code, string Statement,
    bool Mandatory = true) : AcceptanceChange(Id);
public sealed record ReviseCriterion(Guid Id, string Statement, bool Mandatory, string Reason) : AcceptanceChange(Id);
public sealed record RetireCriterion(Guid Id, string Reason) : AcceptanceChange(Id);
public sealed record RecordMilestoneEvidence(Guid Id, Guid MilestoneId, string Reference) : AcceptanceChange(Id);
public sealed record SubmitTaskReview(Guid Id, string Reason) : AcceptanceChange(Id);
public sealed record ReturnTaskForRework(Guid Id, string Reason) : AcceptanceChange(Id);
public sealed record AcceptTask(Guid Id, long ExpectedNodeRevision, string Reason, IReadOnlyList<CriterionResult> Results)
    : AcceptanceChange(Id);
public sealed record AcceptMilestone(Guid Id, long ExpectedNodeRevision, string Reason, IReadOnlyList<CriterionResult> Results)
    : AcceptanceChange(Id);
public sealed record ReopenTask(Guid Id, string Reason, int RemainingMinutes) : AcceptanceChange(Id);
public sealed record ReopenMilestone(Guid Id, string Reason) : AcceptanceChange(Id);
public sealed record CancelTask(Guid Id, string Reason) : AcceptanceChange(Id);
public sealed record RestoreCancelledTask(Guid Id, string Reason) : AcceptanceChange(Id);

public sealed record AcceptanceCriterion(Guid Id, Guid RevisionId, string Code, string Statement, bool Mandatory);

public sealed record AcceptanceChecklist(long NodeRevision, IReadOnlyList<AcceptanceCriterion> Criteria);
