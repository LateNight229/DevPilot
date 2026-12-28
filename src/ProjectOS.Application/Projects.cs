using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using ProjectOS.Domain;

namespace ProjectOS.Application;

public sealed record ProjectDetails(string Name, string? Description, int? ValueRating, string[] Tags,
    DateOnly? NextReviewDate,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? PlannedHoursPerWeek = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ProjectProfile? Profile = null);

public sealed record ProjectProfile(string? Scope, int Priority, string? RepoPath, DateOnly? Deadline,
    Guid? NextTaskId, string Goal);

public sealed record ProjectLeaf(Guid Id, string Code, string Title, string? State, string? Blocker,
    string[] Dependencies, string? Milestone, string? Phase, long? AcceptedAt);

public sealed record RoadmapNode(Guid Id, string Kind, Guid? ParentId, string Title, int Order,
    string? Code, DateOnly? Deadline, Guid[] Prerequisites);

public sealed record PortfolioProject(Guid Id, string Code, string Name, ProjectLifecycle Lifecycle, string[] Tags);

public sealed record GoalDetails(string Title, string? Description, bool Required = true);

public sealed record ProjectSnapshot(Guid Id, Guid WorkspaceId, string Code, ProjectDetails Details,
    ProjectLifecycle Lifecycle, ProjectLifecycle? PreviousLifecycle, string? PauseReason,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, DateTimeOffset? ActivatedAt,
    DateTimeOffset? ResumedAt, long Revision, IReadOnlyList<ProjectGoalSnapshot> Goals,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ProjectLeaf[]? Leaves = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] RoadmapNode[]? Roadmap = null);

public sealed record ProjectGoalSnapshot(Guid Id, GoalDetails Details, DateTimeOffset? RetiredAt, long Revision);

[JsonDerivedType(typeof(RegisterProject), nameof(RegisterProject))]
[JsonDerivedType(typeof(EditProject), nameof(EditProject))]
[JsonDerivedType(typeof(AddProjectGoal), nameof(AddProjectGoal))]
[JsonDerivedType(typeof(EditProjectGoal), nameof(EditProjectGoal))]
[JsonDerivedType(typeof(RetireProjectGoal), nameof(RetireProjectGoal))]
[JsonDerivedType(typeof(ChangeProjectLifecycle), nameof(ChangeProjectLifecycle))]
[JsonDerivedType(typeof(ImportRoadmap), nameof(ImportRoadmap))]
[JsonDerivedType(typeof(SaveRoadmapNode), nameof(SaveRoadmapNode))]
public abstract record ProjectChange;

public sealed record RegisterProject(string Code, ProjectDetails Details, GoalDetails[] InitialGoals) : ProjectChange;
public sealed record EditProject(ProjectDetails Details) : ProjectChange;
public sealed record AddProjectGoal(GoalDetails Details) : ProjectChange;
public sealed record EditProjectGoal(Guid GoalId, long ExpectedGoalRevision, GoalDetails Details) : ProjectChange;
public sealed record RetireProjectGoal(Guid GoalId, long ExpectedGoalRevision) : ProjectChange;
public sealed record ChangeProjectLifecycle(ProjectLifecycle Target, ProjectLifecycleReview Review) : ProjectChange;
public sealed record SaveRoadmapNode(RoadmapNode Node, bool Create) : ProjectChange;

public sealed record ProjectWriteRequest(Guid WorkspaceId, Guid DeviceId, Guid CorrelationId, Guid ProjectId,
    long ExpectedRevision, ProjectChange Change);

public sealed record CommitProjectChange(Guid CommandId, ProjectWriteRequest Request);

public sealed record ImportRoadmap(string Document, string Hash, string Reason) : ProjectChange;

public interface IProjectReader
{
    Task<RoadmapPreview> PreviewAsync(Guid workspace, Guid project, string document, CancellationToken token);

    Task<IReadOnlyList<PortfolioProject>> ListAsync(Guid workspaceId, CancellationToken cancellationToken = default);

    Task<ProjectSnapshot?> ReadAsync(Guid workspaceId, Guid projectId, CancellationToken cancellationToken = default);
}

public sealed class ProjectService(IWorkspaceWriter writer, IProjectReader reader)
{
    public Task<IReadOnlyList<PortfolioProject>> ListAsync(Guid workspaceId, CancellationToken cancellationToken = default) =>
        reader.ListAsync(workspaceId, cancellationToken);

    public Task<ProjectSnapshot?> ReadAsync(Guid workspaceId, Guid projectId, CancellationToken cancellationToken = default) =>
        reader.ReadAsync(workspaceId, projectId, cancellationToken);

    public Task<WriteReceipt> SaveAsync(Guid commandId, ProjectWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        // Freeze array-valued inputs before hashing and handing them to the queued writer.
        var command = new CommitProjectChange(commandId, request);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(command);
        var frozen = JsonSerializer.Deserialize<CommitProjectChange>(bytes)!;
        var hash = Convert.ToHexString(SHA256.HashData(bytes));
        return writer.ExecuteAsync(new WorkspaceWrite<CommitProjectChange>(commandId, request.WorkspaceId,
            hash, frozen), cancellationToken);
    }
}

public sealed class ProjectWriteException(string reason) : InvalidOperationException(reason);
