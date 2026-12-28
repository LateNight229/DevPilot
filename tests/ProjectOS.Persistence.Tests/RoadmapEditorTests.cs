using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests
{
    [Fact]
    public async Task RoadmapRejectsInvalidPlacementDuplicateIdentityCyclesAndStaleRevision()
    {
        await using var source = await OpenAsync();
        await RegisterActiveProjectAsync(source);
        var backup = Path.Combine(directory, "archive");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspace);
        var path = Path.Combine(WorkspaceDatabase.MigrateFixture(backup, workspace), "workspace.db");
        WorkspaceDatabase.PrepareWebCopy(path);
        await using var web = new ServiceCollection().AddWorkspacePersistence(path, webProjects: true).BuildServiceProvider();
        await web.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        var projects = web.GetRequiredService<ProjectService>();
        var revision = (await ReadAsync(projects)).Revision;
        var phase = new RoadmapNode(Guid.NewGuid(), "Phase", null, "Design", 1, null, null, []);
        var milestone = new RoadmapNode(Guid.NewGuid(), "Milestone", phase.Id, "Initial", 0, null, null, []);
        var a = new RoadmapNode(Guid.NewGuid(), "Task", milestone.Id, "First", 0, "A", ScopeDue, []);
        var b = a with { Id = Guid.NewGuid(), Code = "B", Prerequisites = [a.Id] };
        var c = a with { Id = Guid.NewGuid(), Code = "C", Prerequisites = [b.Id] };
        var reader = web.GetRequiredService<IProjectReader>();
        async Task<SaveRoadmapNode> Approval(RoadmapNode node, bool create)
        {
            var change = new SaveRoadmapNode(node, create);
            var preview = await reader.PreviewNodeAsync(workspace, project, revision, change, default);
            return change with { Hash = preview.Hash, Proof = preview.Proof, Confirmed = true, Reason = "Scope" };
        }
        var first = await Approval(phase, true);
        foreach (var invalid in new[] { first with { Confirmed = false }, first with { Proof = null },
            first with { Reason = " " }, first with { Node = phase with { Title = "Changed" } } })
            await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(projects, revision, invalid));
        foreach (var node in new[] { phase, milestone, a, b, c })
        {
            await SaveAsync(projects, revision, await Approval(node, true));
            revision++;
        }

        async Task Reject(RoadmapNode node, bool create = true) =>
            await Assert.ThrowsAsync<ProjectWriteException>(() => Approval(node, create));
        await Reject(phase);
        await Reject(phase with { Id = Guid.Empty });
        await Reject(phase with { Id = Guid.NewGuid(), ParentId = milestone.Id });
        await Reject(milestone with { ParentId = a.Id }, false);
        await Reject(a with { ParentId = phase.Id }, false);
        await Reject(a with { ParentId = null }, false);
        await Reject(a with { Code = " b " }, false);
        await Reject(a with { Prerequisites = [a.Id] }, false);
        await Reject(a with { Prerequisites = [c.Id] }, false);
        await Reject(a with { Prerequisites = [Guid.NewGuid()] }, false);
        await Reject(b with { Prerequisites = [a.Id, a.Id] }, false);
        var current = await ReadAsync(projects);
        Assert.Equal(revision, current.Revision);
        Assert.Equal(5, current.Roadmap!.Length);
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM dp05_dependency", path));
        Assert.Equal(5L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation='SaveRoadmapNode'", path));
        var proposals = await Task.WhenAll(new[] { "One", "Two" }.Select(title => Approval(phase with { Title = title }, false)));
        var competing = proposals.Select(async proposal =>
        {
            try
            {
                await SaveAsync(projects, revision, proposal);
                return true;
            }
            catch (ProjectWriteException) { return false; }
        });
        Assert.Single(await Task.WhenAll(competing), success => success);
        Assert.Equal(revision + 1, (await ReadAsync(projects)).Revision);
        Assert.Equal(6L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation='SaveRoadmapNode'", path));
    }
}
