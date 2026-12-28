using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Persistence.Migrations;

namespace ProjectOS.Persistence;

public sealed class UnsupportedWorkspaceSchemaException()
    : InvalidOperationException("This workspace schema is unsupported. Use a compatible version of ProjectOS.");

public sealed class WorkspaceSafeModeException()
    : InvalidOperationException("Workspace writes are disabled. Recovery is required.");

public sealed partial class WorkspaceDatabase
{
    private readonly string path;
    private readonly SemaphoreSlim access = new(1);
    private volatile WorkspaceDatabaseState state;
    private bool unsupportedSchema;
    private const int SchemaVersion = 8;
    private const int BusyTimeoutSeconds = 2;

    public WorkspaceDatabase(string path) => this.path = Path.GetFullPath(path);

    public WorkspaceDatabaseState State => state;
    internal bool WebProjects { get; init; }

    internal string ConnectionString(SqliteOpenMode mode) => ConnectionString(path, mode);

    private static string ConnectionString(string file, SqliteOpenMode mode) => new SqliteConnectionStringBuilder
    {
        DataSource = file,
        Mode = mode,
        ForeignKeys = true,
        DefaultTimeout = BusyTimeoutSeconds,
        Pooling = false
    }.ToString();

    internal async Task<T> WithAccessAsync<T>(Func<Task<T>> operation, bool blockInSafeMode,
        CancellationToken cancellationToken)
    {
        await access.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // A host may attach to an initialized file. Its read/write adapters still verify the schema.
            if (blockInSafeMode && state == WorkspaceDatabaseState.SafeMode)
            {
                if (unsupportedSchema)
                {
                    throw new UnsupportedWorkspaceSchemaException();
                }

                throw new WorkspaceSafeModeException();
            }

            return await operation().ConfigureAwait(false);
        }
        finally
        {
            access.Release();
        }
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default) =>
        Task.Run(() => WithAccessAsync(() => InitializeCoreAsync(cancellationToken), false, cancellationToken),
            cancellationToken);

    private async Task<bool> InitializeCoreAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var maintenanceLock = AcquireMaintenanceLock();
            if (WebProjects)
            {
                using var web = Open(path, SqliteOpenMode.ReadWrite);
                await CheckProjectSchemaAsync(web, null, cancellationToken).ConfigureAwait(false);
                UpgradeWebTasks(web);
                using var collector = web.CreateCommand();
                collector.CommandText = CollectorSchema + ReminderSchema;
                collector.ExecuteNonQuery();
                SetJournalMode(web, "wal");
                state = WorkspaceDatabaseState.Ready;
                return true;
            }
            var current = File.Exists(path) ? Inspect(path, allowEmpty: true) : default;
            if (current.Schema != SchemaVersion)
            {
                Upgrade(current, cancellationToken);
            }
            else
            {
                using var connection = Open(path, SqliteOpenMode.ReadWrite);
                SetJournalMode(connection, "wal");
            }

            unsupportedSchema = false;
            state = WorkspaceDatabaseState.Ready;
            return true;
        }
        catch (Exception exception)
        {
            unsupportedSchema = exception is UnsupportedWorkspaceSchemaException;
            state = WorkspaceDatabaseState.SafeMode;
            throw;
        }
    }

    private FileStream AcquireMaintenanceLock()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        return new FileStream(path + ".maintenance", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    internal static async Task SetFullSynchronousAsync(DbConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA synchronous = FULL;";
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    internal static async Task<bool> CheckSchemaAsync(DbConnection connection, DbTransaction? transaction,
        bool allowEmpty, CancellationToken cancellationToken)
    {
        return await ReadSchemaAsync(connection, transaction, allowEmpty, allowLegacy: false, cancellationToken)
            .ConfigureAwait(false) != 0;
    }

    internal async Task CheckProjectSchemaAsync(DbConnection connection, DbTransaction? transaction,
        CancellationToken token)
    {
        if (!WebProjects)
        {
            await CheckSchemaAsync(connection, transaction, false, token).ConfigureAwait(false);
            return;
        }
        await ReadSchemaAsync(connection, transaction, false, false, token, web: true).ConfigureAwait(false);
    }

    private static async Task<int> ReadSchemaAsync(DbConnection connection, DbTransaction? transaction,
        bool allowEmpty, bool allowLegacy, CancellationToken cancellationToken, bool web = false)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "PRAGMA user_version;";
        var version = (long)(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))!;
        if (version == 0 && allowEmpty)
        {
            command.CommandText = "SELECT count(*) FROM sqlite_schema WHERE name NOT GLOB 'sqlite_*';";
            if ((long)(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))! == 0)
            {
                return 0;
            }
        }

        if (web)
        {
            if (version != 9) throw new UnsupportedWorkspaceSchemaException();
            command.CommandText = """
                SELECT count(*) FROM sqlite_schema WHERE type='table'
                AND name IN ('dp03_source','dp03_phase','dp03_milestone','dp03_task','dp04_project',
                    'dp05_node','dp05_dependency','dp07_task','dp07_acceptance','dp07_scope')
                """;
            if (!Equals(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false), 10L))
                throw new UnsupportedWorkspaceSchemaException();
        }
        else if (version != SchemaVersion && !(allowLegacy && version is >= 1 and < SchemaVersion))
        {
            throw new UnsupportedWorkspaceSchemaException();
        }

        command.CommandText = "SELECT count(*) FROM sqlite_schema WHERE type = 'table' AND name = '__EFMigrationsHistory';";
        if ((long)(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))! != 1)
        {
            throw new UnsupportedWorkspaceSchemaException();
        }

        command.CommandText = "SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId;";
        await using var history = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (!await history.ReadAsync(cancellationToken).ConfigureAwait(false)
            || history.GetString(0) != InitialWorkspace.Id
            || (version >= 2 && (!await history.ReadAsync(cancellationToken).ConfigureAwait(false)
                || history.GetString(0) != WorkspaceSettingsSchema.Id))
            || (version >= 3 && (!await history.ReadAsync(cancellationToken).ConfigureAwait(false)
                || history.GetString(0) != ProjectSchema.Id))
            || (version >= 4 && (!await history.ReadAsync(cancellationToken).ConfigureAwait(false)
                || history.GetString(0) != ProjectAllocationMetadata.Id))
            || (version >= 5 && (!await history.ReadAsync(cancellationToken).ConfigureAwait(false)
                || history.GetString(0) != WorkItemSchema.Id))
            || (version >= 6 && (!await history.ReadAsync(cancellationToken).ConfigureAwait(false)
                || history.GetString(0) != DependencyReadinessSchema.Id))
            || (version >= 7 && (!await history.ReadAsync(cancellationToken).ConfigureAwait(false)
                || history.GetString(0) != AcceptanceSchema.Id))
            || (version >= 8 && (!await history.ReadAsync(cancellationToken).ConfigureAwait(false)
                || history.GetString(0) != ScopePlanSchema.Id))
            || await history.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new UnsupportedWorkspaceSchemaException();
        }

        return (int)version;
    }
}
