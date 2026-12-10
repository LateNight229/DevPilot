using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using ProjectOS.Domain;

namespace ProjectOS.Application;

[JsonDerivedType(typeof(AddMilestone), nameof(AddMilestone))]
[JsonDerivedType(typeof(AddPhase), nameof(AddPhase))]
[JsonDerivedType(typeof(AddTaskDraft), nameof(AddTaskDraft))]
[JsonDerivedType(typeof(ChangeTaskParent), nameof(ChangeTaskParent))]
public abstract record WorkItemChange(Guid Id);

public sealed record AddMilestone(Guid Id, string Code, string Title, Guid? GoalId = null,
    string? Deliverable = null) : WorkItemChange(Id);

public sealed record AddPhase(Guid Id, Guid MilestoneId, string Name, int SortOrder = 0) : WorkItemChange(Id);

public sealed record AddTaskDraft(Guid Id, string Code, string Title, TaskPlacement Placement,
    TaskDraft Draft, bool IsContainer = false) : WorkItemChange(Id);

public sealed record ChangeTaskParent(Guid Id, Guid? ParentTaskId) : WorkItemChange(Id);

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

public sealed class WorkItemWriteException(string reason, Exception? innerException = null)
    : InvalidOperationException(reason, innerException);
