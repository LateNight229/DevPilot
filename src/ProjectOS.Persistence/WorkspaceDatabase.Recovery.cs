using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;

namespace ProjectOS.Persistence;

internal enum RecoveryCheckpoint
{
    BeforeBackupPublish,
    BeforeRestoreSwap,
    AfterRestoreSwap
}

public sealed partial class WorkspaceDatabase
{
    private const string DatabaseFile = "workspace.db";
    private const string ManifestFile = "manifest.json";
    private const int BackupFormat = 1;
    private static readonly string AppVersion = typeof(WorkspaceDatabase).Assembly.GetName().Version!.ToString();

    internal Action<RecoveryCheckpoint, string>? OnRecoveryCheckpoint { get; set; }
    internal Action<SqliteConnection>? BeforeMigration { get; set; }

    internal Task<WorkspaceBackupManifest> BackupAsync(string backupDirectory, Guid workspaceId,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => WithAccessAsync(() =>
        {
            using var maintenanceLock = AcquireMaintenanceLock();
            var manifest = CreateBackup(BackupPath(backupDirectory), WorkspaceBackupKind.Snapshot,
                workspaceId, cancellationToken);
            return Task.FromResult(manifest);
        }, true, cancellationToken), cancellationToken);

    internal Task RestoreAsync(string backupDirectory, Guid workspaceId,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => WithAccessAsync(() =>
        {
            Restore(BackupPath(backupDirectory), workspaceId, cancellationToken);
            return Task.FromResult(true);
        }, false, cancellationToken), cancellationToken);

    private void Restore(string backupDirectory, Guid workspaceId, CancellationToken cancellationToken)
    {
        using var maintenanceLock = AcquireMaintenanceLock();
        var staged = NewStagePath(path);
        try
        {
            var manifest = ReadManifest(backupDirectory);
            if (manifest.WorkspaceId != workspaceId)
            {
                throw new InvalidDataException("Backup belongs to a different workspace.");
            }

            CopyVerified(backupDirectory, manifest, staged);
            if (manifest.SchemaVersion != SchemaVersion)
            {
                Migrate(staged, workspaceId, cancellationToken);
            }

            var current = File.Exists(path) ? Inspect(path, allowEmpty: true) : default;
            if (current.Id is not null && current.Id != workspaceId)
            {
                throw new InvalidDataException("The current database belongs to a different workspace.");
            }

            if (current.Schema != 0)
            {
                CreateBackup(NewRecoveryBackupPath(), WorkspaceBackupKind.BeforeRestore, current.Id,
                    cancellationToken);
            }

            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                Install(staged, restoring: true);
                unsupportedSchema = false;
                state = WorkspaceDatabaseState.Ready;
            }
            catch
            {
                // A replacement error may occur after the filesystem switched the active name.
                state = WorkspaceDatabaseState.SafeMode;
                throw;
            }
        }
        finally
        {
            DeleteStage(staged);
        }
    }

    private void Upgrade((int Schema, Guid? Id) current, CancellationToken cancellationToken)
    {
        var staged = NewStagePath(path);
        try
        {
            if (current.Schema != 0)
            {
                var backup = NewRecoveryBackupPath();
                var manifest = CreateBackup(backup, WorkspaceBackupKind.BeforeMigration, current.Id,
                    cancellationToken);
                CopyVerified(backup, manifest, staged);
            }

            Migrate(staged, current.Id, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            Install(staged, restoring: false);
        }
        finally
        {
            DeleteStage(staged);
        }
    }

    private string NewRecoveryBackupPath() => Path.Combine(path + ".backups", Guid.NewGuid().ToString("N"));

    private WorkspaceBackupManifest CreateBackup(string destination, WorkspaceBackupKind kind, Guid? expectedId,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        var temporary = NewStagePath(destination);
        Directory.CreateDirectory(temporary);
        try
        {
            var snapshot = Path.Combine(temporary, DatabaseFile);
            using (var source = Open(path, SqliteOpenMode.ReadOnly))
            using (var target = Open(snapshot, SqliteOpenMode.ReadWriteCreate))
            {
                source.BackupDatabase(target);
                SetJournalMode(target, "delete");
            }

            var (schema, id) = Inspect(snapshot);
            if (id != expectedId)
            {
                throw new InvalidDataException("Workspace identity does not match the snapshot.");
            }

            Flush(snapshot);
            var manifest = new WorkspaceBackupManifest(BackupFormat, AppVersion, schema, DateTimeOffset.UtcNow,
                id, kind, Hash(snapshot));
            var manifestPath = Path.Combine(temporary, ManifestFile);
            File.WriteAllText(manifestPath, JsonSerializer.Serialize(manifest));
            Flush(manifestPath);

            // Verify from the on-disk manifest through the same independent copy used during restore.
            var verification = NewStagePath(snapshot);
            try
            {
                CopyVerified(temporary, ReadManifest(temporary), verification);
            }
            finally
            {
                DeleteStage(verification);
            }

            OnRecoveryCheckpoint?.Invoke(RecoveryCheckpoint.BeforeBackupPublish, temporary);
            cancellationToken.ThrowIfCancellationRequested();
            Directory.Move(temporary, destination);
            return manifest;
        }
        finally
        {
            if (Directory.Exists(temporary))
            {
                Directory.Delete(temporary, recursive: true);
            }
        }
    }

    private static WorkspaceBackupManifest ReadManifest(string directory)
    {
        using var stream = File.OpenRead(Path.Combine(directory, ManifestFile));
        if (stream.Length > 4096)
        {
            throw new InvalidDataException("Backup manifest exceeds its size limit.");
        }

        WorkspaceBackupManifest? manifest;
        try
        {
            manifest = JsonSerializer.Deserialize<WorkspaceBackupManifest>(stream);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("Backup manifest is malformed.", exception);
        }

        if (manifest is null || manifest.FormatVersion != BackupFormat
            || manifest.SchemaVersion is < 1 or > SchemaVersion || !Version.TryParse(manifest.AppVersion, out _)
            || manifest.CreatedAt == default || manifest.CreatedAt.Offset != TimeSpan.Zero
            || !Enum.IsDefined(manifest.Kind) || manifest.Sha256 is not { Length: 64 }
            || !manifest.Sha256.All(Uri.IsHexDigit))
        {
            throw new InvalidDataException("Backup manifest is unsupported or incomplete.");
        }

        return manifest;
    }

    private static void CopyVerified(string directory, WorkspaceBackupManifest manifest, string staged)
    {
        File.Copy(Path.Combine(directory, DatabaseFile), staged);
        if (!StringComparer.OrdinalIgnoreCase.Equals(Hash(staged), manifest.Sha256))
        {
            throw new InvalidDataException("Backup checksum does not match.");
        }

        if (Inspect(staged) != (manifest.SchemaVersion, manifest.WorkspaceId))
        {
            throw new InvalidDataException("Backup database does not match its manifest.");
        }
    }

    private void Migrate(string staged, Guid? expectedId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var drive = new DriveInfo(Path.GetPathRoot(staged)!);
        if (File.Exists(staged) && drive.AvailableFreeSpace < new FileInfo(staged).Length)
        {
            throw new IOException("Insufficient disk space for the staged workspace migration.");
        }

        using (var connection = Open(staged, SqliteOpenMode.ReadWriteCreate))
        {
            if ((long)Scalar(connection, "SELECT count(*) FROM sqlite_schema WHERE name = '__EFMigrationsLock';")! != 0
                && (long)Scalar(connection, "SELECT count(*) FROM __EFMigrationsLock;")! != 0)
            {
                throw new InvalidDataException("A previous migration lock requires recovery.");
            }

            SetFullSynchronousAsync(connection, cancellationToken).GetAwaiter().GetResult();
            BeforeMigration?.Invoke(connection);
            var options = new DbContextOptionsBuilder<WorkspaceDbContext>().UseSqlite(connection).Options;
            using var context = new WorkspaceDbContext(options);
            context.Database.MigrateAsync(cancellationToken).GetAwaiter().GetResult();
            SetJournalMode(connection, "delete");
        }

        if (Inspect(staged) != (SchemaVersion, expectedId))
        {
            throw new InvalidDataException("Migration changed the workspace identity or produced an unsupported schema.");
        }
    }

    private void Install(string staged, bool restoring)
    {
        using (var candidate = Open(staged, SqliteOpenMode.ReadWrite))
        {
            SetJournalMode(candidate, "wal");
        }

        EnsureNoSidecars(staged);
        Flush(staged);
        var exists = File.Exists(path);
        if (exists && (File.Exists(path + "-wal") || File.Exists(path + "-shm")))
        {
            // Closing the final writable connection lets SQLite checkpoint and remove its sidecars.
            using var current = Open(path, SqliteOpenMode.ReadWrite);
            using var checkpoint = current.CreateCommand();
            checkpoint.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
            using var result = checkpoint.ExecuteReader();
            if (!result.Read() || result.GetInt64(0) != 0)
            {
                throw new IOException("SQLite WAL checkpoint could not obtain exclusive access.");
            }
        }

        EnsureNoSidecars(path);
        if (restoring)
        {
            OnRecoveryCheckpoint?.Invoke(RecoveryCheckpoint.BeforeRestoreSwap, staged);
        }

        // One same-directory rename is the commit point. The verified pre-operation backup is independent.
        File.Move(staged, path, overwrite: exists);
        if (restoring)
        {
            OnRecoveryCheckpoint?.Invoke(RecoveryCheckpoint.AfterRestoreSwap, path);
        }

    }

    private static (int Schema, Guid? Id) Inspect(string file, bool allowEmpty = false)
    {
        using var connection = Open(file, SqliteOpenMode.ReadOnly);
        var schema = ReadSchemaAsync(connection, null, allowEmpty, allowLegacy: true, CancellationToken.None)
            .GetAwaiter().GetResult();
        if (!Equals(Scalar(connection, "PRAGMA integrity_check;"), "ok")
            || Scalar(connection, "PRAGMA foreign_key_check;") is not null)
        {
            throw new InvalidDataException("Workspace integrity or foreign key verification failed.");
        }

        if (schema == 0)
        {
            return default;
        }

        var requiredTables = schema == 1 ? 2L : 7L;
        if (!Equals(Scalar(connection, """
            SELECT count(*) FROM sqlite_schema
            WHERE type = 'table' AND name IN
                ('workspace', 'command_receipt', 'device', 'rule_set', 'workspace_settings', 'device_settings', 'audit_event');
            """), requiredTables))
        {
            throw new InvalidDataException("The workspace database does not contain the expected schema tables.");
        }

        using var identity = connection.CreateCommand();
        identity.CommandText = "SELECT id FROM workspace;";
        using var rows = identity.ExecuteReader();
        if (!rows.Read())
        {
            return (schema, null);
        }

        if (!Guid.TryParseExact(rows.GetString(0), "D", out var id) || id == Guid.Empty || rows.Read())
        {
            throw new InvalidDataException("The database must contain at most one workspace with a valid identity.");
        }

        return (schema, id);
    }

    private static SqliteConnection Open(string file, SqliteOpenMode mode)
    {
        var connection = new SqliteConnection(ConnectionString(file, mode));
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    private static object? Scalar(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private static void SetJournalMode(SqliteConnection connection, string mode)
    {
        if (!string.Equals(Scalar(connection, "PRAGMA journal_mode = " + mode + ";") as string,
            mode, StringComparison.OrdinalIgnoreCase))
        {
            throw new IOException("SQLite journal mode could not be changed.");
        }
    }

    private static string BackupPath(string directory)
    {
        var fullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
        if (fullPath.EndsWith(".pending", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("An unpublished backup cannot be used.");
        }

        return fullPath;
    }

    private static string NewStagePath(string file) => file + "." + Guid.NewGuid().ToString("N") + ".pending";

    private static string Hash(string file)
    {
        using var stream = File.OpenRead(file);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    private static void Flush(string file)
    {
        using var stream = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        stream.Flush(flushToDisk: true);
    }

    private static void EnsureNoSidecars(string file)
    {
        if (File.Exists(file + "-wal") || File.Exists(file + "-shm") || File.Exists(file + "-journal"))
        {
            throw new IOException("SQLite journal files prevent a safe database replacement.");
        }
    }

    private static void DeleteStage(string file)
    {
        File.Delete(file);
        File.Delete(file + "-wal");
        File.Delete(file + "-shm");
        File.Delete(file + "-journal");
    }
}
