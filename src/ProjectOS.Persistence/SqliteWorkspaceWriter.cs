using System.Text.Json;
using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;

namespace ProjectOS.Persistence;

internal sealed class SqliteWorkspaceWriter : IWorkspaceWriter, IWorkspaceRecovery, IAsyncDisposable
{
    private readonly IServiceScopeFactory scopeFactory;
    private readonly WorkspaceDatabase database;
    private readonly Channel<Func<Task>> queue;
    private readonly Task worker;
    private readonly AsyncLocal<bool> handlingCommand = new();

    public SqliteWorkspaceWriter(IServiceScopeFactory scopeFactory, WorkspaceDatabase database, int capacity)
    {
        this.scopeFactory = scopeFactory;
        this.database = database;
        queue = Channel.CreateBounded<Func<Task>>(new BoundedChannelOptions(capacity)
        {
            SingleReader = true,
            FullMode = BoundedChannelFullMode.Wait
        });
        worker = Task.Run(ProcessQueueAsync);
    }

    public WorkspaceDatabaseState State => database.State;

    public Task InitializeAsync(CancellationToken cancellationToken) =>
        EnqueueAsync(async () =>
        {
            await database.InitializeAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }, cancellationToken);

    public Task<WorkspaceBackupManifest> BackupAsync(string backupDirectory, Guid workspaceId,
        CancellationToken cancellationToken) =>
        EnqueueAsync(() => database.BackupAsync(backupDirectory, workspaceId, cancellationToken), cancellationToken);

    public Task RestoreAsync(string backupDirectory, Guid workspaceId, CancellationToken cancellationToken) =>
        EnqueueAsync(async () =>
        {
            await database.RestoreAsync(backupDirectory, workspaceId, cancellationToken).ConfigureAwait(false);
            return true;
        }, cancellationToken);

    public Task<WriteReceipt> ExecuteAsync<TCommand>(WorkspaceWrite<TCommand> write,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(write.RequestHash);
        return EnqueueAsync(() => database.WithAccessAsync(() => ExecuteTransactionAsync(write, cancellationToken),
            true, cancellationToken), cancellationToken);
    }

    private async Task<T> EnqueueAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken)
    {
        if (handlingCommand.Value)
        {
            throw new InvalidOperationException("A workspace queue operation cannot enqueue another operation.");
        }
        var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        await queue.Writer.WriteAsync(async () =>
        {
            try
            {
                handlingCommand.Value = true;
                result.SetResult(await operation().ConfigureAwait(false));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                result.SetCanceled(cancellationToken);
            }
            catch (Exception exception)
            {
                result.SetException(exception);
            }
            finally
            {
                handlingCommand.Value = false;
            }
        }, cancellationToken).ConfigureAwait(false);

        // Once admitted, observe the worker's decision so a completed commit is never reported as canceled.
        return await result.Task.ConfigureAwait(false);
    }

    private async Task ProcessQueueAsync()
    {
        await foreach (var execute in queue.Reader.ReadAllAsync().ConfigureAwait(false))
        {
            await execute().ConfigureAwait(false);
        }
    }

    private async Task<WriteReceipt> ExecuteTransactionAsync<TCommand>(WorkspaceWrite<TCommand> write,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
        await context.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        var connection = context.Database.GetDbConnection();
        await WorkspaceDatabase.SetFullSynchronousAsync(connection, cancellationToken).ConfigureAwait(false);

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken)
            .ConfigureAwait(false);
        await WorkspaceDatabase.CheckSchemaAsync(connection, transaction.GetDbTransaction(), allowEmpty: false,
            cancellationToken).ConfigureAwait(false);

        var existing = await context.Receipts.FindAsync([write.CommandId], cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            if (existing.WorkspaceId != write.WorkspaceId
                || !StringComparer.Ordinal.Equals(existing.RequestHash, write.RequestHash))
            {
                throw new CommandIdConflictException(write.CommandId);
            }

            return new WriteReceipt(existing.CommandId, JsonSerializer.Deserialize<JsonElement>(existing.Result),
                DateTimeOffset.FromUnixTimeMilliseconds(existing.CommittedAt));
        }

        var handler = scope.ServiceProvider.GetRequiredService<IWorkspaceWriteHandler<TCommand>>();
        var payload = (await handler.HandleAsync(write.Command, cancellationToken).ConfigureAwait(false)).Clone();
        var committedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        context.Receipts.Add(new CommandReceiptRow
        {
            CommandId = write.CommandId,
            WorkspaceId = write.WorkspaceId,
            RequestHash = write.RequestHash,
            Result = payload.GetRawText(),
            CommittedAt = committedAt
        });

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        await transaction.CommitAsync(CancellationToken.None).ConfigureAwait(false);
        return new WriteReceipt(write.CommandId, payload, DateTimeOffset.FromUnixTimeMilliseconds(committedAt));
    }

    public async ValueTask DisposeAsync()
    {
        queue.Writer.TryComplete();
        await worker.ConfigureAwait(false);
    }
}
