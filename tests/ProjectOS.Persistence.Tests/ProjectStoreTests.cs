using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests : IAsyncLifetime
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
        Assert.Equal(8L, await SqlAsync("PRAGMA user_version;"));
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
        Assert.Equal(8L, await SqlAsync("PRAGMA user_version;"));
        var backup = Path.Combine(Assert.Single(Directory.GetDirectories(DatabasePath + ".backups")), "workspace.db");
        Assert.Equal(3L, await SqlAsync("PRAGMA user_version;", backup));
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;", backup));
    }

    [Fact]
    public async Task WorkItemDraftsKeepUnknownFieldsAndListOnlyScopedLeaves()
    {
        await using var provider = await OpenAsync();
        var projects = provider.GetRequiredService<ProjectService>();
        await SaveAsync(projects, 0, new RegisterProject("DEMO", Details, [new("Goal", null)]));
        var goal = Assert.Single((await ReadAsync(projects)).Goals);
        var work = provider.GetRequiredService<WorkItemService>();
        var milestone = Guid.NewGuid();
        var phase = Guid.NewGuid();
        var parent = Guid.NewGuid();
        var child = Guid.NewGuid();
        var backlog = Guid.NewGuid();

        await SaveWorkAsync(work, new AddMilestone(milestone, "M1", "Milestone", goal.Id));
        await SaveWorkAsync(work, new AddPhase(phase, milestone, "Phase"));
        await SaveWorkAsync(work, new AddTaskDraft(parent, "T1", "Parent", new(milestone), new(), true));
        await SaveWorkAsync(work, new AddTaskDraft(child, "T2", "Child", new(milestone, phase, parent), new()));
        var commandId = Guid.NewGuid();
        var request = new WorkItemWriteRequest(workspace, device, Guid.NewGuid(), project,
            (long)(await SqlAsync("SELECT revision FROM workspace;"))!,
            new AddTaskDraft(backlog, "T3", "Unscheduled", new(), new(Goal: "Draft goal")));
        var receipt = await work.SaveAsync(commandId, request);
        var replay = await work.SaveAsync(commandId, request);

        Assert.Equal(receipt.Result.GetRawText(), replay.Result.GetRawText());
        Assert.Equal(child, Assert.Single(await work.ListScopeLeafIdsAsync(workspace, project)));
        Assert.Empty(await work.ListScopeLeafIdsAsync(Guid.NewGuid(), project));
        Assert.Equal(1L, await SqlAsync("""
            SELECT count(*) FROM task WHERE code = 'T3' AND status = 'Backlog' AND milestone_id IS NULL
                AND goal = 'Draft goal' AND scope IS NULL AND next_action IS NULL AND estimate_minutes IS NULL
                AND remaining_minutes IS NULL;
            """));
        Assert.Equal(4L, await SqlAsync("SELECT count(*) FROM work_node;"));
        Assert.Equal(3L, await SqlAsync("SELECT count(*) FROM audit_event WHERE entity_kind = 'Task';"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM pragma_foreign_key_check;"));
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;"));
    }

    [Fact]
    public async Task InvalidHierarchyAndCodesLeaveNodesRevisionsAuditAndReceiptsUnchanged()
    {
        await using var provider = await OpenAsync();
        var projects = provider.GetRequiredService<ProjectService>();
        await SaveAsync(projects, 0, new RegisterProject("DEMO", Details, []));
        var foreignProject = Guid.NewGuid();
        await projects.SaveAsync(Guid.NewGuid(), Request(0,
            new RegisterProject("OTHER", Details, [new("Other goal", null)])) with { ProjectId = foreignProject });
        var foreignGoal = Assert.Single((await projects.ReadAsync(workspace, foreignProject))!.Goals);
        var work = provider.GetRequiredService<WorkItemService>();
        var milestone = Guid.NewGuid();
        var foreignMilestone = Guid.NewGuid();
        var foreignPhase = Guid.NewGuid();
        var root = Guid.NewGuid();
        var branch = Guid.NewGuid();
        var foreignParent = Guid.NewGuid();

        await SaveWorkAsync(work, new AddMilestone(milestone, "M1", "Milestone"));
        await SaveWorkAsync(work, new AddMilestone(foreignMilestone, "M1", "Other milestone"), foreignProject);
        await SaveWorkAsync(work, new AddPhase(foreignPhase, foreignMilestone, "Other phase"), foreignProject);
        await SaveWorkAsync(work, new AddTaskDraft(root, "T1", "Root", new(milestone), new(), true));
        await SaveWorkAsync(work, new AddTaskDraft(branch, "T2", "Branch", new(milestone, ParentTaskId: root), new(), true));
        await SaveWorkAsync(work, new AddTaskDraft(foreignParent, "T1", "Other root", new(), new(), true), foreignProject);
        await SaveWorkAsync(work, new ChangeTaskParent(branch, null));
        await SaveWorkAsync(work, new ChangeTaskParent(branch, root));

        const string stateQuery = """
            SELECT json_array((SELECT revision FROM workspace), (SELECT count(*) FROM audit_event),
                (SELECT count(*) FROM command_receipt), (SELECT count(*) FROM work_node),
                (SELECT count(*) FROM phase), (SELECT count(*) FROM milestone), (SELECT count(*) FROM task),
                (SELECT total(revision) FROM task), (SELECT count(parent_task_id) FROM task));
            """;
        var before = await SqlAsync(stateQuery);
        WorkItemChange[] invalid =
        [
            new ChangeTaskParent(root, branch),
            new ChangeTaskParent(root, root),
            new AddTaskDraft(Guid.NewGuid(), " t1 ", "Duplicate", new(), new()),
            new AddMilestone(Guid.NewGuid(), " m1 ", "Duplicate"),
            new AddMilestone(Guid.NewGuid(), "M2", "Wrong goal", foreignGoal.Id),
            new AddPhase(Guid.NewGuid(), foreignMilestone, "Wrong project"),
            new AddTaskDraft(Guid.NewGuid(), "T3", "Wrong milestone", new(foreignMilestone), new()),
            new AddTaskDraft(Guid.NewGuid(), "T3", "Wrong phase", new(milestone, foreignPhase), new()),
            new AddTaskDraft(Guid.NewGuid(), "T3", "Phase without milestone", new(PhaseId: foreignPhase), new()),
            new AddTaskDraft(Guid.NewGuid(), "T3", "Wrong project parent", new(ParentTaskId: foreignParent), new()),
            new AddTaskDraft(Guid.NewGuid(), "T3", "Wrong milestone parent", new(ParentTaskId: root), new()),
            new AddTaskDraft(milestone, "T3", "Duplicate node identity", new(), new())
        ];
        foreach (var change in invalid)
        {
            await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work, change));
            Assert.Equal(before, await SqlAsync(stateQuery));
        }

        var stale = new WorkItemWriteRequest(workspace, device, Guid.NewGuid(), project, 0,
            new AddMilestone(Guid.NewGuid(), "M2", "Stale"));
        await Assert.ThrowsAsync<WorkItemWriteException>(() => work.SaveAsync(Guid.NewGuid(), stale));
        Assert.Equal(before, await SqlAsync(stateQuery));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM pragma_foreign_key_check;"));
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;"));
    }

    [Fact]
    public async Task UpgradeFromAllocationSchemaBacksUpAndEnforcesCompositeForeignKeys()
    {
        Directory.CreateDirectory(directory);
        var options = new DbContextOptionsBuilder<WorkspaceDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath, Pooling = false, ForeignKeys = true
            }.ToString()).Options;
        var otherProject = Guid.NewGuid();
        var goal = Guid.NewGuid();
        await using (var legacy = new WorkspaceDbContext(options))
        {
            await legacy.Database.MigrateAsync("20261210000100_ProjectAllocationMetadata");
            await legacy.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO workspace(id, name, created_at) VALUES ({workspace.ToString("D")}, 'test', 0);
                INSERT INTO project(id, workspace_id, code, name, lifecycle, created_at, updated_at, planned_hours_per_week)
                VALUES ({project.ToString("D")}, {workspace.ToString("D")}, 'A', 'A', 'Draft', 0, 0, 3.5),
                       ({otherProject.ToString("D")}, {workspace.ToString("D")}, 'B', 'B', 'Draft', 0, 0, NULL);
                INSERT INTO goal(id, project_id, title) VALUES ({goal.ToString("D")}, {otherProject.ToString("D")}, 'Goal');
                """);
        }

        await using var provider = await OpenAsync(initializeSettings: false);
        Assert.Equal(3.5, (await ReadAsync(provider.GetRequiredService<ProjectService>())).Details.PlannedHoursPerWeek);
        var backup = Path.Combine(Assert.Single(Directory.GetDirectories(DatabasePath + ".backups")), "workspace.db");
        Assert.Equal(4L, await SqlAsync("PRAGMA user_version;", backup));
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;", backup));
        Assert.Equal(8L, await SqlAsync("PRAGMA user_version;"));
        Assert.Equal(4L, await SqlAsync("""
            SELECT count(*) FROM sqlite_schema WHERE type = 'table' AND name IN ('work_node','milestone','phase','task');
            """));

        await using var db = new WorkspaceDbContext(options);
        await using (var transaction = await db.Database.BeginTransactionAsync())
        {
            var node = Guid.NewGuid().ToString("D");
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO work_node(id, project_id, kind, created_at) VALUES ({node}, {project.ToString("D")}, 'Milestone', 0);
                """);
            var error = await Assert.ThrowsAsync<SqliteException>(() => db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO milestone(id, project_id, goal_id, code, title)
                VALUES ({node}, {project.ToString("D")}, {goal.ToString("D")}, 'M1', 'Wrong project');
                """));
            Assert.Equal(787, error.SqliteExtendedErrorCode);
            await transaction.RollbackAsync();
        }

        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM work_node;"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM pragma_foreign_key_check;"));
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;"));
    }

    [Fact]
    public async Task CrossProjectDependencyCycleRollsBackWithPathAndDurableReceipts()
    {
        await using var provider = await OpenAsync();
        var projects = provider.GetRequiredService<ProjectService>();
        await SaveAsync(projects, 0, new RegisterProject("A", Details, []));
        var other = Guid.NewGuid();
        await projects.SaveAsync(Guid.NewGuid(), Request(0, new RegisterProject("B", Details, [])) with { ProjectId = other });
        var work = provider.GetRequiredService<WorkItemService>();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var c = Guid.NewGuid();
        await SaveWorkAsync(work, new AddTaskDraft(a, "A", "A", new(), new()));
        await SaveWorkAsync(work, new AddTaskDraft(b, "B", "B", new(), new()), other);
        await SaveWorkAsync(work, new AddTaskDraft(c, "C", "C", new(), new()));

        var revision = (long)(await SqlAsync("SELECT revision FROM workspace;"))!;
        var first = new WorkItemWriteRequest(workspace, device, Guid.NewGuid(), other, revision,
            new AddDependency(Guid.NewGuid(), a, b));
        var commandId = Guid.NewGuid();
        var receipt = await work.SaveAsync(commandId, first);
        await SaveWorkAsync(work, new AddDependency(Guid.NewGuid(), b, c));
        var before = await SqlAsync(ReadinessState);
        var error = await Assert.ThrowsAsync<DependencyCycleException>(() =>
            SaveWorkAsync(work, new AddDependency(Guid.NewGuid(), c, a)));
        Assert.Equal(new[] { a, b, c, a }, error.Cycle);
        await Assert.ThrowsAsync<WorkItemWriteException>(() =>
            SaveWorkAsync(work, new AddDependency(Guid.NewGuid(), a, b), other));
        Assert.Equal(receipt.Result.GetRawText(), (await work.SaveAsync(commandId, first)).Result.GetRawText());
        Assert.Equal(before, await SqlAsync(ReadinessState));
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM dependency WHERE retired_at IS NULL;"));
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation = 'AddDependency';"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM pragma_foreign_key_check;"));
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;"));
    }

    [Fact]
    public async Task ReadinessCountsTwoOfSevenAndFirstTaskStartsWithoutCheckpoint()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var task = Guid.NewGuid();
        await SaveWorkAsync(work, new AddTaskDraft(task, "T1", "First", new(), new("Goal", "Scope")));
        var before = await SqlAsync(ReadinessState);
        var error = await Assert.ThrowsAsync<TaskReadinessException>(() =>
            SaveWorkAsync(work, new MarkTaskReady(task, false)));
        Assert.Equal(2, error.Readiness.PassedChecks);
        Assert.Equal(28.6m, decimal.Round(error.Readiness.ClarityPercent, 1));
        Assert.Contains(ReadinessCheck.Acceptance, error.Readiness.MissingChecks);
        Assert.False(error.Readiness.CanReady);
        Assert.Equal(before, await SqlAsync(ReadinessState));

        await SaveWorkAsync(work, new UpdateTaskDraft(task, CompleteDraft));
        await SaveWorkAsync(work, new AddTaskCriterion(Guid.NewGuid(), task, "AC1", "Report opens with one entry."));
        await SaveWorkAsync(work, new MarkTaskReady(task, true));
        await SaveWorkAsync(work, new StartTask(task));
        Assert.Equal("InProgress", await SqlAsync("SELECT status FROM task;"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM sqlite_schema WHERE name = 'checkpoint';"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation = 'StartTask';"));
    }

    [Fact]
    public async Task StartRechecksAcceptanceAndManualRecordsCannotSatisfyPrerequisites()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        await AddReadyInputsAsync(work, a, "A");
        await AddReadyInputsAsync(work, b, "B");
        await SaveWorkAsync(work, new MarkTaskReady(a, true));
        await SaveWorkAsync(work, new StartTask(a));
        await SaveWorkAsync(work, new AddDependency(Guid.NewGuid(), a, b));
        await SaveWorkAsync(work, new AddTaskAction(Guid.NewGuid(), b, TaskActionKind.Unblock, "A", "Review A", 30));
        await SaveWorkAsync(work, new RecordTaskEvidence(Guid.NewGuid(), a, "test-run-1"));
        var blocker = Guid.NewGuid();
        await SaveWorkAsync(work, new OpenTaskBlocker(blocker, b, "Waiting for input", "Review input"));
        var before = await SqlAsync(ReadinessState);
        var incomplete = await Assert.ThrowsAsync<TaskReadinessException>(() =>
            SaveWorkAsync(work, new MarkTaskReady(b, true)));
        Assert.Equal(7, incomplete.Readiness.PassedChecks);
        Assert.Equal(a, Assert.Single(incomplete.Readiness.UnsatisfiedPrerequisites));
        Assert.Equal(blocker, Assert.Single(incomplete.Readiness.OpenBlockers));
        await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work, new StartTask(b)));
        Assert.Equal(before, await SqlAsync(ReadinessState));
        await SaveWorkAsync(work, new ResolveTaskBlocker(blocker, "Input received"));

        // Inject acceptance facts into the temporary fixture. Owner acceptance commands belong to T013.
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
        var acceptance = Guid.NewGuid().ToString("D");
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE task SET status = 'Done', remaining_minutes = 0 WHERE id = {a.ToString("D")};
            """);
        await Assert.ThrowsAsync<TaskReadinessException>(() => SaveWorkAsync(work, new MarkTaskReady(b, true)));
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO acceptance(id,node_id,node_revision,accepted_at,actor,reason,command_id)
            SELECT {acceptance},id,revision,0,'Owner','Verified fixture',{Guid.NewGuid().ToString("D")}
            FROM task WHERE id = {a.ToString("D")}
            """);
        await SaveWorkAsync(work, new MarkTaskReady(b, true));
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO acceptance_invalidation(id,acceptance_id,reason,invalidated_at,actor,command_id)
            VALUES ({Guid.NewGuid().ToString("D")},{acceptance},'Reopened',1,'Owner',{Guid.NewGuid().ToString("D")})
            """);
        before = await SqlAsync(ReadinessState);
        var invalidated = await Assert.ThrowsAsync<TaskReadinessException>(() => SaveWorkAsync(work, new StartTask(b)));
        Assert.Equal(a, Assert.Single(invalidated.Readiness.UnsatisfiedPrerequisites));
        Assert.Equal(before, await SqlAsync(ReadinessState));
        Assert.Equal("Unverified", await SqlAsync("SELECT verification_state FROM evidence;"));
        Assert.Equal("Open", await SqlAsync("SELECT status FROM action_item;"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM pragma_foreign_key_check;"));
    }

    [Fact]
    public async Task StartingThirdLeafRejectsAtWorkspaceWipCap()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var tasks = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
        foreach (var task in tasks)
        {
            await AddReadyInputsAsync(work, task, task.ToString("D"));
            await SaveWorkAsync(work, new MarkTaskReady(task, true));
        }

        await SaveWorkAsync(work, new StartTask(tasks[0]));
        await SaveWorkAsync(work, new StartTask(tasks[1]));
        var before = await SqlAsync(ReadinessState);
        await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work, new StartTask(tasks[2])));
        Assert.Equal(before, await SqlAsync(ReadinessState));
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM task WHERE status = 'InProgress';"));
    }

    [Theory]
    [InlineData(5, "20261210000200_WorkItemSchema")]
    [InlineData(6, "20261210000300_DependencyReadinessSchema")]
    [InlineData(7, "20261210000400_AcceptanceSchema")]
    public async Task UpgradeFromWorkItemSchemaPreservesDraftAndRequiresCurrentMilestoneAcceptance(
        long oldSchema, string migrationId)
    {
        Directory.CreateDirectory(directory);
        var options = new DbContextOptionsBuilder<WorkspaceDbContext>().UseSqlite(new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath, Pooling = false, ForeignKeys = true
        }.ToString()).Options;
        var milestone = Guid.NewGuid().ToString("D");
        var task = Guid.NewGuid();
        var taskId = task.ToString("D");
        await using (var legacy = new WorkspaceDbContext(options))
        {
            await legacy.Database.MigrateAsync(migrationId);
            await legacy.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO workspace(id,name,created_at) VALUES ({workspace.ToString("D")},'Legacy',0);
                INSERT INTO device(id,workspace_id,label,registered_at)
                VALUES ({device.ToString("D")},{workspace.ToString("D")},'Legacy device',0);
                INSERT INTO project(id,workspace_id,code,name,lifecycle,created_at,updated_at)
                VALUES ({project.ToString("D")},{workspace.ToString("D")},'LEGACY','Legacy','Draft',0,0);
                INSERT INTO work_node(id,project_id,kind,created_at)
                VALUES ({milestone},{project.ToString("D")},'Milestone',0),
                       ({taskId},{project.ToString("D")},'Task',0);
                INSERT INTO milestone(id,project_id,code,title,revision)
                VALUES ({milestone},{project.ToString("D")},'M1','Legacy milestone',2);
                INSERT INTO task(id,project_id,code,title,status,created_at,updated_at)
                VALUES ({taskId},{project.ToString("D")},'T1','Legacy draft','Backlog',0,0);
                """);
            if (oldSchema >= 6)
            {
                await legacy.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO acceptance(id,node_id,node_revision,accepted_at,actor,reason,command_id)
                    VALUES ({Guid.NewGuid().ToString("D")},{milestone},0,0,'Owner','Historical',{Guid.NewGuid().ToString("D")})
                    """);
            }
            if (oldSchema == 7)
            {
                var criterion = Guid.NewGuid().ToString("D");
                var criterionRevision = Guid.NewGuid().ToString("D");
                await legacy.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO criterion(id,node_id,code) VALUES ({criterion},{milestone},'AC1');
                    INSERT INTO criterion_revision(id,criterion_id,version,statement,created_at)
                    VALUES ({criterionRevision},{criterion},1,'Historic result',0);
                    INSERT INTO acceptance_result(id,acceptance_id,criterion_revision_id,result,attestation,evidence_refs,recorded_at)
                    SELECT {Guid.NewGuid().ToString("D")},id,{criterionRevision},'Attested','Historical proof','[]',0 FROM acceptance;
                    INSERT INTO acceptance_invalidation(id,acceptance_id,reason,invalidated_at,actor,command_id)
                    SELECT {Guid.NewGuid().ToString("D")},id,'Historic reopen',1,'Owner',{Guid.NewGuid().ToString("D")} FROM acceptance;
                    """);
            }
        }

        await using var provider = await OpenAsync(initializeSettings: false);
        var backup = Path.Combine(Assert.Single(Directory.GetDirectories(DatabasePath + ".backups")), "workspace.db");
        Assert.Equal(oldSchema, await SqlAsync("PRAGMA user_version;", backup));
        Assert.Equal("Legacy milestone", await SqlAsync("SELECT title FROM milestone;"));
        Assert.Equal(8L, await SqlAsync("PRAGMA user_version;"));
        Assert.Equal(oldSchema >= 6 ? 1L : 0L, await SqlAsync("SELECT count(*) FROM acceptance WHERE plan_revision_id IS NULL;"));
        if (oldSchema == 7)
        {
            Assert.Equal("Historical proof", await SqlAsync("SELECT attestation FROM acceptance_result;"));
            Assert.Equal("Historic reopen", await SqlAsync("SELECT reason FROM acceptance_invalidation;"));
            Assert.Equal(1L, await SqlAsync("""
                SELECT count(*) FROM pragma_foreign_key_list('acceptance') WHERE "table" = 'plan_revision'
                    AND "from" = 'plan_revision_id';
                """));
            var foreignKey = await Assert.ThrowsAsync<SqliteException>(() =>
                ExecuteScopeFixtureSqlAsync(provider, $"UPDATE acceptance SET plan_revision_id='{Guid.NewGuid():D}';"));
            Assert.Equal(787, foreignKey.SqliteExtendedErrorCode);
        }
        Assert.Equal("Legacy draft", await SqlAsync("SELECT title FROM task;"));
        var work = provider.GetRequiredService<WorkItemService>();
        await SaveWorkAsync(work, new UpdateTaskDraft(task, CompleteDraft));
        await SaveWorkAsync(work, new AddTaskCriterion(Guid.NewGuid(), task, "AC1", "Report opens with one entry."));
        var edge = Guid.NewGuid();
        await SaveWorkAsync(work, new AddDependency(edge, Guid.Parse(milestone), task));
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO acceptance(id,node_id,node_revision,accepted_at,actor,reason,command_id)
            VALUES ({Guid.NewGuid().ToString("D")},{milestone},1,0,'Owner','Stale fixture',{Guid.NewGuid().ToString("D")})
            """);
        var stale = await Assert.ThrowsAsync<TaskReadinessException>(() => SaveWorkAsync(work, new MarkTaskReady(task, true)));
        Assert.Equal(Guid.Parse(milestone), Assert.Single(stale.Readiness.UnsatisfiedPrerequisites));
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO acceptance(id,node_id,node_revision,accepted_at,actor,reason,command_id)
            VALUES ({Guid.NewGuid().ToString("D")},{milestone},2,1,'Owner','Current fixture',{Guid.NewGuid().ToString("D")})
            """);
        await SaveWorkAsync(work, new MarkTaskReady(task, true));
        await SaveWorkAsync(work, new RetireDependency(edge));
        Assert.Equal("Backlog", await SqlAsync("SELECT status FROM task;"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM dependency WHERE retired_at IS NULL;"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM pragma_foreign_key_check;"));
    }

    private static readonly TaskDraft CompleteDraft =
        new("Publish a report", "One local report", "Fixture", "Report", "Open the fixture", 30, 30);

    private const string ReadinessState = """
        SELECT json_array((SELECT revision FROM workspace), (SELECT count(*) FROM audit_event),
            (SELECT count(*) FROM command_receipt), (SELECT count(*) FROM dependency),
            (SELECT total(revision) FROM task));
        """;

    private async Task RegisterActiveProjectAsync(ServiceProvider provider)
    {
        var projects = provider.GetRequiredService<ProjectService>();
        await SaveAsync(projects, 0, new RegisterProject("T012", Details, [new("Goal", null)]));
        await SaveAsync(projects, 0, new ChangeProjectLifecycle(ProjectLifecycle.Active,
            new(OwnerConfirmed: true, GoalsConfirmed: true, HasNextOrPlanningAction: true)));
    }

    private async Task AddReadyInputsAsync(WorkItemService work, Guid id, string code)
    {
        await SaveWorkAsync(work, new AddTaskDraft(id, code, code, new(), CompleteDraft));
        await SaveWorkAsync(work, new AddTaskCriterion(Guid.NewGuid(), id, "AC1", "Report opens with one entry."));
    }

    private async Task<WriteReceipt> SaveWorkAsync(WorkItemService service, WorkItemChange change, Guid? projectId = null)
    {
        var revision = (long)(await SqlAsync("SELECT revision FROM workspace;"))!;
        return await service.SaveAsync(Guid.NewGuid(),
            new WorkItemWriteRequest(workspace, device, Guid.NewGuid(), projectId ?? project, revision, change));
    }

    private async Task<ServiceProvider> OpenAsync(bool initializeSettings = true, TimeProvider? clock = null)
    {
        var services = new ServiceCollection().AddWorkspacePersistence(DatabasePath);
        if (clock is not null)
        {
            services.AddSingleton(clock);
        }
        var provider = services.BuildServiceProvider();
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
