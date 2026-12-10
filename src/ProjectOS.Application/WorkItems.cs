using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using ProjectOS.Domain;

namespace ProjectOS.Application;

[JsonDerivedType(typeof(AddMilestone), nameof(AddMilestone))]
[JsonDerivedType(typeof(AddPhase), nameof(AddPhase))]
[JsonDerivedType(typeof(AddTaskDraft), nameof(AddTaskDraft))]
[JsonDerivedType(typeof(ChangeTaskParent), nameof(ChangeTaskParent))]
[JsonDerivedType(typeof(AddDependency), nameof(AddDependency))]
[JsonDerivedType(typeof(RetireDependency), nameof(RetireDependency))]
[JsonDerivedType(typeof(UpdateTaskDraft), nameof(UpdateTaskDraft))]
[JsonDerivedType(typeof(AddTaskCriterion), nameof(AddTaskCriterion))]
[JsonDerivedType(typeof(MarkTaskReady), nameof(MarkTaskReady))]
[JsonDerivedType(typeof(StartTask), nameof(StartTask))]
[JsonDerivedType(typeof(OpenTaskBlocker), nameof(OpenTaskBlocker))]
[JsonDerivedType(typeof(ResolveTaskBlocker), nameof(ResolveTaskBlocker))]
[JsonDerivedType(typeof(AddTaskAction), nameof(AddTaskAction))]
[JsonDerivedType(typeof(RecordTaskEvidence), nameof(RecordTaskEvidence))]
public abstract record WorkItemChange(Guid Id);

public sealed record AddMilestone(Guid Id, string Code, string Title, Guid? GoalId = null,
    string? Deliverable = null) : WorkItemChange(Id);

public sealed record AddPhase(Guid Id, Guid MilestoneId, string Name, int SortOrder = 0) : WorkItemChange(Id);

public sealed record AddTaskDraft(Guid Id, string Code, string Title, TaskPlacement Placement,
    TaskDraft Draft, bool IsContainer = false) : WorkItemChange(Id);

public sealed record ChangeTaskParent(Guid Id, Guid? ParentTaskId) : WorkItemChange(Id);

public sealed record AddDependency(Guid Id, Guid PrerequisiteId, Guid DependentId, string? Reason = null)
    : WorkItemChange(Id);
public sealed record RetireDependency(Guid Id) : WorkItemChange(Id);
public sealed record UpdateTaskDraft(Guid Id, TaskDraft Draft) : WorkItemChange(Id);
public sealed record AddTaskCriterion(Guid Id, Guid TaskId, string Code, string Statement) : WorkItemChange(Id);
public sealed record MarkTaskReady(Guid Id, bool DependenciesReviewed) : WorkItemChange(Id);
public sealed record StartTask(Guid Id) : WorkItemChange(Id);
public sealed record OpenTaskBlocker(Guid Id, Guid TaskId, string Summary, string NextAction) : WorkItemChange(Id);
public sealed record ResolveTaskBlocker(Guid Id, string Resolution) : WorkItemChange(Id);
public sealed record AddTaskAction(Guid Id, Guid TaskId, TaskActionKind Kind, string IssueKey, string Title,
    int EstimateMinutes) : WorkItemChange(Id);
public sealed record RecordTaskEvidence(Guid Id, Guid TaskId, string Reference) : WorkItemChange(Id);

public sealed record WorkItemWriteRequest(Guid WorkspaceId, Guid DeviceId, Guid CorrelationId, Guid ProjectId,
    long ExpectedWorkspaceRevision, WorkItemChange Change);

public sealed record CommitWorkItemChange(Guid CommandId, WorkItemWriteRequest Request);

public interface IWorkItemReader
{
    Task<IReadOnlyList<Guid>> ListScopeLeafIdsAsync(Guid workspaceId, Guid projectId,
        CancellationToken cancellationToken = default);
}

public sealed class WorkItemService(IWorkspaceWriter writer, IWorkItemReader reader)
{
    public Task<IReadOnlyList<Guid>> ListScopeLeafIdsAsync(Guid workspaceId, Guid projectId,
        CancellationToken cancellationToken = default) =>
        reader.ListScopeLeafIdsAsync(workspaceId, projectId, cancellationToken);

    public Task<WriteReceipt> SaveAsync(Guid commandId, WorkItemWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CommitWorkItemChange(commandId, request);
        var hash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(command)));
        return writer.ExecuteAsync(new WorkspaceWrite<CommitWorkItemChange>(commandId, request.WorkspaceId,
            hash, command), cancellationToken);
    }
}

public class WorkItemWriteException(string reason, Exception? innerException = null)
    : InvalidOperationException(reason, innerException);

public sealed class TaskReadinessException(TaskReadiness readiness)
    : WorkItemWriteException("The task did not pass the readiness gate.")
{
    public TaskReadiness Readiness { get; } = readiness;
}

public sealed class DependencyCycleException(IReadOnlyList<Guid> cycle)
    : WorkItemWriteException("The dependency would create a cycle.")
{
    public IReadOnlyList<Guid> Cycle { get; } = cycle;
}
