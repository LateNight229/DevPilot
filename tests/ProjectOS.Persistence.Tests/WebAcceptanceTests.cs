using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests
{
    [Fact]
    public async Task ActivityNotesAreScopedIdempotentAndAtomicWithReceipt()
    {
        await using var source = await OpenAsync();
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
        var note = new AddActivityNote(leaf.TaskId, " Check evidence ");
        var request = Request(current.Revision, note);
        var commandId = Guid.NewGuid();
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, current.Revision, note with { TaskId = Guid.NewGuid() }));
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, current.Revision, note with { Text = " " }));
        await using var db = new SqliteConnection($"Data Source={path};Pooling=False");
        await db.OpenAsync();
        await using var command = db.CreateCommand();
        command.CommandText = """
            CREATE TRIGGER fail_note BEFORE INSERT ON command_receipt
            BEGIN SELECT RAISE(ABORT,'receipt failure'); END;
            """;
        await command.ExecuteNonQueryAsync();
        var failure = await Assert.ThrowsAsync<Microsoft.EntityFrameworkCore.DbUpdateException>(() => service.SaveAsync(commandId, request));
        Assert.Contains("receipt failure", Assert.IsType<SqliteException>(failure.InnerException).Message);
        Assert.Equal(current.Revision, (await ReadAsync(service)).Revision);
        Assert.DoesNotContain(await reader.ActivityAsync(workspace, project, default), e => e.Operation == "AddActivityNote");
        command.CommandText = "DROP TRIGGER fail_note";
        await command.ExecuteNonQueryAsync();
        await service.SaveAsync(commandId, request);
        await service.SaveAsync(commandId, request);
        var saved = await ReadAsync(service);
        Assert.Equal(current.Revision + 1, saved.Revision);
        Assert.Equal(current.Progress!, saved.Progress!);
        var activity = await reader.ActivityAsync(workspace, project, default);
        var entry = Assert.Single(activity, e => e.Operation == "AddActivityNote");
        Assert.Equal(leaf.TaskId, entry.TaskId);
        Assert.Equal("Check evidence", entry.Reason);
        Assert.Equal("Owner", entry.Actor);
        Assert.Empty(await reader.ActivityAsync(Guid.NewGuid(), project, default));
        Assert.Empty(await reader.ActivityAsync(workspace, Guid.NewGuid(), default));
        await SaveAsync(service, saved.Revision, new TaskDecision(leaf.TaskId, "Start", true, "Begin"));
        var started = (await reader.ActivityAsync(workspace, project, default))[0];
        Assert.Equal(("To Do", "In Progress"), (started.BeforeState, started.AfterState));
    }

    [Fact]
    public async Task KanbanRequiresValidTransitionsAndOwnerEvidenceAcrossRestart()
    {
        await using var source = await OpenAsync();
        await RegisterActiveProjectAsync(source);
        var work = source.GetRequiredService<WorkItemService>();
        var milestone = await AddScopeMilestoneAsync(work);
        var leaf = await AddScopeLeafAsync(work, milestone, "CARD", 10);
        var backup = Path.Combine(directory, "archive");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspace);
        var path = Path.Combine(WorkspaceDatabase.MigrateFixture(backup, workspace), "workspace.db");
        WorkspaceDatabase.PrepareWebCopy(path);
        await using var web = new ServiceCollection().AddWorkspacePersistence(path, webProjects: true).BuildServiceProvider();
        var recovery = web.GetRequiredService<IWorkspaceRecovery>();
        await recovery.InitializeAsync();
        var service = web.GetRequiredService<ProjectService>();
        var current = await ReadAsync(service);
        TaskDecision Decision(string action) => new(leaf.TaskId, action, true, "Reason");
        async Task Reject(string action) =>
            await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, current.Revision, Decision(action)));
        async Task Move(string action, string state, string? blocker = null)
        {
            await SaveAsync(service, current.Revision, Decision(action));
            current = await ReadAsync(service);
            var card = Assert.Single(current.Leaves!);
            Assert.Equal(state, card.State);
            Assert.Equal(blocker, card.Blocker);
            Assert.Null(card.AcceptedAt);
            Assert.All(current.Progress!, group => Assert.Equal(0, group.Accepted));
        }

        await Reject("Done");
        await Reject("Submit");
        await Reject("Accept");
        await Move("Start", "In Progress");
        await Reject("Start");
        await Move("Block", "In Progress", "Reason");
        await Reject("Submit");
        await recovery.InitializeAsync();
        Assert.Equal("Reason", Assert.Single((await ReadAsync(service)).Leaves!).Blocker);
        await Move("Unblock", "In Progress");
        await Move("Submit", "Review");
        await Move("Return", "In Progress");
        await Move("Submit", "Review");
        await Move("Block", "Review", "Reason");
        var accept = Decision("Accept") with { EvidenceRef = "report/1" };
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, current.Revision, accept));
        await Move("Unblock", "Review");
        await Reject("Accept");
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, current.Revision, accept with { Confirmed = false }));
        await SaveAsync(service, current.Revision, accept);
        current = await ReadAsync(service);
        Assert.Equal("Done", Assert.Single(current.Leaves!).State);
        Assert.Equal(1, current.Progress!.Single(g => g.Id == project).Accepted);
        await Reject("Return");
        await Reject("Block");
        await Move("Reopen", "Review");
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM dp07_acceptance WHERE invalidated_at IS NULL", path));
    }

    [Fact]
    public async Task OwnerDecisionTracksContentScopeAndRollsBackWithReceipt()
    {
        await using var source = await OpenAsync();
        await RegisterActiveProjectAsync(source);
        var work = source.GetRequiredService<WorkItemService>();
        var milestone = await AddScopeMilestoneAsync(work);
        var leaf = await AddScopeLeafAsync(work, milestone, "LEAF", 10);
        await StartAndSubmitAsync(work, leaf.TaskId);
        var backup = Path.Combine(directory, "archive");
        await source.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspace);
        var path = Path.Combine(WorkspaceDatabase.MigrateFixture(backup, workspace), "workspace.db");
        WorkspaceDatabase.PrepareWebCopy(path);
        await using var web = new ServiceCollection().AddWorkspacePersistence(path, webProjects: true).BuildServiceProvider();
        await web.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        var service = web.GetRequiredService<ProjectService>();
        var reader = web.GetRequiredService<IProjectReader>();
        var current = await ReadAsync(service);
        var accept = new TaskDecision(leaf.TaskId, "Accept", true, "Verified", "report/1");
        var reopen = new TaskDecision(leaf.TaskId, "Reopen", true, "Correction");
        async Task Reject(TaskDecision decision) =>
            await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, current.Revision, decision));
        await Reject(accept with { Confirmed = false });
        await Reject(accept with { Reason = " " });
        await Reject(accept with { EvidenceRef = " " });
        await Reject(accept with { TaskId = Guid.NewGuid() });
        await Reject(reopen);
        await using var db = new SqliteConnection($"Data Source={path};Pooling=False");
        await db.OpenAsync();
        await using var command = db.CreateCommand();
        command.CommandText = """
            CREATE TRIGGER fail_scope BEFORE INSERT ON dp07_scope
            BEGIN SELECT RAISE(ABORT,'scope failure'); END;
            """;
        await command.ExecuteNonQueryAsync();
        var receipts = await SqlAsync("SELECT count(*) FROM command_receipt", path);
        var request = Request(current.Revision, accept);
        var id = Guid.NewGuid();
        await Assert.ThrowsAsync<SqliteException>(() => service.SaveAsync(id, request));
        Assert.Equal(receipts, await SqlAsync("SELECT count(*) FROM command_receipt", path));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM dp07_acceptance", path));
        Assert.Equal(current.Revision, (await ReadAsync(service)).Revision);
        Assert.Equal("Review", Assert.Single((await ReadAsync(service)).Leaves!).State);
        command.CommandText = "DROP TRIGGER fail_scope";
        await command.ExecuteNonQueryAsync();
        await service.SaveAsync(id, request);
        await service.SaveAsync(id, request);
        current = await ReadAsync(service);
        Assert.Equal("Done", Assert.Single(current.Leaves!).State);
        Assert.NotNull(current.Leaves![0].AcceptedAt);
        await Reject(accept);
        await Assert.ThrowsAsync<ProjectWriteException>(() => SaveAsync(service, current.Revision - 1, reopen));
        var second = new RoadmapNode(Guid.NewGuid(), "Milestone", null, "Second", 1, null, null, []);
        async Task SaveNode(RoadmapNode node, bool create)
        {
            var edit = new SaveRoadmapNode(node, create);
            var preview = await reader.PreviewNodeAsync(workspace, project, current.Revision, edit, default);
            await SaveAsync(service, current.Revision, edit with
                { Hash = preview.Hash, Proof = preview.Proof, Confirmed = true, Reason = "Editor" });
        }
        await SaveNode(second, true);
        current = await ReadAsync(service);
        async Task Import(TaskEntry task, bool invalidates)
        {
            var data = RoadmapDocument.Export(current) with { Tasks = [task] };
            var preview = await reader.PreviewAsync(workspace, project, data.Serialize(), default);
            Assert.Equal(invalidates, Assert.Single(preview.Changes).InvalidatesAcceptance);
            Assert.Equal(invalidates ? 0 : 1, preview.After.Single(g => g.Id == project).Accepted);
            await SaveAsync(service, current.Revision, new ImportRoadmap(preview.Document, preview.Hash, "Scope", true, preview.Proof));
            current = await ReadAsync(service);
        }
        await Import(Assert.Single(RoadmapDocument.Export(current).Tasks) with { MilestoneId = second.Id }, false);
        Assert.Equal("Done", Assert.Single(current.Leaves!).State);
        Assert.Equal(1, current.Progress!.Single(g => g.Id == second.Id).Accepted);
        Assert.Equal(0, current.Progress!.Single(g => g.Id == milestone).Total);
        await Import(Assert.Single(RoadmapDocument.Export(current).Tasks) with { Title = "Revised" }, true);
        Assert.Equal("Review", Assert.Single(current.Leaves!).State);
        Assert.Equal(1, current.Leaves![0].ContentRevision);
        Assert.Null(current.Leaves[0].AcceptedAt);
        await SaveAsync(service, current.Revision, accept);
        current = await ReadAsync(service);
        await SaveAsync(service, current.Revision, reopen);
        current = await ReadAsync(service);
        Assert.Equal("Review", Assert.Single(current.Leaves!).State);
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM dp07_acceptance WHERE invalidated_at IS NOT NULL", path));
        var cancel = new TaskDecision(leaf.TaskId, "Cancel", true, "Out of scope");
        await Reject(cancel);
        await Reject(cancel with { PreviewHash = "forged" });
        var preview = await reader.PreviewScopeAsync(workspace, project, leaf.TaskId, "Cancel", default);
        await SaveAsync(service, current.Revision, cancel with { PreviewHash = preview.Hash });
        current = await ReadAsync(service);
        Assert.Empty(current.Leaves!);
        Assert.All(current.Progress!, group => Assert.Equal((0, 0), (group.Accepted, group.Total)));
        var restore = await reader.PreviewScopeAsync(workspace, project, leaf.TaskId, "Restore", default);
        await Reject(cancel with { Action = "Restore", PreviewHash = preview.Hash });
        await SaveAsync(service, current.Revision, cancel with { Action = "Restore", PreviewHash = restore.Hash });
        Assert.Equal("To Do", Assert.Single((await ReadAsync(service)).Leaves!).State);
        var history = await reader.ScopeHistoryAsync(workspace, project, default);
        Assert.Equal(8, history.Length);
        var events = await reader.AcceptanceHistoryAsync(workspace, project, leaf.TaskId, default);
        Assert.Equal(6, events.Length);
        Assert.Equal(2, events.Count(e => e.Action == "Accept" && e.EvidenceRef == "report/1"));
        Assert.Equal("Scope", Assert.Single(events, e => e.Action == "Invalidate").Reason);
        Assert.Empty(await reader.AcceptanceHistoryAsync(Guid.NewGuid(), project, leaf.TaskId, default));
        Assert.Equal(1, history[0].After.Single(g => g.Id == project).Accepted);
        Assert.Equal(0, history[^2].After.Single(g => g.Id == project).Total);
        Assert.Equal(1, history[^1].After.Single(g => g.Id == project).Total);
        Assert.Equal(history[^2].Id, history[^1].ParentId);
        Assert.Equal(device, history[^1].ApprovedBy);
        Assert.Null(await SqlAsync("PRAGMA foreign_key_check", path));
        var waiting = new RoadmapNode(Guid.NewGuid(), "Task", second.Id, "Waiting", 0, "WAIT", null, []);
        current = await ReadAsync(service);
        await SaveNode(waiting, true);
        current = await ReadAsync(service);
        var revised = current.Roadmap!.Single(n => n.Id == leaf.TaskId) with { Prerequisites = [waiting.Id] };
        await SaveNode(revised, false);
        current = await ReadAsync(service);
        await Reject(accept);
        command.CommandText = "UPDATE dp07_task SET state='Review' WHERE task_id=$task";
        command.Parameters.AddWithValue("$task", leaf.TaskId.ToString("D"));
        await command.ExecuteNonQueryAsync();
        current = await ReadAsync(service);
        Assert.Equal("WAIT", Assert.Single(current.Leaves!.Single(t => t.Id == leaf.TaskId).Dependencies));
        await Reject(accept);

        var phase = Guid.NewGuid();
        var document = RoadmapDocument.Export(current);
        var extra = Enumerable.Range(1, 3).Select(i => new TaskEntry(Guid.NewGuid(), $"Task {i}", i, second.Id, $"T{i}")).ToArray();
        document = document with
        {
            Phases = [new(phase, "Phase", 0)],
            Milestones = document.Milestones.Select(m => m.Id == second.Id ? m with { PhaseId = phase } : m).ToArray(),
            Tasks = [.. document.Tasks, .. extra]
        };
        var plan = await reader.PreviewAsync(workspace, project, document.Serialize(), default);
        await SaveAsync(service, current.Revision, new ImportRoadmap(plan.Document, plan.Hash, "Scope", true, plan.Proof));
        foreach (var task in extra.Take(2))
        {
            command.Parameters["$task"].Value = task.Id!.Value.ToString("D");
            command.CommandText = "INSERT INTO dp07_task(task_id,content_revision,state) VALUES ($task,0,'Review')";
            await command.ExecuteNonQueryAsync();
            current = await ReadAsync(service);
            await SaveAsync(service, current.Revision, accept with { TaskId = task.Id.Value });
        }

        async Task Check(int done, int total)
        {
            current = await ReadAsync(service);
            var recorded = (await reader.ScopeHistoryAsync(workspace, project, default))[^1].After;
            Assert.Equal(recorded, current.Progress!);
            foreach (var id in new[] { project, phase, second.Id })
            {
                var group = current.Progress!.Single(g => g.Id == id);
                Assert.Equal((done, total), (group.Accepted, group.Total));
            }
        }
        await Check(2, 5);
        var removed = extra[2].Id!.Value;
        foreach (var action in new[] { "Cancel", "Restore" })
        {
            var scope = await reader.PreviewScopeAsync(workspace, project, removed, action, default);
            await SaveAsync(service, current.Revision, cancel with { TaskId = removed, Action = action, PreviewHash = scope.Hash });
            await Check(action == "Cancel" ? 2 : 1, action == "Cancel" ? 4 : 5);
            if (action == "Cancel")
            {
                await SaveAsync(service, current.Revision, reopen with { TaskId = extra[0].Id!.Value });
                await Check(1, 4);
            }
        }
    }
}
