using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed class WorkspacePersistenceTests : IAsyncLifetime
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "ProjectOS.T005", Guid.NewGuid().ToString("N"));
    private readonly Guid workspaceId = Guid.NewGuid();

    private string DatabasePath => Path.Combine(directory, "workspace.db");

    public Task InitializeAsync() => Task.CompletedTask;

    public Task DisposeAsync()
    {
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }

        return Task.CompletedTask;
    }

    [Fact]
    public async Task EmptyFileMigratesWithWalAndForeignKeysOnEveryScopedConnection()
    {
        Directory.CreateDirectory(directory);
        await File.WriteAllBytesAsync(DatabasePath, []);
        await using var provider = await OpenWorkspaceAsync();
        await provider.GetRequiredService<WorkspaceDatabase>().InitializeAsync();
        Assert.Equal(8L, await ScalarAsync("PRAGMA user_version;"));
        Assert.Equal("workspace,command_receipt",
            await ScalarAsync("""
                SELECT group_concat(name) FROM
                    (SELECT name FROM sqlite_schema WHERE name IN ('workspace', 'command_receipt') ORDER BY name DESC);
                """));

        for (var index = 0; index < 2; index++)
        {
            await using var scope = provider.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
            Assert.False(context.Database.HasPendingModelChanges());
            await context.Database.OpenConnectionAsync();
            using var command = context.Database.GetDbConnection().CreateCommand();
            command.CommandText = "PRAGMA foreign_keys;";
            Assert.Equal(1L, await command.ExecuteScalarAsync());
            command.CommandText = "PRAGMA journal_mode;";
            Assert.Equal("wal", await command.ExecuteScalarAsync());
            command.CommandText = """
                INSERT INTO command_receipt (command_id, workspace_id, request_hash, result, committed_at)
                VALUES ('bad', 'missing', 'hash', '{}', 0);
                """;
            var error = await Assert.ThrowsAsync<SqliteException>(() => command.ExecuteNonQueryAsync());
            Assert.Equal(787, error.SqliteExtendedErrorCode);
        }

        Assert.Equal("ok", await ScalarAsync("PRAGMA integrity_check;"));
        Assert.Null(await ScalarAsync("PRAGMA foreign_key_check;"));
    }

    [Fact]
    public async Task FailedCommandRollsBackAFlushedMutationAndCanBeRetried()
    {
        await using var provider = await OpenWorkspaceAsync();
        var writer = provider.GetRequiredService<IWorkspaceWriter>();
        var command = NewCommand(async (context, token) =>
        {
            await CreateWorkspaceAsync(context, token);
            throw new InvalidOperationException("Injected failure after save.");
        });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => writer.ExecuteAsync(command));
        Assert.Equal("Injected failure after save.", error.Message);
        Assert.Equal(0L, await ScalarAsync("SELECT count(*) FROM workspace;"));
        Assert.Equal(0L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));

        await writer.ExecuteAsync(command with { Command = CreateWorkspaceAsync });
        Assert.Equal(1L, await ScalarAsync("SELECT count(*) FROM workspace;"));
        Assert.Equal(1L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));
    }

    [Fact]
    public async Task ReplayAfterReopeningReturnsOriginalReceiptAndRejectsDifferentHash()
    {
        var command = NewCommand(CreateWorkspaceAsync);
        WriteReceipt original;
        await using (var provider = await OpenWorkspaceAsync())
        {
            original = await provider.GetRequiredService<IWorkspaceWriter>().ExecuteAsync(command);
        }

        await using var reopened = await OpenWorkspaceAsync();
        var writer = reopened.GetRequiredService<IWorkspaceWriter>();
        var replay = await writer.ExecuteAsync(command with
        {
            Command = (_, _) => throw new InvalidOperationException("Replay must skip the handler.")
        });
        Assert.Equal(original.CommandId, replay.CommandId);
        Assert.Equal(original.Result.GetRawText(), replay.Result.GetRawText());
        Assert.Equal(original.CommittedAt, replay.CommittedAt);

        await Assert.ThrowsAsync<CommandIdConflictException>(() =>
            writer.ExecuteAsync(command with { RequestHash = "different" }));
        Assert.Equal(1L, await ScalarAsync("SELECT count(*) FROM workspace;"));
        Assert.Equal(1L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));
        Assert.Equal(workspaceId.ToString("D"), await ScalarAsync("SELECT id FROM workspace;"));
    }

    [Fact]
    public async Task ConcurrentWritesCheckingSameRevisionHaveOneWinner()
    {
        await using var provider = await OpenWorkspaceAsync();
        var writer = provider.GetRequiredService<IWorkspaceWriter>();
        await writer.ExecuteAsync(NewCommand(CreateWorkspaceAsync));
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        async Task<JsonElement> UpdateRevision(WorkspaceDbContext context, CancellationToken token)
        {
            var workspace = await context.Workspaces.SingleAsync(token);
            if (workspace.Revision != 0)
            {
                throw new DbUpdateConcurrencyException("Expected workspace revision 0.");
            }

            workspace.Revision++;
            return JsonSerializer.SerializeToElement(workspace.Revision);
        }

        var first = writer.ExecuteAsync(NewCommand(async (context, token) =>
        {
            started.SetResult();
            await release.Task.WaitAsync(token);
            return await UpdateRevision(context, token);
        }));
        Task<WriteReceipt> second;
        try
        {
            await started.Task.WaitAsync(TimeSpan.FromSeconds(10));
            second = writer.ExecuteAsync(NewCommand(UpdateRevision));
            Assert.False(second.IsCompleted);
        }
        finally
        {
            release.TrySetResult();
        }

        Assert.Equal(1L, (await first).Result.GetInt64());
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second);
        Assert.Equal(1L, await ScalarAsync("SELECT revision FROM workspace;"));
        Assert.Equal(2L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));
    }

    [Fact]
    public async Task CancellationAfterSaveRollsBackAndCancelsQueuedAndWaitingCommands()
    {
        await using var provider = await OpenWorkspaceAsync(capacity: 1);
        var writer = provider.GetRequiredService<IWorkspaceWriter>();
        using var runningCancellation = new CancellationTokenSource();
        using var queuedCancellation = new CancellationTokenSource();
        using var waitingCancellation = new CancellationTokenSource();
        var saved = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var running = writer.ExecuteAsync(NewCommand(async (context, token) =>
        {
            await CreateWorkspaceAsync(context, token);
            saved.SetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return JsonSerializer.SerializeToElement("unreachable");
        }), runningCancellation.Token);

        Task<WriteReceipt> queued;
        try
        {
            await saved.Task.WaitAsync(TimeSpan.FromSeconds(10));
            var mustNotRun = NewCommand((_, _) => throw new InvalidOperationException("Canceled handler ran."));
            queued = writer.ExecuteAsync(mustNotRun, queuedCancellation.Token);
            var waiting = writer.ExecuteAsync(mustNotRun, waitingCancellation.Token);
            queuedCancellation.Cancel();
            waitingCancellation.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting.WaitAsync(TimeSpan.FromSeconds(10)));
            Assert.False(queued.IsCompleted);
        }
        finally
        {
            runningCancellation.Cancel();
        }

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => running);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => queued);
        Assert.Equal(0L, await ScalarAsync("SELECT count(*) FROM workspace;"));
        Assert.Equal(0L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));
        await writer.ExecuteAsync(NewCommand(CreateWorkspaceAsync));
        Assert.Equal(1L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));
    }

    [Theory]
    [InlineData("PRAGMA user_version = 9;")]
    [InlineData("INSERT INTO __EFMigrationsHistory VALUES ('20261210000200_Unknown', '10.0.15');")]
    public async Task UnsupportedSchemaRefusesStartupAndWriterBeforeMutation(string change)
    {
        await using var provider = await OpenWorkspaceAsync();
        await ScalarAsync(change);
        Assert.Equal("delete", await ScalarAsync("PRAGMA journal_mode = DELETE;"));
        await Assert.ThrowsAsync<UnsupportedWorkspaceSchemaException>(() =>
            provider.GetRequiredService<WorkspaceDatabase>().InitializeAsync());

        var write = NewCommand((_, _) => throw new InvalidOperationException("Guard must skip the handler."));
        await Assert.ThrowsAsync<UnsupportedWorkspaceSchemaException>(() =>
            provider.GetRequiredService<IWorkspaceWriter>().ExecuteAsync(write));
        Assert.Equal("delete", await ScalarAsync("PRAGMA journal_mode;"));
        Assert.Equal(0L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));
    }

    [Fact]
    public async Task CompetingSqliteWriterTimesOutAndRetrySucceedsAfterRelease()
    {
        await using var provider = await OpenWorkspaceAsync();
        var writer = provider.GetRequiredService<IWorkspaceWriter>();
        await using var scope = provider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
        var command = NewCommand(CreateWorkspaceAsync);

        await using (var lockTransaction = await context.Database.BeginTransactionAsync())
        {
            var pending = writer.ExecuteAsync(command);
            var error = await Assert.ThrowsAsync<SqliteException>(() => pending.WaitAsync(TimeSpan.FromSeconds(10)));
            Assert.Equal(5, error.SqliteErrorCode);
        }

        Assert.Equal(0L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));
        await writer.ExecuteAsync(command);
        Assert.Equal(1L, await ScalarAsync("SELECT count(*) FROM command_receipt;"));
    }

    private WorkspaceWrite<Func<WorkspaceDbContext, CancellationToken, Task<JsonElement>>> NewCommand(
        Func<WorkspaceDbContext, CancellationToken, Task<JsonElement>> handler) =>
        new(Guid.NewGuid(), workspaceId, "test-request-hash", handler);

    private async Task<JsonElement> CreateWorkspaceAsync(WorkspaceDbContext context, CancellationToken token)
    {
        context.Workspaces.Add(new WorkspaceRow { Id = workspaceId, Name = "Test", CreatedAt = DateTimeOffset.UtcNow });
        await context.SaveChangesAsync(token);
        return JsonSerializer.SerializeToElement(workspaceId);
    }

    private async Task<ServiceProvider> OpenWorkspaceAsync(int capacity = 256)
    {
        var database = new WorkspaceDatabase(DatabasePath);
        await database.InitializeAsync();
        var services = new ServiceCollection().AddWorkspacePersistence(DatabasePath, capacity);
        services.AddScoped<IWorkspaceWriteHandler<Func<WorkspaceDbContext, CancellationToken, Task<JsonElement>>>,
            TestHandler>();
        return services.BuildServiceProvider(validateScopes: true);
    }

    private async Task<object?> ScalarAsync(string sql)
    {
        await using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWrite,
            Pooling = false,
            ForeignKeys = true
        }.ToString());
        await connection.OpenAsync();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }

    private sealed class TestHandler(WorkspaceDbContext context)
        : IWorkspaceWriteHandler<Func<WorkspaceDbContext, CancellationToken, Task<JsonElement>>>
    {
        public Task<JsonElement> HandleAsync(Func<WorkspaceDbContext, CancellationToken, Task<JsonElement>> command,
            CancellationToken cancellationToken) => command(context, cancellationToken);
    }
}
