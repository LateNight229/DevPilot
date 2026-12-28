using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests
{
    [Fact]
    public async Task CollectorRequiresOwnerEvidenceForAcceptanceAndIsIdempotent()
    {
        await using var source = await OpenAsync(clock: new ScopeClock());
        await RegisterActiveProjectAsync(source);
        var work = source.GetRequiredService<WorkItemService>();
        var milestone = await AddScopeMilestoneAsync(work);
        var leaf = await AddScopeLeafAsync(work, milestone, "CARD", 10);
        var backup = Path.Combine(directory, "archive");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspace);
        var path = Path.Combine(WorkspaceDatabase.MigrateFixture(backup, workspace), "workspace.db");
        WorkspaceDatabase.PrepareWebCopy(path);
        await using var web = new ServiceCollection().AddWorkspacePersistence(path, webProjects: true).BuildServiceProvider();
        await web.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        var service = web.GetRequiredService<ProjectService>();
        var reader = web.GetRequiredService<IProjectReader>();
        var current = await ReadAsync(service);
        var profile = current.Details.Profile! with { RepoPath = directory, NextTaskId = leaf.TaskId };
        await SaveAsync(service, current.Revision, new EditProject(current.Details with { Profile = profile }));
        current = await ReadAsync(service);
        await Assert.ThrowsAsync<ProjectWriteException>(() =>
            SaveAsync(service, current.Revision, new ConfigureSource("../other.json", true, true)));
        await SaveAsync(service, current.Revision, new ConfigureSource("updates.jsonl", true, true));
        var configured = Assert.Single(await reader.SourcesAsync(workspace, null, default));
        var time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - 1000;
        SourceEvent Event(string key, string state, int seconds) =>
            new(key, key + state, "line", project, leaf.TaskId, null, state, time + seconds, "Codex", null, null);
        var start = Event("a", "In Progress", 1);
        var batch = new CollectSnapshot(configured.Id, null, "hash", ".jsonl/1", 50, 1, null, null,
        [
            start, start, Event("a", "Done", 2), Event("b", "Review", 0),
            Event("c", "Done", 3), Event("d", "Cancelled", 4),
            Event("e", "Review", 5) with { ProjectId = Guid.NewGuid() },
            Event("f", "Review", 6) with { TaskId = null, Code = "CARD", At = null },
            Event("g", "Blocked", 7), Event("h", "Unblocked", 8),
            Event("i", "Review", 9) with { TaskId = null, Code = "CARD" },
            Event("j", "In Progress", 10)
        ]);
        var command = Guid.NewGuid();
        var request = Request(configured.Revision, batch);
        await service.SaveAsync(command, request);
        await service.SaveAsync(command, request);
        current = await ReadAsync(service);
        Assert.Equal("Review", Assert.Single(current.Leaves!).State);
        var inbox = web.GetRequiredService<IReminderService>();
        var first = await inbox.ScanAsync(workspace, default, new ReminderSettings(5, 4, 3));
        var review = Assert.Single(first.Items, r => r.Rule == "Review");
        Assert.Equal(leaf.TaskId, review.TaskId);
        var read = await inbox.ScanAsync(workspace, default, markRead: review.Id);
        Assert.NotNull(Assert.Single(read.Items, r => r.Id == review.Id).ReadAt);
        var replay = await inbox.ScanAsync(workspace, default);
        Assert.Equal(read.Settings, replay.Settings);
        Assert.Equal(read.Items, replay.Items);
        Assert.Null(current.Details.Profile!.NextTaskId);
        Assert.Equal(0, current.Progress!.Single(g => g.Id == project).Accepted);
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM dp07_acceptance", path));
        var observations = await reader.ObservationsAsync(workspace, project, default);
        Assert.Equal(11, observations.Length);
        Assert.Equal(4, observations.Count(o => o.Result == "Applied"));
        Assert.Equal(2, observations.Count(o => o.Result == "Conflict"));
        Assert.Equal(2, observations.Count(o => o.Result == "Protected"));
        Assert.Single(observations, o => o.Result == "Stale");
        Assert.Single(observations, o => o.Result == "Mapping");
        Assert.Single(observations, o => o.Result == "Observed");
        Assert.Equal(4, (await reader.ActivityAsync(workspace, project, default)).Count(e => e.Actor == "Collector"));
        Assert.Empty(await reader.ObservationsAsync(Guid.NewGuid(), project, default));
        var evidence = Assert.Single(await reader.WorkEvidenceAsync(workspace, project, default));
        Assert.Equal(leaf.TaskId, evidence.TaskId);
        Assert.Equal(time + 10, evidence.EventAt);
        Assert.Equal("Conflict", evidence.Result);
        Assert.Null(evidence.StartedAt);
        Assert.True(evidence.Available);
        Assert.Empty(await reader.WorkEvidenceAsync(Guid.NewGuid(), project, default));
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, current.Revision, batch));
        var confirmed = Event("owner", "Done", 12) with { OwnerConfirmed = true, EvidenceRef = "review-report" };
        var approval = batch with { PreviousHash = batch.Hash, Hash = "approval", Events = [confirmed, confirmed] };
        await SaveAsync(service, current.Revision, approval);
        current = await ReadAsync(service);
        Assert.Equal("Done", Assert.Single(current.Leaves!).State);
        var accepted = Assert.Single(await reader.AcceptanceHistoryAsync(workspace, project, leaf.TaskId, default));
        Assert.Equal("Accept", accepted.Action);
        Assert.Equal("review-report", accepted.EvidenceRef);
        await SaveAsync(service, current.Revision, new ConfigureSource("updates.jsonl", false, false));
        Assert.Empty(await reader.SourcesAsync(workspace, null, default));
        Assert.False(Assert.Single(await reader.WorkEvidenceAsync(workspace, project, default)).Available);
    }
}
