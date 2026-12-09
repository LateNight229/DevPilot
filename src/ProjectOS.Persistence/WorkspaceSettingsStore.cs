using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed class WorkspaceSettingsReader(IServiceScopeFactory scopes, WorkspaceDatabase database) : IWorkspaceSettingsReader
{
    public Task<SettingsSnapshot?> ReadAsync(Guid workspaceId, Guid deviceId, CancellationToken cancellationToken) =>
        Task.Run(() => database.WithAccessAsync(async () =>
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
            await db.Database.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
            await WorkspaceDatabase.CheckSchemaAsync(db.Database.GetDbConnection(), null, false, cancellationToken)
                .ConfigureAwait(false);
            return await WorkspaceSettingsStore.ReadAsync(db, workspaceId, deviceId, cancellationToken)
                .ConfigureAwait(false);
        }, true, cancellationToken), cancellationToken);
}

internal sealed class WorkspaceSettingsStore(WorkspaceDbContext db, TimeProvider clock)
    : IWorkspaceWriteHandler<CommitWorkspaceSettings>
{
    public async Task<JsonElement> HandleAsync(CommitWorkspaceSettings command, CancellationToken cancellationToken)
    {
        var settings = command.Settings;
        var (workspaceId, deviceId) = (settings.WorkspaceId, settings.DeviceId);
        var timezone = Validate(command);
        var previous = await ReadAsync(db, workspaceId, deviceId, cancellationToken).ConfigureAwait(false);
        var initializes = settings.Change == WorkspaceChange.InitializeSettings;
        if ((initializes && (previous is not null || settings.ExpectedWorkspaceRevision != 0)) ||
            (!initializes && previous?.WorkspaceRevision != settings.ExpectedWorkspaceRevision))
        {
            throw new WorkspaceSettingsConflictException();
        }

        var timestamp = clock.GetUtcNow().ToUnixTimeMilliseconds();
        var revision = initializes ? 0 : checked(previous!.WorkspaceRevision + 1);
        var settingsRevision = initializes ? 0 : checked(previous!.SettingsRevision + 1);
        var addsRule = settings.Change != WorkspaceChange.SaveSettings;
        if (!addsRule && previous!.Rules != settings.Rules)
        {
            throw new InvalidWorkspaceSettingsException();
        }

        var ruleId = addsRule ? Guid.NewGuid() : previous!.RuleId;
        var ruleVersion = addsRule ? checked((previous?.RuleVersion ?? 0) + 1) : previous!.RuleVersion;
        var preferences = JsonSerializer.Serialize(settings.Preferences);
        var operation = settings.Change.ToString();
        var auditId = Guid.NewGuid();
        if (initializes)
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO workspace(id, name, created_at, revision) VALUES ({workspaceId.ToString("D")}, 'Workspace', {timestamp}, 0);
                INSERT INTO device(id, workspace_id, label, registered_at) VALUES ({deviceId.ToString("D")}, {workspaceId.ToString("D")}, 'Local device', {timestamp});
                """, cancellationToken).ConfigureAwait(false);
        }

        if (addsRule)
        {
            var rules = JsonSerializer.Serialize(settings.Rules);
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO rule_set(id, workspace_id, version, config, schema_version, approved_at, reason)
                VALUES ({ruleId.ToString("D")}, {workspaceId.ToString("D")}, {ruleVersion}, {rules}, {RuleConfiguration.SchemaVersion}, {timestamp}, {operation});
                """, cancellationToken).ConfigureAwait(false);
        }

        if (initializes)
        {
            const string workspacePreferences = """{"schemaVersion":1}""";
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO workspace_settings(workspace_id, active_rule_id, timezone, settings, revision, updated_at)
                VALUES ({workspaceId.ToString("D")}, {ruleId.ToString("D")}, {timezone}, {workspacePreferences}, 0, {timestamp});
                """, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE workspace SET revision = {revision} WHERE id = {workspaceId.ToString("D")};
                UPDATE workspace_settings SET active_rule_id = {ruleId.ToString("D")}, timezone = {timezone},
                    revision = {settingsRevision}, updated_at = {timestamp} WHERE workspace_id = {workspaceId.ToString("D")};
                """, cancellationToken).ConfigureAwait(false);
        }

        // Audit snapshots use an explicit field list. No raw request or exception is serialized.
        var before = previous is null ? null : JsonSerializer.Serialize(new
        {
            previous.RuleId, previous.RuleVersion, previous.TimeZone, previous.Preferences
        });
        var after = JsonSerializer.Serialize(new { RuleId = ruleId, RuleVersion = ruleVersion, TimeZone = timezone,
            settings.Preferences });
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO device_settings(device_id, settings, updated_at) VALUES ({deviceId.ToString("D")}, {preferences}, {timestamp})
            ON CONFLICT(device_id) DO UPDATE SET settings = excluded.settings, updated_at = excluded.updated_at;
            INSERT INTO audit_event(id, workspace_id, device_id, command_id, correlation_id, actor, source, entity_kind,
                entity_id, operation, occurred_at, recorded_at, before_json, after_json)
            VALUES ({auditId.ToString("D")}, {workspaceId.ToString("D")}, {deviceId.ToString("D")}, {command.CommandId.ToString("D")}, {settings.CorrelationId.ToString("D")},
                'Owner', 'Local', 'WorkspaceSettings', {workspaceId.ToString("D")}, {operation}, {timestamp}, {timestamp}, {before}, {after});
            """, cancellationToken).ConfigureAwait(false);

        return JsonSerializer.SerializeToElement(new { revision, settingsRevision, ruleId, ruleVersion, auditId });
    }

    private static string Validate(CommitWorkspaceSettings command)
    {
        var settings = command.Settings;
        if (command.CommandId == Guid.Empty || settings.WorkspaceId == Guid.Empty || settings.DeviceId == Guid.Empty ||
            settings.CorrelationId == Guid.Empty || !Enum.IsDefined(settings.Change) ||
            settings.ExpectedWorkspaceRevision < 0 || !settings.Rules.IsValid() ||
            settings.Preferences.HotkeyModifiers is 0 or > 15 ||
            settings.Preferences.HotkeyKey is not (>= 0x30 and <= 0x39 or >= 0x41 and <= 0x5A or >= 0x70 and <= 0x87) ||
            string.IsNullOrWhiteSpace(settings.TimeZone) || settings.TimeZone.Length > 128)
        {
            throw new InvalidWorkspaceSettingsException();
        }

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(settings.TimeZone).Id;
        }
        catch (Exception exception) when (exception is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            throw new InvalidWorkspaceSettingsException();
        }
    }

    internal static async Task<SettingsSnapshot?> ReadAsync(WorkspaceDbContext db, Guid workspaceId, Guid deviceId,
        CancellationToken cancellationToken)
    {
        var row = await db.Database.SqlQuery<SettingsReadRow>($"""
            SELECT w.revision AS WorkspaceRevision, ws.revision AS SettingsRevision, ws.timezone AS TimeZone,
                ws.updated_at AS UpdatedAt, r.id AS RuleId, r.version AS RuleVersion, r.config AS Rules,
                r.schema_version AS RuleSchemaVersion, ds.settings AS Preferences
            FROM workspace w
            JOIN workspace_settings ws ON ws.workspace_id = w.id
            JOIN rule_set r ON r.id = ws.active_rule_id AND r.workspace_id = w.id
            JOIN device d ON d.workspace_id = w.id AND d.id = {deviceId.ToString("D")} AND d.revoked_at IS NULL
            JOIN device_settings ds ON ds.device_id = d.id
            WHERE w.id = {workspaceId.ToString("D")}
            """).SingleOrDefaultAsync(cancellationToken).ConfigureAwait(false);

        if (row is null)
        {
            return null;
        }

        if (row.RuleSchemaVersion != RuleConfiguration.SchemaVersion)
        {
            throw new InvalidWorkspaceSettingsException();
        }

        return new SettingsSnapshot(workspaceId, deviceId, row.WorkspaceRevision, row.SettingsRevision, row.TimeZone,
            JsonSerializer.Deserialize<DevicePreferences>(row.Preferences)!,
            Guid.Parse(row.RuleId), row.RuleVersion, JsonSerializer.Deserialize<RuleConfiguration>(row.Rules)!,
            DateTimeOffset.FromUnixTimeMilliseconds(row.UpdatedAt));
    }

    private sealed class SettingsReadRow
    {
        public long WorkspaceRevision { get; init; }
        public long SettingsRevision { get; init; }
        public required string TimeZone { get; init; }
        public long UpdatedAt { get; init; }
        public required string RuleId { get; init; }
        public long RuleVersion { get; init; }
        public int RuleSchemaVersion { get; init; }
        public required string Rules { get; init; }
        public required string Preferences { get; init; }
    }
}
