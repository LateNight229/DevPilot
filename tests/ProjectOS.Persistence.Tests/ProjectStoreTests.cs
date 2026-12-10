using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed class ProjectStoreTests : IAsyncLifetime
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "ProjectOS.T009", Guid.NewGuid().ToString("N"));
    private readonly Guid workspace = Guid.NewGuid();
    private readonly Guid device = Guid.NewGuid();
    private readonly Guid project = Guid.NewGuid();
    private static readonly DateOnly ReviewDate = new(2026, 12, 18);
    private static readonly ProjectDetails Details = new("Standalone", "Local project", 4, ["core"], ReviewDate);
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
    public async Task StandaloneRegistrationAndGoalCrudPersistWithStableIdentitiesAndAudit()
    {
        Guid initialGoal;
        Guid addedGoal;
        await using (var provider = await OpenAsync())
        {
            var service = provider.GetRequiredService<ProjectService>();
            var commandId = Guid.NewGuid();
            var request = Request(0, new RegisterProject(" demo ", Details, [new("Ship Core", null)]));
            var receipt = await service.SaveAsync(commandId, request);
            var replay = await service.SaveAsync(commandId, request);
            Assert.Equal(receipt.Result.GetRawText(), replay.Result.GetRawText());
            await Assert.ThrowsAsync<CommandIdConflictException>(() => service.SaveAsync(commandId,
                request with { Change = new RegisterProject("other", Details, []) }));
            await Assert.ThrowsAsync<ProjectWriteException>(() => service.SaveAsync(Guid.NewGuid(),
                request with { ProjectId = Guid.NewGuid() }));
            initialGoal = Assert.Single((await ReadAsync(service)).Goals).Id;

            await SaveAsync(service, 0, new EditProject(Details with { Name = "Renamed", ValueRating = 5, Tags = ["v1"] }));
            await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, 0, new EditProject(Details)));
            var add = await SaveAsync(service, 1, new AddProjectGoal(new("Document", null, false)));
            addedGoal = add.Result.GetProperty("GoalId").GetGuid();
            await SaveAsync(service, 2, new EditProjectGoal(initialGoal, 0, new("Ship offline Core", "Verified")));
            await SaveAsync(service, 3, new RetireProjectGoal(addedGoal, 0));
        }

        await using var restarted = await OpenAsync(initializeSettings: false);
        var reader = restarted.GetRequiredService<ProjectService>();
        var saved = await ReadAsync(reader);
        Assert.Equal(project, saved.Id);
        Assert.Equal("DEMO", saved.Code);
        Assert.Equal("Renamed", saved.Details.Name);
        Assert.Equal(5, saved.Details.ValueRating);
        Assert.Equal(new[] { "v1" }, saved.Details.Tags);
        Assert.Equal(ReviewDate, saved.Details.NextReviewDate);
        Assert.Equal(ProjectLifecycle.Draft, saved.Lifecycle);
        Assert.Equal(4, saved.Revision);
        Assert.Equal("Ship offline Core", saved.Goals.Single(goal => goal.Id == initialGoal).Details.Title);
        Assert.NotNull(saved.Goals.Single(goal => goal.Id == addedGoal).RetiredAt);
        Assert.Null(await reader.ReadAsync(Guid.NewGuid(), project));
        Assert.Equal(5L, await SqlAsync("SELECT count(*) FROM audit_event WHERE entity_kind IN ('Project','Goal');"));
        Assert.Equal(6L, await SqlAsync("SELECT count(*) FROM command_receipt;"));
        Assert.Equal(5L, await SqlAsync("SELECT revision FROM workspace;"));
    }

    [Fact]
    public async Task LifecycleGuardsPauseCompletionArchiveAndRestoreWithoutLosingHistory()
    {
        await using var provider = await OpenAsync();
        var service = provider.GetRequiredService<ProjectService>();
        await SaveAsync(service, 0, new RegisterProject("DEMO", Details, [new("Ship", null)]));
        await RejectAsync(0, ProjectLifecycle.Active, new(OwnerConfirmed: true, GoalsConfirmed: true));
        await TransitionAsync(0, ProjectLifecycle.Active,
            new(OwnerConfirmed: true, GoalsConfirmed: true, HasNextOrPlanningAction: true));
        await RejectAsync(1, ProjectLifecycle.Paused, new(HasRunningSession: false, Reason: "Waiting"));
        await RejectAsync(1, ProjectLifecycle.Paused, new(HasRunningSession: true, Reason: "Waiting", NextReviewDate: ReviewDate));
        await TransitionAsync(1, ProjectLifecycle.Paused,
            new(HasRunningSession: false, Reason: "Waiting", NextReviewDate: ReviewDate));
        var paused = await ReadAsync(service);
        Assert.False(ProjectLifecycleRules.AllowsExecution(paused.Lifecycle));
        Assert.Equal(ReviewDate, paused.Details.NextReviewDate);
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, 2,
            new EditProject(Details with { NextReviewDate = null })));
        await RejectAsync(2, ProjectLifecycle.Completed, new(OwnerConfirmed: true, RequiredMilestonesSatisfied: true));
        await RejectAsync(2, ProjectLifecycle.Completed, new(OwnerConfirmed: true, GoalsConfirmed: true));
        await RejectAsync(2, ProjectLifecycle.Archived, new(OwnerConfirmed: true, HasRunningSession: true));
        await TransitionAsync(2, ProjectLifecycle.Archived, new(OwnerConfirmed: true, HasRunningSession: false));

        var archived = await ReadAsync(service);
        Assert.Equal(ProjectLifecycle.Paused, archived.PreviousLifecycle);
        Assert.Equal(paused.Goals, archived.Goals);
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, 3, new EditProject(Details)));
        await RejectAsync(3, ProjectLifecycle.Paused, new());
        await RejectAsync(3, ProjectLifecycle.Draft, new(OwnerConfirmed: true));
        await TransitionAsync(3, ProjectLifecycle.Paused, new(OwnerConfirmed: true));
        var restored = await ReadAsync(service);
        Assert.Equal(paused.PauseReason, restored.PauseReason);
        Assert.Equal(paused.Details.NextReviewDate, restored.Details.NextReviewDate);
        Assert.Equal(paused.Goals, restored.Goals);

        await RejectAsync(4, ProjectLifecycle.Active, new());
        var resumed = await TransitionAsync(4, ProjectLifecycle.Active, new(ScopeContextAndCapacityReviewed: true));
        Assert.True(resumed.Result.GetProperty("ReplanRequested").GetBoolean());
        await TransitionAsync(5, ProjectLifecycle.Archived, new(OwnerConfirmed: true, HasRunningSession: false));
        await RejectAsync(6, ProjectLifecycle.Active, new(OwnerConfirmed: true));
        await TransitionAsync(6, ProjectLifecycle.Active, new(OwnerConfirmed: true, EligibilityReviewed: true));
        await TransitionAsync(7, ProjectLifecycle.Completed,
            new(OwnerConfirmed: true, GoalsConfirmed: true, RequiredMilestonesSatisfied: true));
        await RejectAsync(8, ProjectLifecycle.Active, new(Reason: "New scope"));
        await TransitionAsync(8, ProjectLifecycle.Active, new(Reason: "New scope", AffectedMilestonesReviewed: true));
        Assert.Equal(10L, await SqlAsync("SELECT count(*) FROM audit_event WHERE entity_kind = 'Project';"));
        Assert.Equal(2L, await SqlAsync("""
            SELECT count(*) FROM audit_event
            WHERE entity_kind = 'Project' AND json_extract(after_json, '$.Lifecycle') = 4
              AND json_extract(before_json, '$.Lifecycle') IN (1, 2);
            """));

        Task<WriteReceipt> TransitionAsync(long revision, ProjectLifecycle target, ProjectLifecycleReview review) =>
            SaveAsync(service, revision, new ChangeProjectLifecycle(target, review));
        Task RejectAsync(long revision, ProjectLifecycle target, ProjectLifecycleReview review) =>
            Assert.ThrowsAsync<ProjectWriteException>(() => TransitionAsync(revision, target, review));
    }

    [Fact]
    public async Task InvalidInitialGoalRollsBackProjectGoalsAuditAndReceipt()
    {
        await using var provider = await OpenAsync();
        var service = provider.GetRequiredService<ProjectService>();
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, 0,
            new RegisterProject("DEMO", Details, [new("Valid", null), new(" ", null)])));
        Assert.Null(await service.ReadAsync(workspace, project));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM goal;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM audit_event;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM command_receipt;"));
        Assert.Equal(0L, await SqlAsync("SELECT revision FROM workspace;"));
    }

    [Fact]
    public async Task UpgradeFromSettingsSchemaKeepsExistingWorkspaceAndVerifiedBackup()
    {
        Directory.CreateDirectory(directory);
        var options = new DbContextOptionsBuilder<WorkspaceDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder { DataSource = DatabasePath, Pooling = false }.ToString()).Options;
        await using (var legacy = new WorkspaceDbContext(options))
        {
            await legacy.Database.MigrateAsync("20261209000100_WorkspaceSettings");
            await legacy.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO workspace(id, name, created_at, revision) VALUES ({workspace.ToString("D")}, 'legacy', 0, 9);
                INSERT INTO device(id, workspace_id, label, registered_at)
                VALUES ({device.ToString("D")}, {workspace.ToString("D")}, 'legacy device', 0);
                """);
        }

        await using var provider = await OpenAsync(initializeSettings: false);
        Assert.Equal(4L, await SqlAsync("PRAGMA user_version;"));
        Assert.Equal("legacy", await SqlAsync("SELECT name FROM workspace;"));
        Assert.Equal("legacy device", await SqlAsync("SELECT label FROM device;"));
        Assert.Equal(9L, await SqlAsync("SELECT revision FROM workspace;"));
        Assert.Null(await SqlAsync("PRAGMA foreign_key_check;"));
        var backup = Assert.Single(Directory.GetDirectories(DatabasePath + ".backups"));
        var backupPath = Path.Combine(backup, "workspace.db");
        Assert.Equal(2L, await SqlAsync("PRAGMA user_version;", backupPath));
        Assert.Equal("legacy device", await SqlAsync("SELECT label FROM device;", backupPath));
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;", backupPath));
        await SaveAsync(provider.GetRequiredService<ProjectService>(), 0, new RegisterProject("DEMO", Details, []));
    }

    [Fact]
    public async Task UpgradeFromProjectSchemaPreservesUnknownAndWeeklyHoursAcrossRestart()
    {
        Directory.CreateDirectory(directory);
        var options = new DbContextOptionsBuilder<WorkspaceDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder { DataSource = DatabasePath, Pooling = false }.ToString()).Options;
        var otherWorkspace = Guid.NewGuid();
        var zeroProject = Guid.NewGuid();
        var unknownProject = Guid.NewGuid();
        await using (var legacy = new WorkspaceDbContext(options))
        {
            await legacy.Database.MigrateAsync("20261209000200_ProjectSchema");
            await legacy.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO workspace(id, name, created_at) VALUES ({workspace.ToString("D")}, 'test', 0);
                INSERT INTO device(id, workspace_id, label, registered_at)
                    VALUES ({device.ToString("D")}, {workspace.ToString("D")}, 'test device', 0);
                INSERT INTO project(id, workspace_id, code, name, lifecycle, created_at, updated_at)
                    VALUES ({project.ToString("D")}, {workspace.ToString("D")}, 'LEGACY', 'Legacy', 'Draft', 0, 0);
                """);
        }

        await using (var upgraded = await OpenAsync(initializeSettings: false))
        {
            var service = upgraded.GetRequiredService<ProjectService>();
            Assert.Null((await ReadAsync(service)).Details.PlannedHoursPerWeek);
            Assert.Equal(project, Assert.Single(await service.ListAsync(workspace)).Id);
            Assert.Empty(await service.ListAsync(otherWorkspace));
            Assert.Null(await service.ReadAsync(otherWorkspace, project));

            await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, 0,
                new EditProject(Details with { PlannedHoursPerWeek = -1 })));
            Assert.Equal(0, (await ReadAsync(service)).Revision);
            await SaveAsync(service, 0, new EditProject(Details with { PlannedHoursPerWeek = 3.5 }));
            await service.SaveAsync(Guid.NewGuid(), Request(0,
                new RegisterProject("ZERO", Details with { PlannedHoursPerWeek = 0 }, [])) with { ProjectId = zeroProject });
            await service.SaveAsync(Guid.NewGuid(), Request(0,
                new RegisterProject("UNKNOWN", Details with { PlannedHoursPerWeek = 4 }, [])) with { ProjectId = unknownProject });
            await service.SaveAsync(Guid.NewGuid(), Request(0, new EditProject(Details)) with { ProjectId = unknownProject });
        }

        await using var restarted = await OpenAsync(initializeSettings: false);
        var reader = restarted.GetRequiredService<ProjectService>();
        Assert.Equal(3.5, (await ReadAsync(reader)).Details.PlannedHoursPerWeek);
        Assert.Equal(0, (await reader.ReadAsync(workspace, zeroProject))!.Details.PlannedHoursPerWeek);
        Assert.Null((await reader.ReadAsync(workspace, unknownProject))!.Details.PlannedHoursPerWeek);
        Assert.Equal(3, (await reader.ListAsync(workspace)).Count);
        Assert.Equal(4L, await SqlAsync("SELECT count(*) FROM audit_event WHERE entity_kind = 'Project';"));
        Assert.Equal(1L, await SqlAsync("""
            SELECT count(*) FROM audit_event WHERE operation = 'EditProject'
            AND json_extract(after_json, '$.Details.PlannedHoursPerWeek') = 3.5;
            """));
        Assert.Equal(4L, await SqlAsync("PRAGMA user_version;"));
        var backup = Path.Combine(Assert.Single(Directory.GetDirectories(DatabasePath + ".backups")), "workspace.db");
        Assert.Equal(3L, await SqlAsync("PRAGMA user_version;", backup));
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;", backup));
    }

    private async Task<ServiceProvider> OpenAsync(bool initializeSettings = true)
    {
        var provider = new ServiceCollection().AddWorkspacePersistence(DatabasePath).BuildServiceProvider();
        try
        {
            await provider.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
            if (initializeSettings)
            {
                await provider.GetRequiredService<WorkspaceSettingsService>().SaveAsync(Guid.NewGuid(),
                    new SaveWorkspaceSettings(workspace, device, Guid.NewGuid(), 0, WorkspaceChange.InitializeSettings,
                        "Asia/Ho_Chi_Minh", new(false, true, false, 6, 0x50), new RuleConfiguration()));
            }

            return provider;
        }
        catch
        {
            await provider.DisposeAsync();
            throw;
        }
    }

    private ProjectWriteRequest Request(long revision, ProjectChange change) =>
        new(workspace, device, Guid.NewGuid(), project, revision, change);

    private Task<WriteReceipt> SaveAsync(ProjectService service, long revision, ProjectChange change) =>
        service.SaveAsync(Guid.NewGuid(), Request(revision, change));

    private async Task<ProjectSnapshot> ReadAsync(ProjectService service) =>
        Assert.IsType<ProjectSnapshot>(await service.ReadAsync(workspace, project));

    private async Task<object?> SqlAsync(string sql, string? path = null)
    {
        await using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path ?? DatabasePath, Mode = SqliteOpenMode.ReadOnly, Pooling = false, ForeignKeys = true
        }.ToString());
        await connection.OpenAsync();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }
}
