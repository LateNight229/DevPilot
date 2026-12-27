using System.Text.Json;
using Microsoft.Data.Sqlite;
using ProjectOS.Application;

namespace ProjectOS.Persistence;

public sealed partial class WorkspaceDatabase
{
    public static async Task<string> VerifySnapshotAsync(string source, Guid workspaceId)
    {
        var output = Directory.CreateTempSubdirectory("DevPilot-DP02-").FullName;
        var backup = Path.Combine(output, "backup");
        var target = Path.Combine(output, "restore", DatabaseFile);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        using var reader = Open(source, SqliteOpenMode.ReadOnly);
        using var transaction = reader.BeginTransaction(deferred: true);
        var inventory = Inventory(reader, source, workspaceId);
        var bytes = (long)Scalar(reader, "PRAGMA page_count;")! * (long)Scalar(reader, "PRAGMA page_size;")!;
        var free = new DriveInfo(output).AvailableFreeSpace;
        if (free < bytes * 2)
            throw new IOException("Insufficient space for backup and restore.");

        var manifest = new WorkspaceDatabase(source).CreateBackup(
            backup, WorkspaceBackupKind.Snapshot, workspaceId, CancellationToken.None);
        transaction.Commit();
        await new WorkspaceDatabase(target).RestoreAsync(backup, workspaceId);
        using var restored = Open(target, SqliteOpenMode.ReadOnly);
        if (Inventory(restored, target, workspaceId) != inventory)
            throw new InvalidDataException("Restored inventory differs.");
        var report = JsonSerializer.Serialize(new { output, bytes, free, manifest, inventory = JsonDocument.Parse(inventory).RootElement });
        File.WriteAllText(Path.Combine(output, "inventory.json"), report);
        return report;
    }

    private static string Inventory(SqliteConnection db, string file, Guid id)
    {
        if (Inspect(file) != (SchemaVersion, id) || Scalar(db, "PRAGMA journal_mode;") as string != "wal")
            throw new InvalidDataException("Expected matching v8 WAL workspace.");
        var tables = new SortedDictionary<string, object>(StringComparer.Ordinal);
        using var command = db.CreateCommand();
        command.CommandText = "SELECT name, sql FROM sqlite_schema WHERE type='table' ORDER BY name";
        using var rows = command.ExecuteReader();
        while (rows.Read())
        {
            var name = rows.GetString(0);
            var quoted = "\"" + name.Replace("\"", "\"\"") + "\"";
            using var data = db.CreateCommand();
            data.CommandText = "SELECT * FROM " + quoted;
            using var records = data.ExecuteReader();
            var ids = new List<string>();
            var count = 0;
            while (records.Read())
            {
                count++;
                for (var column = 0; column < records.FieldCount; column++)
                    if (records.GetValue(column) is string value && Guid.TryParse(value, out var uuid))
                        ids.Add(records.GetName(column) + ":" + uuid);
            }
            ids.Sort(StringComparer.Ordinal);
            tables.Add(name, new { schema = rows.GetString(1), count, ids });
        }
        return JsonSerializer.Serialize(tables);
    }
}
