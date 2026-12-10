using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests
{
    private static readonly DateOnly ScopeDue = new(2026, 12, 22);

    [Fact]
    public async Task AddingScopeAndCancellingLeafPreserveOriginalWeightsAndPinnedDates()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var reader = provider.GetRequiredService<IScopePlanReader>();
        var milestone = await AddScopeMilestoneAsync(work);
        var a = await AddScopeLeafAsync(work, milestone, "A", 120);
        var b = await AddScopeLeafAsync(work, milestone, "B", 180);
        var c = await AddScopeLeafAsync(work, milestone, "C", 240);
        var d = await AddScopeLeafAsync(work, milestone, "D", 60);
        var b0 = Guid.NewGuid();
        var initial = ScopeInput(milestone, a, b, c, d);
        await SaveWorkAsync(work, new ApproveScopeRevision(b0, 0, PlanRevisionKind.Baseline, "Initial commitment", [initial], []));
        var heads = (await reader.GetHeadsAsync(workspace, project))!;
        Assert.Equal(b0, heads.OriginalBaselineId);
        Assert.Equal(b0, heads.SelectedBaselineId);
        Assert.NotEqual(b0, heads.CurrentPlanId);
        var frozen = Assert.Single((await reader.GetRevisionAsync(workspace, project, b0))!.Milestones);
        Assert.Equal(new DateTimeOffset(2026, 12, 22, 17, 0, 0, TimeSpan.Zero), frozen.DueExclusive);
        Assert.Equal(await CurrentCriterionAsync(milestone), Assert.Single(frozen.Spec.Criteria).Id);
        Assert.All(frozen.Leaves, leaf => Assert.True(Assert.Single(leaf.Spec.Criteria).Mandatory));

        await StartAndSubmitAsync(work, a.TaskId);
        await AcceptLeafAsync(work, a.TaskId);
        await StartAndSubmitAsync(work, b.TaskId);
        await AcceptLeafAsync(work, b.TaskId);
        Assert.Equal(heads.CurrentPlanId.ToString(), await SqlAsync("SELECT DISTINCT plan_revision_id FROM acceptance;"));

        var extra = await AddScopeLeafAsync(work, milestone, "E", 400);
        Assert.DoesNotContain(extra.TaskId, await work.ListScopeLeafIdsAsync(workspace, project));
        await SaveWorkAsync(work, new CancelTask(d.TaskId, "Reassess"));
        var current = Guid.NewGuid();
        var changed = ScopeInput(milestone, a, b, c, d, extra) with { DueDate = ScopeDue.AddDays(5) };
        await SaveWorkAsync(work, new ApproveScopeRevision(current, heads.Revision, PlanRevisionKind.Current,
            "Approved 400 minutes of scope and later due date", [changed], []));

        var originalDelivery = await reader.GetBaselineDeliveryAsync(workspace, project, b0, current);
        Assert.All(originalDelivery, leaf => Assert.Equal(BaselineMappingMode.Unchanged, leaf.Mode));
        Assert.Equal(600, originalDelivery.Sum(leaf => leaf.Weight));
        Assert.Equal(300, originalDelivery.Where(leaf => leaf.Earned == true).Sum(leaf => leaf.Weight));
        var live = Assert.Single((await reader.GetRevisionAsync(workspace, project, current))!.Milestones);
        Assert.Equal(1000, live.Leaves.Sum(leaf => leaf.Weight));
        Assert.Equal(300L, await SqlAsync($"""
            SELECT sum(l.weight) FROM plan_leaf l JOIN plan_milestone m ON m.id=l.plan_milestone_id
            WHERE m.plan_revision_id='{current:D}' AND EXISTS (SELECT 1 FROM plan_leaf_acceptance a WHERE a.leaf_id=l.id);
            """));
        Assert.Contains(live.Leaves, leaf => leaf.TaskId == d.TaskId);
        Assert.Contains(d.TaskId, await work.ListScopeLeafIdsAsync(workspace, project));
        Assert.Equal(ScopeDue, Assert.Single((await reader.GetRevisionAsync(workspace, project, b0))!.Milestones).DueDate);
        var immutableLeaf = await Assert.ThrowsAsync<SqliteException>(() =>
            ExecuteScopeFixtureSqlAsync(provider, $"UPDATE plan_leaf SET weight=999 WHERE id='{frozen.Leaves[0].Id:D}';"));
        Assert.Contains("An approved plan is immutable", immutableLeaf.Message);
        var immutableB0 = await Assert.ThrowsAsync<SqliteException>(() =>
            ExecuteScopeFixtureSqlAsync(provider, "UPDATE plan_head SET original_baseline_id=NULL;"));
        Assert.Contains("The original baseline is immutable", immutableB0.Message);

        var b1 = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(b1, 2, PlanRevisionKind.Baseline,
            "Select a second baseline", [changed], []));
        Assert.Equal(new PlanHeads(b0, b1, current, 3), await reader.GetHeadsAsync(workspace, project));
        Assert.Equal(1000, (await reader.GetBaselineDeliveryAsync(workspace, project, b1, current)).Sum(leaf => leaf.Weight));
        Assert.Equal(600, (await reader.GetBaselineDeliveryAsync(workspace, project, b0, current)).Sum(leaf => leaf.Weight));
        await AssertAcceptanceIntegrityAsync();
    }

    [Fact]
    public async Task SplitRequiresEveryReplacementAndUsesApprovedMembershipForMilestoneSignOff()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var reader = provider.GetRequiredService<IScopePlanReader>();
        var milestone = await AddScopeMilestoneAsync(work);
        var original = await AddScopeLeafAsync(work, milestone, "ORIGINAL", 100);
        var b0 = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(b0, 0, PlanRevisionKind.Baseline, "Initial commitment",
            [ScopeInput(milestone, original)], []));
        var originalId = Assert.Single(Assert.Single((await reader.GetRevisionAsync(workspace, project, b0))!.Milestones).Leaves).Id;
        var left = await AddScopeLeafAsync(work, milestone, "LEFT", 40);
        var right = await AddScopeLeafAsync(work, milestone, "RIGHT", 60);
        var optional = await AddScopeLeafAsync(work, milestone, "OPTIONAL", 10);
        optional = optional with { Required = false };
        var scope = ScopeInput(milestone, left, right, optional);
        var gap = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(gap, 1, PlanRevisionKind.Current, "Scope revised",
            [scope], []));
        var unknown = Assert.Single(await reader.GetBaselineDeliveryAsync(workspace, project, b0, gap));
        Assert.Equal(BaselineMappingMode.Unknown, unknown.Mode);
        Assert.Null(unknown.Earned);

        var split = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(split, 2, PlanRevisionKind.Current, "Owner confirmed split",
            [scope], [new(originalId, BaselineMappingMode.ReplacementAll, [left.TaskId, right.TaskId], "Together satisfy original AC")]));
        await StartAndSubmitAsync(work, left.TaskId);
        await AcceptLeafAsync(work, left.TaskId);
        Assert.False((await DeliveryAsync(split)).Earned);
        Assert.Equal(2, (await DeliveryAsync(split)).ReplacementLeafIds.Count);
        Assert.Equal(MilestoneAcceptanceState.Incomplete, await MilestoneStateAsync());

        await StartAndSubmitAsync(work, right.TaskId);
        await AcceptLeafAsync(work, right.TaskId);
        var delivery = await DeliveryAsync(split);
        Assert.True(delivery.Earned);
        Assert.Equal(100, delivery.Weight);
        Assert.Equal(MilestoneAcceptanceState.PendingAcceptance, await MilestoneStateAsync());
        var signOff = new AcceptMilestone(milestone, await NodeRevisionAsync("milestone", milestone),
            "Owner confirmed required scope", [Attested(await CurrentCriterionAsync(milestone))]);
        await SaveWorkAsync(work, signOff);
        Assert.Equal(MilestoneAcceptanceState.Accepted, await MilestoneStateAsync());
        Assert.Equal(split.ToString("D"), await SqlAsync($"SELECT plan_revision_id FROM acceptance WHERE node_id='{milestone:D}';"));

        var reschedule = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(reschedule, 3, PlanRevisionKind.Current, "Due date revised",
            [scope with { DueDate = ScopeDue.AddDays(1) }], []));
        Assert.Equal(MilestoneAcceptanceState.Accepted, await MilestoneStateAsync());
        Assert.True((await DeliveryAsync(reschedule)).Earned);
        await SaveWorkAsync(work, new ReopenTask(right.TaskId, "Replacement regression", 15));
        Assert.False((await DeliveryAsync(reschedule)).Earned);
        Assert.Equal(MilestoneAcceptanceState.ReviewRequired, await MilestoneStateAsync());
        await AssertAcceptanceIntegrityAsync();

        async Task<BaselineLeafDelivery> DeliveryAsync(Guid revision) =>
            Assert.Single(await reader.GetBaselineDeliveryAsync(workspace, project, b0, revision));
        Task<MilestoneAcceptanceState> MilestoneStateAsync() =>
            work.GetMilestoneAcceptanceStateAsync(workspace, project, milestone);
    }

    [Fact]
    public async Task RemovalOnlyKeepsOriginalAcceptanceEarnedBeforeRemoval()
    {
        var clock = new ScopeClock();
        await using var provider = await OpenAsync(clock: clock);
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var reader = provider.GetRequiredService<IScopePlanReader>();
        var milestone = await AddScopeMilestoneAsync(work);
        var early = await AddScopeLeafAsync(work, milestone, "EARLY", 30);
        var late = await AddScopeLeafAsync(work, milestone, "LATE", 70);
        var b0 = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(b0, 0, PlanRevisionKind.Baseline, "Initial",
            [ScopeInput(milestone, early, late)], []));
        var leaves = Assert.Single((await reader.GetRevisionAsync(workspace, project, b0))!.Milestones).Leaves;
        await StartAndSubmitAsync(work, early.TaskId);
        await AcceptLeafAsync(work, early.TaskId);
        await StartAndSubmitAsync(work, late.TaskId);

        var removed = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(removed, 1, PlanRevisionKind.Current, "Remove both tasks",
            [], leaves.Select(leaf => new BaselineMappingInput(leaf.Id, BaselineMappingMode.Removed, [], "No replacement")).ToArray()));
        await AcceptLeafAsync(work, late.TaskId);
        var next = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(next, 2, PlanRevisionKind.Current, "Still out of scope", [], []));
        var original = await reader.GetBaselineDeliveryAsync(workspace, project, b0, next);
        Assert.All(original, leaf => Assert.Equal(BaselineMappingMode.Removed, leaf.Mode));
        Assert.True(Assert.Single(original, leaf => leaf.Weight == 30).Earned);
        Assert.False(Assert.Single(original, leaf => leaf.Weight == 70).Earned);
        Assert.Empty(await work.ListScopeLeafIdsAsync(workspace, project));
        Assert.Equal(0L, await SqlAsync($"SELECT count(*) FROM acceptance WHERE node_id='{late.TaskId:D}' AND plan_revision_id IS NOT NULL;"));
        await AssertAcceptanceIntegrityAsync();
    }

    [Fact]
    public async Task IncompleteCurrentPlanCanBeApprovedAndStalePinnedCriteriaBlockSignOff()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var reader = provider.GetRequiredService<IScopePlanReader>();
        var milestone = await AddScopeMilestoneAsync(work);
        var leaf = await AddScopeLeafAsync(work, milestone, "A", 600);
        var input = ScopeInput(milestone, leaf with { Weight = null, PlannedCompletionDate = null }) with { DueDate = null };
        await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work, new ApproveScopeRevision(Guid.NewGuid(), 0,
            PlanRevisionKind.Baseline, "Incomplete baseline", [input], [])));
        var current = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(current, 0, PlanRevisionKind.Current, "Incomplete plan", [input], []));
        Assert.Equal(new PlanHeads(null, null, current, 1), await reader.GetHeadsAsync(workspace, project));
        var snapshot = Assert.Single((await reader.GetRevisionAsync(workspace, project, current))!.Milestones);
        Assert.Null(snapshot.DueExclusive);
        Assert.Null(Assert.Single(snapshot.Leaves).Weight);
        Assert.Null(Assert.Single(snapshot.Leaves).PlannedCompletionExclusive);
        var criterion = Assert.Single((await work.GetAcceptanceChecklistAsync(workspace, project, leaf.TaskId)).Criteria);
        await SaveWorkAsync(work, new ReviseCriterion(criterion.Id, "Revised deliverable check", true, "Clarified AC"));
        await StartAndSubmitAsync(work, leaf.TaskId);
        var stale = await Assert.ThrowsAsync<WorkItemWriteException>(() => AcceptLeafAsync(work, leaf.TaskId));
        Assert.Contains("checklist changed", stale.Message);
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM acceptance;"));
        var revised = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(revised, 1, PlanRevisionKind.Current, "Approved new AC", [input], []));
        await AcceptLeafAsync(work, leaf.TaskId);
        Assert.Equal(revised.ToString("D"), await SqlAsync("SELECT plan_revision_id FROM acceptance;"));
        Assert.Equal(criterion.RevisionId, Assert.Single(Assert.Single(snapshot.Leaves).Spec.Criteria).Id);
        await AssertAcceptanceIntegrityAsync();
    }

    [Fact]
    public async Task ScopeHeadSwapFailureRollsBackSnapshotsMappingsAuditAndReceipt()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var reader = provider.GetRequiredService<IScopePlanReader>();
        var milestone = await AddScopeMilestoneAsync(work);
        var a = await AddScopeLeafAsync(work, milestone, "A", 600);
        var scope = ScopeInput(milestone, a);
        var b0 = Guid.NewGuid();
        await SaveWorkAsync(work, new ApproveScopeRevision(b0, 0, PlanRevisionKind.Baseline, "Initial", [scope], []));
        var heads = await reader.GetHeadsAsync(workspace, project);
        var b0Leaf = Assert.Single(Assert.Single((await reader.GetRevisionAsync(workspace, project, b0))!.Milestones).Leaves);
        var next = new ApproveScopeRevision(Guid.NewGuid(), 1, PlanRevisionKind.Current, "Revise scope", [scope], []);
        var state = await SqlAsync(ScopeState);
        await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work, next with { ExpectedHeadRevision = 0 }));
        await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work, next with { Milestones = [scope, scope] }));
        await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work, next with
        {
            Mappings = [new(b0Leaf.Id, BaselineMappingMode.ReplacementAll, [Guid.NewGuid()], "Not in current plan")]
        }));
        Assert.Equal(state, await SqlAsync(ScopeState));

        await ExecuteScopeFixtureSqlAsync(provider, """
            CREATE TRIGGER fixture_stop_head_swap BEFORE UPDATE ON plan_head
            BEGIN SELECT RAISE(ABORT,'fixture before head swap'); END;
            """);
        var workspaceRevision = (long)(await SqlAsync("SELECT revision FROM workspace;"))!;
        var command = Guid.NewGuid();
        var request = new WorkItemWriteRequest(workspace, device, Guid.NewGuid(), project, workspaceRevision, next);
        var failure = await Assert.ThrowsAsync<SqliteException>(() => work.SaveAsync(command, request));
        Assert.Contains("fixture before head swap", failure.Message);
        Assert.Equal(state, await SqlAsync(ScopeState));
        Assert.Equal(heads, await reader.GetHeadsAsync(workspace, project));
        Assert.Null(await reader.GetRevisionAsync(workspace, project, next.Id));
        await ExecuteScopeFixtureSqlAsync(provider, "DROP TRIGGER fixture_stop_head_swap;");

        var committed = await work.SaveAsync(command, request);
        Assert.Equal(committed.Result.GetRawText(), (await work.SaveAsync(command, request)).Result.GetRawText());
        Assert.Equal(next.Id, (await reader.GetHeadsAsync(workspace, project))!.CurrentPlanId);
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation='ApproveScopeRevision';"));
        await AssertAcceptanceIntegrityAsync();
    }

    private const string ScopeState = """
        SELECT json_array((SELECT revision FROM workspace), (SELECT count(*) FROM plan_revision),
            (SELECT count(*) FROM plan_milestone), (SELECT count(*) FROM plan_leaf), (SELECT count(*) FROM baseline_mapping),
            (SELECT count(*) FROM baseline_mapping_member), (SELECT count(*) FROM acceptance_invalidation),
            (SELECT count(*) FROM audit_event), (SELECT count(*) FROM command_receipt));
        """;

    private async Task<Guid> AddScopeMilestoneAsync(WorkItemService work)
    {
        var milestone = Guid.NewGuid();
        await SaveWorkAsync(work, new AddMilestone(milestone, "M1", "Scope fixture", Deliverable: "Report"));
        await SaveWorkAsync(work, new AddMilestoneCriterion(Guid.NewGuid(), milestone, "AC1", "Report verified"));
        return milestone;
    }

    private async Task<PlanLeafInput> AddScopeLeafAsync(WorkItemService work, Guid milestone, string code, int weight)
    {
        var task = Guid.NewGuid();
        await SaveWorkAsync(work, new AddTaskDraft(task, code, code, new(milestone), CompleteDraft));
        await SaveWorkAsync(work, new AddTaskCriterion(Guid.NewGuid(), task, "AC1", "Deliverable verified"));
        return new(task, weight, ScopeDue.AddDays(-1));
    }

    private static PlanMilestoneInput ScopeInput(Guid milestone, params PlanLeafInput[] leaves) =>
        new(milestone, "Asia/Ho_Chi_Minh", PlanWeightMode.EffortMinutes, ScopeDue.AddDays(-7), ScopeDue, leaves);

    private static async Task ExecuteScopeFixtureSqlAsync(IServiceProvider provider, string sql)
    {
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<WorkspaceDbContext>();
        await db.Database.ExecuteSqlRawAsync(sql);
    }

    private sealed class ScopeClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 10, 8, 0, 0, TimeSpan.Zero);
    }
}
