using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests
{
    [Fact]
    public async Task ImportValidatesPreviewRollsBackAndRoundTrips()
    {
        await using var source = await OpenAsync();
        await RegisterActiveProjectAsync(source);
        var backup = Path.Combine(directory, "archive");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspace);
        var path = Path.Combine(WorkspaceDatabase.MigrateFixture(backup, workspace), "workspace.db");
        WorkspaceDatabase.PrepareWebCopy(path);
        await using var web = new ServiceCollection().AddWorkspacePersistence(path, webProjects: true).BuildServiceProvider();
        await web.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        var service = web.GetRequiredService<ProjectService>();
        var reader = web.GetRequiredService<IProjectReader>();
        var current = await ReadAsync(service);
        var milestone = Guid.NewGuid();
        var first = new TaskEntry(Guid.NewGuid(), "First", 0, milestone, "A", ScopeDue);
        var second = new TaskEntry(null, "Second", 1, milestone, "B", null, [first.Id!.Value]);
        var data = new RoadmapDocument(1, project, current.Revision, [new(null, "Phase", 0)],
            [new(milestone, "Milestone", 0, null)], [first, second]);
        Task<RoadmapPreview> Preview(string text) => reader.PreviewAsync(workspace, project, text, default);
        async Task Reject(RoadmapDocument invalid) =>
            await Assert.ThrowsAsync<ProjectWriteException>(() => Preview(invalid.Serialize()));
        await Reject(data with { ProjectId = Guid.NewGuid() });
        await Reject(data with { Tasks = [first, first] });
        await Reject(data with { Tasks = [first, second with { Code = " a " }] });
        await Reject(data with { Tasks = [first with { MilestoneId = Guid.NewGuid() }] });
        await Reject(data with { Tasks = [first with { Prerequisites = [first.Id.Value] }] });
        await Reject(data with { Phases = [new(project, "Other", 0)] });
        await Assert.ThrowsAsync<ProjectWriteException>(() => Preview(data.Serialize().Replace("\"code\"", "\"status\"")));
        var plan = await Preview("```json\n" + data.Serialize() + "\n```");
        Assert.Equal(4, plan.Changes.Length);
        Assert.Equal(2, plan.After.Single(g => g.Id == project).Total);
        var change = new ImportRoadmap(plan.Document, plan.Hash, "Initial", true, plan.Proof);
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, plan.Revision, change with { Confirmed = false }));
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, plan.Revision, change with { Proof = null }));
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, plan.Revision, change with { Hash = "invalid" }));
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, plan.Revision, change with { Reason = " " }));
        await using var db = new SqliteConnection($"Data Source={path};Pooling=False");
        await db.OpenAsync();
        await using var command = db.CreateCommand();
        command.CommandText = """
            CREATE TRIGGER fail_import BEFORE INSERT ON dp05_node WHEN NEW.code='B'
            BEGIN SELECT RAISE(ABORT,'injected failure'); END;
            """;
        await command.ExecuteNonQueryAsync();
        await Assert.ThrowsAsync<SqliteException>(() => SaveAsync(service, plan.Revision, change));
        Assert.Equal(current.Revision, (await ReadAsync(service)).Revision);
        Assert.Empty((await ReadAsync(service)).Roadmap!);
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation='ImportRoadmap'", path));
        command.CommandText = "DROP TRIGGER fail_import";
        await command.ExecuteNonQueryAsync();
        var request = Request(plan.Revision, change);
        var commandId = Guid.NewGuid();
        await service.SaveAsync(commandId, request);
        await service.SaveAsync(commandId, request);
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, plan.Revision, change));
        var exported = RoadmapDocument.Export(await ReadAsync(service));
        Assert.Equal(plan.Revision + 1, exported.BaseRevision);
        Assert.Empty((await Preview(exported.Serialize())).Changes);
        Assert.Equal(plan.Changes.Select(c => c.After.Id), exported.Nodes().Select(n => n.Id));
        Assert.Single((await Preview((exported with { Tasks = [first] }).Serialize())).CancellationProposals);
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation='ImportRoadmap'", path));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM dp05_dependency", path));
    }
}
