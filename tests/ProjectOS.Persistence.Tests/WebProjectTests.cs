using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests
{
    [Fact]
    public async Task WebCompletionRequiresVerifiedLeafAndOwnerAndReopensAtomically()
    {
        await using var source = await OpenAsync();
        await RegisterActiveProjectAsync(source);
        var work = source.GetRequiredService<WorkItemService>();
        var milestone = await AddScopeMilestoneAsync(work);
        var leaf = await AddScopeLeafAsync(work, milestone, "LEAF", 10);
        await StartAndSubmitAsync(work, leaf.TaskId);
        var evidence = Guid.NewGuid();
        await SaveWorkAsync(work, new RecordTaskEvidence(evidence, leaf.TaskId, "Inspection"));
        await SaveWorkAsync(work, new AcceptTask(leaf.TaskId, await NodeRevisionAsync("task", leaf.TaskId),
            "Verified", [new(await CurrentCriterionAsync(leaf.TaskId), AcceptanceOutcome.Pass, [evidence])]));
        var backup = Path.Combine(directory, "archive");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspace);
        var path = Path.Combine(WorkspaceDatabase.MigrateFixture(backup, workspace), "workspace.db");
        WorkspaceDatabase.PrepareWebCopy(path);
        await using var web = new ServiceCollection().AddWorkspacePersistence(path, webProjects: true).BuildServiceProvider();
        await web.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        var projects = web.GetRequiredService<ProjectService>();
        var current = (await projects.ReadAsync(workspace, project))!;
        var review = new ProjectLifecycleReview(GoalsConfirmed: true, RequiredMilestonesSatisfied: true);
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(projects, current.Revision,
            new ChangeProjectLifecycle(ProjectLifecycle.Completed, review)));
        await SaveAsync(projects, current.Revision,
            new ChangeProjectLifecycle(ProjectLifecycle.Completed, review with { OwnerConfirmed = true }));
        Assert.Equal(ProjectLifecycle.Completed, (await projects.ReadAsync(workspace, project))!.Lifecycle);
        await SaveAsync(projects, current.Revision + 1,
            new ChangeProjectLifecycle(ProjectLifecycle.Active, new(AffectedMilestonesReviewed: true, Reason: "Reopen")));
        Assert.Equal(ProjectLifecycle.Active, (await projects.ReadAsync(workspace, project))!.Lifecycle);
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM effective_task_acceptance", path));
        await SaveAsync(projects, current.Revision + 2, new TaskDecision(leaf.TaskId, "Reopen", true, "Recheck"));
        var reopened = Assert.Single((await ReadAsync(projects)).Leaves!);
        Assert.Equal("Review", reopened.State);
        Assert.Null(reopened.AcceptedAt);
        var history = await web.GetRequiredService<IProjectReader>().AcceptanceHistoryAsync(
            workspace, project, leaf.TaskId, default);
        Assert.Equal("Verified", Assert.Single(history, e => e.Action == "Legacy").Reason);
        Assert.Equal("Recheck", Assert.Single(history, e => e.Action == "Reopen").Reason);
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM effective_task_acceptance", path));
    }

    [Fact]
    public async Task WebProjectsUseV9AndPersistOnlyEligibleNextTask()
    {
        await using var source = await OpenAsync();
        await RegisterActiveProjectAsync(source);
        var work = source.GetRequiredService<WorkItemService>();
        var milestone = await AddScopeMilestoneAsync(work);
        var first = await AddScopeLeafAsync(work, milestone, "FIRST", 10);
        var next = await AddScopeLeafAsync(work, milestone, "NEXT", 20);
        await SaveWorkAsync(work, new AddDependency(Guid.NewGuid(), first.TaskId, next.TaskId));
        await StartAndSubmitAsync(work, first.TaskId);
        var backup = Path.Combine(directory, "archive");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspace);
        var path = Path.Combine(WorkspaceDatabase.MigrateFixture(backup, workspace), "workspace.db");
        WorkspaceDatabase.PrepareWebCopy(path);
        await using (var desktop = new ServiceCollection().AddWorkspacePersistence(path).BuildServiceProvider())
            await Assert.ThrowsAsync<UnsupportedWorkspaceSchemaException>(() =>
                desktop.GetRequiredService<IWorkspaceRecovery>().InitializeAsync());
        await using (var web = new ServiceCollection().AddWorkspacePersistence(path, webProjects: true).BuildServiceProvider())
        {
            await web.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
            var projects = web.GetRequiredService<ProjectService>();
            var current = (await projects.ReadAsync(workspace, project))!;
            var profile = new ProjectProfile("Scope", 1, "Repo", ScopeDue, next.TaskId, "Changed goal");
            Assert.Equal("FIRST", Assert.Single(current.Leaves!.Single(t => t.Id == next.TaskId).Dependencies));
            foreach (var invalid in new[] { first.TaskId, Guid.NewGuid() })
                await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(projects, current.Revision,
                    new EditProject(current.Details with { Profile = profile with { NextTaskId = invalid } })));
            await SaveAsync(projects, current.Revision, new EditProject(current.Details with { Profile = profile }));
            await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(projects, current.Revision,
                new EditProject(current.Details)));
            await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(projects, current.Revision + 1,
                new ChangeProjectLifecycle(ProjectLifecycle.Completed,
                    new(OwnerConfirmed: true, GoalsConfirmed: true, RequiredMilestonesSatisfied: true))));
        }
        await using var restarted = new ServiceCollection().AddWorkspacePersistence(path, webProjects: true).BuildServiceProvider();
        await restarted.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        var saved = (await restarted.GetRequiredService<ProjectService>().ReadAsync(workspace, project))!;
        Assert.Equal(next.TaskId, saved.Details.Profile!.NextTaskId);
        Assert.Equal("Changed goal", Assert.Single(saved.Goals).Details.Title);
        Assert.Equal(ProjectLifecycle.Active, saved.Lifecycle);
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation='EditProject'", path));
    }
}
