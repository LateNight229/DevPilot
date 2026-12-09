using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed class WorkspaceSettingsTests : IAsyncLifetime
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "ProjectOS.T006", Guid.NewGuid().ToString("N"));
    private readonly Guid workspace = Guid.NewGuid();
    private readonly Guid device = Guid.NewGuid();
    private readonly Guid correlation = Guid.NewGuid();
    private static readonly DateTimeOffset TestTime = new(2026, 12, 7, 9, 0, 0, TimeSpan.FromHours(7));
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
    public async Task RestartPersistsSettingsAndApprovedRuleHistoryWithUtcAudit()
    {
        var initial = InitialSettings();
        var approved = initial with
        {
            Change = WorkspaceChange.ApproveRule,
            Rules = initial.Rules with { UrgencyWeight = 29, DelayWeight = 26 },
            Preferences = initial.Preferences with { DarkTheme = true }
        };
        var approvalId = Guid.NewGuid();
        await using (var provider = await OpenAsync())
        {
            var service = provider.GetRequiredService<WorkspaceSettingsService>();
            await service.SaveAsync(Guid.NewGuid(), initial);
            await service.SaveAsync(approvalId, approved);
        }

        await using var reopened = await OpenAsync();
        var settings = reopened.GetRequiredService<WorkspaceSettingsService>();
        var current = Assert.IsType<SettingsSnapshot>(await settings.ReadAsync(workspace, device));
        Assert.Equal(2L, current.RuleVersion);
        Assert.Equal(1L, current.WorkspaceRevision);
        Assert.Equal(approved.Rules, current.Rules);
        Assert.Equal(approved.Preferences, current.Preferences);
        Assert.Equal("Asia/Ho_Chi_Minh", current.TimeZone);
        Assert.Equal(TimeSpan.Zero, current.UpdatedAt.Offset);
        Assert.Equal(TestTime, current.UpdatedAt);
        Assert.Null(await settings.ReadAsync(workspace, Guid.NewGuid()));

        await settings.SaveAsync(approvalId, approved);
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM command_receipt;"));
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM audit_event;"));
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM rule_set;"));
        Assert.Equal(30L, await SqlAsync("SELECT json_extract(config, '$.UrgencyWeight') FROM rule_set WHERE version = 1;"));
        Assert.Equal(TestTime.ToUnixTimeMilliseconds(), await SqlAsync("""
            SELECT min(approved_at) FROM rule_set WHERE typeof(approved_at) = 'integer';
            """));
        Assert.Equal(TestTime.ToUnixTimeMilliseconds(), await SqlAsync("""
            SELECT min(recorded_at) FROM audit_event WHERE occurred_at = recorded_at AND typeof(recorded_at) = 'integer';
            """));
        Assert.Equal(correlation.ToString("D"), await SqlAsync("SELECT correlation_id FROM audit_event LIMIT 1;"));
        Assert.Equal(1L, await SqlAsync("""
            SELECT count(*) FROM audit_event WHERE json_extract(before_json, '$.RuleVersion') = 1
                AND json_extract(after_json, '$.RuleVersion') = 2;
            """));
        Assert.Null(await SqlAsync("PRAGMA foreign_key_check;"));
    }

    [Fact]
    public async Task InvalidRuleAndTimezoneLeaveActiveSettingsAndAuditUnchanged()
    {
        await using var provider = await OpenAsync();
        var service = provider.GetRequiredService<WorkspaceSettingsService>();
        var initial = InitialSettings();
        await service.SaveAsync(Guid.NewGuid(), initial);
        var before = await service.ReadAsync(workspace, device);

        var invalid = initial with
        {
            Change = WorkspaceChange.ApproveRule,
            Rules = initial.Rules with { ValueWeight = 21 }
        };
        await Assert.ThrowsAsync<InvalidWorkspaceSettingsException>(() => service.SaveAsync(Guid.NewGuid(), invalid));
        await Assert.ThrowsAsync<InvalidWorkspaceSettingsException>(() => service.SaveAsync(Guid.NewGuid(),
            invalid with { Rules = initial.Rules, TimeZone = "Synthetic-Invalid-TimeZone" }));

        Assert.Equal(before, await service.ReadAsync(workspace, device));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM rule_set;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM audit_event;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM command_receipt;"));
    }

    [Fact]
    public async Task AuditFailureRollsBackSettingsAndRuleAndRetrySucceeds()
    {
        await using var provider = await OpenAsync();
        var service = provider.GetRequiredService<WorkspaceSettingsService>();
        var initial = InitialSettings();
        await service.SaveAsync(Guid.NewGuid(), initial);
        var before = await service.ReadAsync(workspace, device);
        var update = initial with { Change = WorkspaceChange.ApproveRule, TimeZone = "UTC" };
        var commandId = Guid.NewGuid();
        await SqlAsync("""
            CREATE TRIGGER fail_audit BEFORE INSERT ON audit_event BEGIN SELECT RAISE(ABORT, 'Fixture'); END;
            """);

        await Assert.ThrowsAsync<SqliteException>(() => service.SaveAsync(commandId, update));
        Assert.Equal(before, await service.ReadAsync(workspace, device));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM rule_set;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM command_receipt;"));

        await SqlAsync("DROP TRIGGER fail_audit;");
        await service.SaveAsync(commandId, update);
        await Assert.ThrowsAsync<WorkspaceSettingsConflictException>(() => service.SaveAsync(Guid.NewGuid(), update));
        Assert.Equal("UTC", (await service.ReadAsync(workspace, device))!.TimeZone);
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM audit_event;"));
    }

    [Fact]
    public async Task LegacySchemaWithoutVerifiedBackupRemainsUnmodified()
    {
        Directory.CreateDirectory(directory);
        var connectionString = new SqliteConnectionStringBuilder { DataSource = DatabasePath, Pooling = false };
        var options = new DbContextOptionsBuilder<WorkspaceDbContext>().UseSqlite(connectionString.ToString()).Options;
        await using (var context = new WorkspaceDbContext(options))
        {
            await context.Database.MigrateAsync("20261209000000_InitialWorkspace");
        }

        File.WriteAllText(DatabasePath + ".backups", "Backup directory unavailable");
        var database = new WorkspaceDatabase(DatabasePath);
        await Assert.ThrowsAsync<IOException>(() => database.InitializeAsync());
        Assert.Equal(WorkspaceDatabaseState.SafeMode, database.State);
        Assert.Equal(1L, await SqlAsync("PRAGMA user_version;"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM sqlite_schema WHERE name = 'workspace_settings';"));
    }

    private SaveWorkspaceSettings InitialSettings() => new(workspace, device, correlation, 0,
        WorkspaceChange.InitializeSettings, "Asia/Ho_Chi_Minh", new DevicePreferences(false, true, false, 6, 0x50),
        new RuleConfiguration());

    private async Task<ServiceProvider> OpenAsync()
    {
        var services = new ServiceCollection();
        services.AddSingleton<TimeProvider>(new FixtureClock());
        var provider = services.AddWorkspacePersistence(DatabasePath).BuildServiceProvider();
        try
        {
            await provider.GetRequiredService<WorkspaceDatabase>().InitializeAsync();
            return provider;
        }
        catch
        {
            await provider.DisposeAsync();
            throw;
        }
    }

    private async Task<object?> SqlAsync(string sql)
    {
        await using var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath, Pooling = false, ForeignKeys = true
        }.ToString());
        await db.OpenAsync();
        using var command = db.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }

    private sealed class FixtureClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => TestTime;
    }
}
