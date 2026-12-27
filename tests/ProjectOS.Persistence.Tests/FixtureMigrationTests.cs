using System.Security.Cryptography;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests
{
    [Fact]
    public async Task MigratesPhaseAndLeavesWithoutChangingHistoryAndRetriesAfterRollback()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var milestone = await AddScopeMilestoneAsync(work);
        var phase = Guid.NewGuid();
        var parent = Guid.NewGuid();
        await SaveWorkAsync(work, new AddPhase(phase, milestone, "Phase"));
        await SaveWorkAsync(work, new AddTaskDraft(parent, "P", "Parent", new(milestone), new(), true));
        var child = Guid.NewGuid();
        await SaveWorkAsync(work, new AddTaskDraft(child, "C", "Child", new(milestone, phase, parent), CompleteDraft));
        await SaveWorkAsync(work, new AddTaskCriterion(Guid.NewGuid(), child, "AC1", "Verified"));
        var direct = await AddScopeLeafAsync(work, milestone, "D", 100);
        var b0 = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(b0, 0, PlanRevisionKind.Baseline, "Initial",
            [ScopeInput(milestone, direct, new(child, 50, ScopeDue.AddDays(-1)))], []));
        await StartAndSubmitAsync(work, child);
        var evidence = Guid.NewGuid();
        await SaveWorkAsync(work, new RecordTaskEvidence(evidence, child, "Inspection"));
        await SaveWorkAsync(work, new AcceptTask(child, await NodeRevisionAsync("task", child), "Verified",
            [new(await CurrentCriterionAsync(child), AcceptanceOutcome.Pass, [evidence])]));
        await StartAndSubmitAsync(work, direct.TaskId);
        await AcceptLeafAsync(work, direct.TaskId);
        var backup = Path.Combine(directory, "archive");
        var manifest = await provider.GetRequiredService<IWorkspaceRecovery>().BackupAsync(backup, workspace);
        var archive = Path.Combine(backup, "workspace.db");
        var output = WorkspaceDatabase.MigrateFixture(backup, workspace);
        Assert.Throws<InvalidDataException>(() => WorkspaceDatabase.MigrateFixture(backup, Guid.NewGuid()));
        var copy = Path.Combine(directory, "copy.db");
        File.Copy(archive, copy);
        Assert.Throws<IOException>(() => WorkspaceDatabase.ApplyFixtureMigration(copy, manifest.Sha256,
            () => throw new IOException("Interrupted before commit")));
        Assert.Equal(8L, await SqlAsync("PRAGMA user_version", copy));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM sqlite_schema WHERE name LIKE 'dp03_%'", copy));
        File.Copy(archive, copy, overwrite: true);
        WorkspaceDatabase.ApplyFixtureMigration(copy, manifest.Sha256);
        var mapping = Path.Combine(directory, "mapping.jsonl");
        var first = File.ReadAllText(mapping);
        Assert.Equal(first, File.ReadAllText(Path.Combine(output, "mapping.jsonl")));
        Assert.Contains(b0.ToString("D"), first);
        WorkspaceDatabase.ApplyFixtureMigration(copy, manifest.Sha256);
        Assert.Equal(first, File.ReadAllText(mapping));
        Assert.Equal(9L, await SqlAsync("PRAGMA user_version", copy));
        Assert.Equal(1L, await SqlAsync($"""
            SELECT count(*) FROM dp03_task t JOIN dp03_milestone m ON t.milestone_id=m.id
            JOIN dp03_phase p ON p.id=m.phase_id
            WHERE t.id='{child:D}' AND m.old_id='{milestone:D}' AND p.id='{phase:D}'
              AND t.state='Done' AND t.acceptance_id IS NOT NULL AND m.id<>m.old_id
            """, copy));
        Assert.Equal(1L, await SqlAsync($"""
            SELECT count(*) FROM dp03_task WHERE id='{direct.TaskId:D}' AND milestone_id='{milestone:D}'
                AND state='Review' AND reason='PendingEvidenceReview'
            """, copy));
        Assert.Equal(1L, await SqlAsync($"SELECT count(*) FROM dp03_task WHERE id='{parent:D}' AND reason='Container'", copy));
        Assert.Equal(150L, await SqlAsync($"""
            SELECT sum(l.weight) FROM plan_leaf l JOIN plan_milestone m ON m.id=l.plan_milestone_id
            WHERE m.plan_revision_id='{b0:D}'
            """, copy));
        foreach (var table in new[] { "acceptance", "acceptance_result", "audit_event", "plan_leaf",
            "plan_revision", "plan_head", "baseline_mapping", "baseline_mapping_member" })
        {
            var sql = $"SELECT group_concat(json_array(id)) FROM {table}";
            if (table is "plan_head" or "baseline_mapping_member") sql = $"SELECT count(*) FROM {table}";
            Assert.Equal(await SqlAsync(sql, archive), await SqlAsync(sql, copy));
        }
        Assert.Equal(manifest.Sha256, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(archive))));
    }
}
