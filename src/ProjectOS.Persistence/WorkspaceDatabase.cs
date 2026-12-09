using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Persistence.Migrations;

namespace ProjectOS.Persistence;

public sealed class UnsupportedWorkspaceSchemaException()
    : InvalidOperationException("This workspace schema is unsupported. Use a compatible version of ProjectOS.");

public sealed class WorkspaceDatabase
{
    private readonly string path;
    private const int SchemaVersion = 2;
    private const int BusyTimeoutSeconds = 2;

    public WorkspaceDatabase(string path) => this.path = Path.GetFullPath(path);

    internal string ConnectionString(SqliteOpenMode mode) => new SqliteConnectionStringBuilder
    {
        DataSource = path,
        Mode = mode,
        ForeignKeys = true,
        DefaultTimeout = BusyTimeoutSeconds,
        Pooling = false
    }.ToString();

    // Run before the workspace is opened to callers. M0 only supports creation and reopening.
    public Task InitializeAsync(CancellationToken cancellationToken = default) =>
        Task.Run(() => InitializeCoreAsync(cancellationToken), cancellationToken);

    private async Task InitializeCoreAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var maintenanceLock = new FileStream(path + ".maintenance", FileMode.OpenOrCreate,
            FileAccess.ReadWrite, FileShare.None);

        if (File.Exists(path))
        {
            await using var probe = new SqliteConnection(ConnectionString(SqliteOpenMode.ReadOnly));
            await probe.OpenAsync(cancellationToken).ConfigureAwait(false);
            await CheckSchemaAsync(probe, null, allowEmpty: true, cancellationToken).ConfigureAwait(false);
        }

        await using var connection = new SqliteConnection(ConnectionString(SqliteOpenMode.ReadWriteCreate));
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        var hasSchema = await CheckSchemaAsync(connection, null, allowEmpty: true, cancellationToken)
            .ConfigureAwait(false);
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA journal_mode = WAL;";
        if (!string.Equals((string?)await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false),
                "wal", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("SQLite WAL mode is unavailable.");
        }

        await SetFullSynchronousAsync(connection, cancellationToken).ConfigureAwait(false);
        if (!hasSchema)
        {
            var options = new DbContextOptionsBuilder<WorkspaceDbContext>().UseSqlite(connection).Options;
            await using var context = new WorkspaceDbContext(options);
            await context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }

        await CheckSchemaAsync(connection, null, allowEmpty: false, cancellationToken).ConfigureAwait(false);
        command.CommandText = "PRAGMA integrity_check;";
        if ((string?)await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) != "ok")
        {
            throw new InvalidOperationException("SQLite integrity check failed.");
        }

        command.CommandText = "PRAGMA foreign_key_check;";
        await using var violations = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (await violations.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new InvalidOperationException("SQLite foreign key check failed.");
        }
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
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "PRAGMA user_version;";
        var version = (long)(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))!;
        if (version == 0 && allowEmpty)
        {
            command.CommandText = "SELECT count(*) FROM sqlite_schema WHERE name NOT GLOB 'sqlite_*';";
            if ((long)(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false))! == 0)
            {
                return false;
            }
        }

        if (version != SchemaVersion)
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
            || !await history.ReadAsync(cancellationToken).ConfigureAwait(false)
            || history.GetString(0) != WorkspaceSettingsSchema.Id
            || await history.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new UnsupportedWorkspaceSchemaException();
        }

        return true;
    }
}
