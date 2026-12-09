using System.Text.Json;

namespace ProjectOS.Application;

// RequestHash identifies the complete, canonical request, including command type and expected revisions.
public sealed record WorkspaceWrite<TCommand>(
    Guid CommandId, Guid WorkspaceId, string RequestHash, TCommand Command);

public sealed record WriteReceipt(Guid CommandId, JsonElement Result, DateTimeOffset CommittedAt);

public interface IWorkspaceWriter
{
    Task<WriteReceipt> ExecuteAsync<TCommand>(
        WorkspaceWrite<TCommand> write, CancellationToken cancellationToken = default);
}

// Handlers use the command scope and its transaction. Keep external I/O and nested writes outside it.
public interface IWorkspaceWriteHandler<in TCommand>
{
    Task<JsonElement> HandleAsync(TCommand command, CancellationToken cancellationToken);
}

public sealed class CommandIdConflictException(Guid commandId)
    : InvalidOperationException($"Command {commandId:D} has a different stored request.");
