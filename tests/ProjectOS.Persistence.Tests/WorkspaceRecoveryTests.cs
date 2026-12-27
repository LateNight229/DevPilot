using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed class WorkspaceRecoveryTests : IDisposable
{
    private const string LegacyMigration = "20261209000000_InitialWorkspace";
    private const string ChildDirectoryVariable = "PROJECTOS_T007_CRASH_FIXTURE";
    private const string ChildPhaseVariable = "PROJECTOS_T007_CRASH_PHASE";
    private readonly string directory = Path.Combine(Path.GetTempPath(), "ProjectOS.T007", Guid.NewGuid().ToString("N"));
    private readonly Guid workspaceId = Guid.Parse("178e5680-a9d0-4f57-a0e2-e6f6af53719c");

    [Fact]
    public async Task RestoresCommittedWalDataIntoBlankWorkspace()
    {
        await using var source = await CreateWorkspaceAsync("source.db", "from WAL");
        var original = Path.Combine(directory, "source.db");
        using var committedWal = Open(original);
        Sql(committedWal, "UPDATE workspace SET revision = 9;");
        Assert.True(new FileInfo(original + "-wal").Length > 0);
        var report = await WorkspaceDatabase.VerifySnapshotAsync(original, workspaceId);
        using var inventory = JsonDocument.Parse(report);
        Assert.Equal(1, inventory.RootElement.GetProperty("inventory").GetProperty("workspace")
            .GetProperty("count").GetInt32());

        var backup = Path.Combine(directory, "snapshot");
        var manifest = await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspaceId);
        Assert.Equal(workspaceId, manifest.WorkspaceId);
        Assert.Equal(8, manifest.SchemaVersion);

        var target = Path.Combine(directory, "blank.db");
        await using var restored = Provider(target);
        var recovery = restored.GetRequiredService<IWorkspaceRecovery>();
        await recovery.RestoreAsync(backup, workspaceId);
        Assert.Equal(WorkspaceDatabaseState.Ready, recovery.State);
        AssertHealthy(target, "from WAL", 9);
        await Assert.ThrowsAsync<InvalidDataException>(() => recovery.RestoreAsync(backup, Guid.NewGuid()));
        AssertHealthy(target, "from WAL", 9);
    }

    [Fact]
    public async Task InventoryRejectsOrphanedDevice()
    {
        await using var source = await CreateWorkspaceAsync("source.db", "orphan");
        var path = Path.Combine(directory, "source.db");
        using var connection = Open(path);
        Sql(connection, "PRAGMA foreign_keys=OFF;");
        Sql(connection, "INSERT INTO device VALUES ('orphan', 'missing', 'test', 123, NULL, NULL);");
        await Assert.ThrowsAsync<InvalidDataException>(() => WorkspaceDatabase.VerifySnapshotAsync(path, workspaceId));
    }

    [Fact]
    public async Task InvalidChecksumPreservesDatabaseBytesRevisionAuditAndIntegrity()
    {
        await using var source = await CreateWorkspaceAsync("source.db", "incoming");
        var backup = Path.Combine(directory, "snapshot");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspaceId);
        await File.AppendAllTextAsync(Path.Combine(backup, "workspace.db"), "tampered");

        var current = Path.Combine(directory, "current.db");
        await using var target = await CreateWorkspaceAsync("current.db", "original");
        using (var connection = Open(current))
        {
            Sql(connection, "UPDATE workspace SET revision = 11;");
            Sql(connection, """
                INSERT INTO audit_event
                  (id, workspace_id, command_id, correlation_id, actor, source, entity_kind, entity_id, operation,
                   occurred_at, recorded_at)
                SELECT 'fixture-audit', id, 'fixture-command', 'fixture-correlation', 'owner', 'test', 'workspace', id,
                       'fixture', 123, 123 FROM workspace;
                """);
        }

        var originalHash = Hash(current);
        var recovery = target.GetRequiredService<IWorkspaceRecovery>();
        var failure = await Assert.ThrowsAsync<InvalidDataException>(() => recovery.RestoreAsync(backup, workspaceId));
        Assert.Contains("checksum", failure.Message);
        Assert.Equal(originalHash, Hash(current));
        Assert.Equal(WorkspaceDatabaseState.Ready, recovery.State);
        AssertHealthy(current, "original", 11);
        using var reopened = Open(current);
        Assert.Equal("fixture-audit", Sql(reopened, "SELECT id FROM audit_event;"));
    }

    [Fact]
    public async Task MigrationDiskFullEntersSafeModeAndVerifiedLegacyBackupCanBeRestored()
    {
        var databasePath = await CreateLegacyAsync();
        var originalHash = Hash(databasePath);
        await using (var provider = Provider(databasePath))
        {
            var database = provider.GetRequiredService<WorkspaceDatabase>();
            database.BeforeMigration = connection => Sql(connection, "PRAGMA max_page_count = 1;");
            var recovery = provider.GetRequiredService<IWorkspaceRecovery>();
            var error = await Assert.ThrowsAsync<SqliteException>(() => recovery.InitializeAsync());
            Assert.Equal(13, error.SqliteErrorCode);
            Assert.Equal(WorkspaceDatabaseState.SafeMode, recovery.State);
            var write = new WorkspaceWrite<string>(Guid.NewGuid(), workspaceId, "blocked", "blocked");
            await Assert.ThrowsAsync<WorkspaceSafeModeException>(() =>
                provider.GetRequiredService<IWorkspaceWriter>().ExecuteAsync(write));
            Assert.Equal(originalHash, Hash(databasePath));
            AssertHealthy(databasePath, "legacy", 12, schema: 1);
        }

        var verifiedBackup = Assert.Single(Directory.GetDirectories(databasePath + ".backups"));
        AssertHealthy(Path.Combine(verifiedBackup, "workspace.db"), "legacy", 12, schema: 1);
        var restoredPath = Path.Combine(directory, "recovered.db");
        await using var restored = Provider(restoredPath);
        await restored.GetRequiredService<IWorkspaceRecovery>().RestoreAsync(verifiedBackup, workspaceId);
        AssertHealthy(restoredPath, "legacy", 12);
    }

    [Fact]
    public async Task LegacyStartupPublishesVerifiedBackupAndMigratesStagedCopy()
    {
        var path = await CreateLegacyAsync();
        await using var provider = Provider(path);
        await provider.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        AssertHealthy(path, "legacy", 12);
        var backup = Assert.Single(Directory.GetDirectories(path + ".backups"));
        AssertHealthy(Path.Combine(backup, "workspace.db"), "legacy", 12, schema: 1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DiskFullFaultKeepsOriginalAndDoesNotPublishPartialBackup(bool restoring)
    {
        await using var provider = await CreateWorkspaceAsync("current.db", "original");
        var path = Path.Combine(directory, "current.db");
        var originalHash = Hash(path);
        var backup = Path.Combine(directory, "snapshot");
        var recovery = provider.GetRequiredService<IWorkspaceRecovery>();
        var database = provider.GetRequiredService<WorkspaceDatabase>();
        if (restoring)
        {
            await recovery.BackupAsync(backup, workspaceId);
        }

        database.OnRecoveryCheckpoint = (point, _) =>
        {
            if (point == (restoring ? RecoveryCheckpoint.BeforeRestoreSwap : RecoveryCheckpoint.BeforeBackupPublish))
            {
                throw new IOException("Injected disk-full fault.", unchecked((int)0x80070070));
            }
        };
        var error = await Assert.ThrowsAsync<IOException>(() => restoring
            ? recovery.RestoreAsync(backup, workspaceId)
            : recovery.BackupAsync(backup, workspaceId));
        Assert.Equal(unchecked((int)0x80070070), error.HResult);
        Assert.Equal(restoring, Directory.Exists(backup));
        Assert.Empty(Directory.GetFileSystemEntries(directory, "*.pending"));
        Assert.Equal(originalHash, Hash(path));
        AssertHealthy(path, "original", 0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AbruptRestoreProcessExitLeavesRecoverableDatabase(bool afterSwap)
    {
        var childDirectory = Environment.GetEnvironmentVariable(ChildDirectoryVariable);
        if (childDirectory is not null)
        {
            await RunCrashChildAsync(childDirectory,
                Enum.Parse<RecoveryCheckpoint>(Environment.GetEnvironmentVariable(ChildPhaseVariable)!));
            throw new InvalidOperationException("The restore child returned without reaching its crash point.");
        }

        await using var source = await CreateWorkspaceAsync("source.db", "replacement");
        await using var original = await CreateWorkspaceAsync("current.db", "original");
        var backup = Path.Combine(directory, "snapshot");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspaceId);
        var phase = afterSwap ? RecoveryCheckpoint.AfterRestoreSwap : RecoveryCheckpoint.BeforeRestoreSwap;
        var bin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Microsoft", "dotnet", "dotnet.exe");
        var info = new ProcessStartInfo(File.Exists(bin) ? bin :
            Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            WorkingDirectory = directory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        info.ArgumentList.Add("vstest");
        info.ArgumentList.Add(typeof(WorkspaceRecoveryTests).Assembly.Location);
        info.ArgumentList.Add("/TestCaseFilter:FullyQualifiedName~AbruptRestoreProcessExitLeavesRecoverableDatabase");
        info.Environment.Add(ChildDirectoryVariable, directory);
        info.Environment.Add(ChildPhaseVariable, phase.ToString());
        using var child = Process.Start(info)!;
        var stdout = child.StandardOutput.ReadToEndAsync();
        var stderr = child.StandardError.ReadToEndAsync();
        try
        {
            await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(60));
        }
        finally
        {
            if (!child.HasExited)
            {
                child.Kill(entireProcessTree: true);
            }
        }

        var logs = await stdout + await stderr;
        Assert.True(child.ExitCode != 0 && File.Exists(Path.Combine(directory, "crash-point")), logs);
        Assert.Equal(phase.ToString(), await File.ReadAllTextAsync(Path.Combine(directory, "crash-point")));
        var path = Path.Combine(directory, "current.db");
        await using var restarted = Provider(path);
        await restarted.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        AssertHealthy(path, afterSwap ? "replacement" : "original", 0);
        var rollback = Assert.Single(Directory.GetDirectories(path + ".backups"));
        AssertHealthy(Path.Combine(rollback, "workspace.db"), "original", 0);
    }

    [Fact]
    public async Task RestoreDrainsWriterAndRetainsItsCommittedRevisionInRollbackBackup()
    {
        await using var source = await CreateWorkspaceAsync("source.db", "replacement");
        var backup = Path.Combine(directory, "snapshot");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspaceId);

        var path = Path.Combine(directory, "current.db");
        await using (var original = await CreateWorkspaceAsync("current.db", "original"))
        {
        }

        var services = new ServiceCollection().AddWorkspacePersistence(path);
        services.AddScoped<IWorkspaceWriteHandler<UpdateRevision>, RevisionHandler>();
        await using var provider = services.BuildServiceProvider();
        var recovery = provider.GetRequiredService<IWorkspaceRecovery>();
        await recovery.InitializeAsync();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var proceed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var writer = provider.GetRequiredService<IWorkspaceWriter>();
        var update = new UpdateRevision(started, proceed, 17);
        var write = writer.ExecuteAsync(new WorkspaceWrite<UpdateRevision>(Guid.NewGuid(), workspaceId,
            "drain-fixture", update));

        Task restore;
        try
        {
            await started.Task.WaitAsync(TimeSpan.FromSeconds(10));
            restore = recovery.RestoreAsync(backup, workspaceId);
            Assert.False(restore.IsCompleted);
        }
        finally
        {
            proceed.TrySetResult();
        }

        await write;
        await restore;
        AssertHealthy(path, "replacement", 0);
        var rollback = Assert.Single(Directory.GetDirectories(path + ".backups"));
        AssertHealthy(Path.Combine(rollback, "workspace.db"), "original", 17);
    }

    private sealed record UpdateRevision(TaskCompletionSource Started, TaskCompletionSource Proceed, long Revision);

    private sealed class RevisionHandler(WorkspaceDbContext db) : IWorkspaceWriteHandler<UpdateRevision>
    {
        public async Task<JsonElement> HandleAsync(UpdateRevision command, CancellationToken cancellationToken)
        {
            command.Started.SetResult();
            await command.Proceed.Task.WaitAsync(cancellationToken);
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE workspace SET revision = {command.Revision};", cancellationToken);
            return JsonSerializer.SerializeToElement(command.Revision);
        }
    }

    private async Task RunCrashChildAsync(string fixtureDirectory, RecoveryCheckpoint phase)
    {
        await using var provider = Provider(Path.Combine(fixtureDirectory, "current.db"));
        var recovery = provider.GetRequiredService<IWorkspaceRecovery>();
        await recovery.InitializeAsync();
        provider.GetRequiredService<WorkspaceDatabase>().OnRecoveryCheckpoint = (point, _) =>
        {
            if (point == phase)
            {
                File.WriteAllText(Path.Combine(fixtureDirectory, "crash-point"), phase.ToString());
                Environment.Exit(73);
            }
        };
        await recovery.RestoreAsync(Path.Combine(fixtureDirectory, "snapshot"), workspaceId);
    }

    private async Task<ServiceProvider> CreateWorkspaceAsync(string file, string name)
    {
        var path = Path.Combine(directory, file);
        var provider = Provider(path);
        await provider.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        using var connection = Open(path);
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO workspace(id, name, created_at) VALUES ($id, $name, 123);";
        command.Parameters.AddWithValue("$id", workspaceId.ToString("D"));
        command.Parameters.AddWithValue("$name", name);
        command.ExecuteNonQuery();
        return provider;
    }

    private async Task<string> CreateLegacyAsync()
    {
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "legacy.db");
        var options = new DbContextOptionsBuilder<WorkspaceDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString()).Options;
        await using (var db = new WorkspaceDbContext(options))
        {
            await db.Database.MigrateAsync(LegacyMigration);
        }

        using var connection = Open(path);
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO workspace(id, name, created_at, revision) VALUES ($id, 'legacy', 123, 12);";
        command.Parameters.AddWithValue("$id", workspaceId.ToString("D"));
        command.ExecuteNonQuery();
        return path;
    }

    private static ServiceProvider Provider(string path) =>
        new ServiceCollection().AddWorkspacePersistence(path).BuildServiceProvider();

    private static SqliteConnection Open(string path)
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWrite,
            Pooling = false
        }.ToString());
        connection.Open();
        return connection;
    }

    private static object? Sql(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private static void AssertHealthy(string path, string name, long revision, long schema = 8)
    {
        using var connection = Open(path);
        Assert.Equal(name, Sql(connection, "SELECT name FROM workspace;"));
        Assert.Equal(revision, Sql(connection, "SELECT revision FROM workspace;"));
        Assert.Equal(schema, Sql(connection, "PRAGMA user_version;"));
        Assert.Equal("ok", Sql(connection, "PRAGMA integrity_check;"));
        Assert.Null(Sql(connection, "PRAGMA foreign_key_check;"));
    }

    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));

    public void Dispose()
    {
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
