using System.Diagnostics;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed partial class ProjectStoreTests
{
    [Fact]
    public async Task TaskSignOffRequiresCurrentCriteriaAndEvidenceAndRollsBackOnFailure()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var task = Guid.NewGuid();
        var criterion = Guid.NewGuid();
        await SaveWorkAsync(work, new AddTaskDraft(task, "A", "A", new(), CompleteDraft));
        await SaveWorkAsync(work, new AddTaskCriterion(criterion, task, "AC1", "Initial"));
        var old = await CurrentCriterionAsync(task);
        await SaveWorkAsync(work, new ReviseCriterion(criterion, "Current", true, "Clarified requirement"));
        var current = await CurrentCriterionAsync(task);
        await StartAndSubmitAsync(work, task);
        var revision = await NodeRevisionAsync("task", task);
        var before = await SqlAsync(AcceptanceState);
        await Assert.ThrowsAsync<WorkItemWriteException>(() =>
            SaveWorkAsync(work, new AcceptTask(task, revision, "Review", [Attested(old)])));
        await Assert.ThrowsAsync<WorkItemWriteException>(() =>
            SaveWorkAsync(work, new AcceptTask(task, revision, "Review", [new(current, AcceptanceOutcome.Fail, [])])));
        await Assert.ThrowsAsync<WorkItemWriteException>(() =>
            SaveWorkAsync(work, new AcceptTask(task, revision, "Review", [new(current, AcceptanceOutcome.Pass, [Guid.NewGuid()])])));
        Assert.Equal(before, await SqlAsync(AcceptanceState));
        Assert.Equal("InReview", await SqlAsync("SELECT status FROM task;"));

        await SaveWorkAsync(work, new ReturnTaskForRework(task, "Correct failed check"));
        Assert.Equal("InProgress", await SqlAsync("SELECT status FROM task;"));
        await SaveWorkAsync(work, new SubmitTaskReview(task, "Correction ready"));
        revision = await NodeRevisionAsync("task", task);
        var evidence = Guid.NewGuid();
        await SaveWorkAsync(work, new RecordTaskEvidence(evidence, task, "local inspection"));
        before = await SqlAsync(AcceptanceState);
        await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work, new AcceptTask(task, revision,
            "Review with stale evidence", [new(current, AcceptanceOutcome.Pass, [evidence, Guid.NewGuid()])])));
        Assert.Equal(before, await SqlAsync(AcceptanceState));
        Assert.Equal("Unverified", await SqlAsync("SELECT verification_state FROM evidence;"));
        var request = new WorkItemWriteRequest(workspace, device, Guid.NewGuid(), project,
            (long)(await SqlAsync("SELECT revision FROM workspace;"))!,
            new AcceptTask(task, revision, "Inspected evidence", [new(current, AcceptanceOutcome.Pass, [evidence])]));
        var command = Guid.NewGuid();
        var result = await work.SaveAsync(command, request);
        var replay = await work.SaveAsync(command, request);
        Assert.Equal(result.Result.GetRawText(), replay.Result.GetRawText());
        Assert.Equal(result.CommittedAt, replay.CommittedAt);
        Assert.Equal("Done:0", await SqlAsync("SELECT status || ':' || remaining_minutes FROM task;"));
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM criterion_revision;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM acceptance_result;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM audit_event WHERE operation = 'AcceptTask';"));
        Assert.Equal("Verified", await SqlAsync("SELECT verification_state FROM evidence;"));
        await AssertAcceptanceIntegrityAsync();
    }

    [Fact]
    public async Task MilestoneRemainsPendingUntilOwnerSignsOffAndReopenKeepsHistory()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var milestone = Guid.NewGuid();
        var leaf = Guid.NewGuid();
        await SaveWorkAsync(work, new AddMilestone(milestone, "M1", "Milestone"));
        await SaveWorkAsync(work, new AddTaskDraft(leaf, "A", "A", new(milestone), CompleteDraft));
        await SaveWorkAsync(work, new AddTaskCriterion(Guid.NewGuid(), leaf, "AC1", "Task result"));
        await SaveWorkAsync(work, new AddMilestoneCriterion(Guid.NewGuid(), milestone, "AC1", "Milestone result"));
        var criteria = new[] { Attested(await CurrentCriterionAsync(milestone)) };
        var revision = await NodeRevisionAsync("milestone", milestone);
        await Assert.ThrowsAsync<WorkItemWriteException>(() =>
            SaveWorkAsync(work, new AcceptMilestone(milestone, revision, "Premature", criteria)));

        await SaveWorkAsync(work, new CancelTask(leaf, "Reconsider scope"));
        Assert.Equal(MilestoneAcceptanceState.Incomplete, await StateAsync());
        await SaveWorkAsync(work, new RestoreCancelledTask(leaf, "Continue original scope"));
        await StartAndSubmitAsync(work, leaf);
        await AcceptLeafAsync(work, leaf);
        Assert.Equal(MilestoneAcceptanceState.PendingAcceptance, await StateAsync());
        await Assert.ThrowsAsync<WorkItemWriteException>(() =>
            SaveWorkAsync(work, new AcceptMilestone(milestone, revision, "Missing result", [])));
        await SaveWorkAsync(work, new AcceptMilestone(milestone, revision, "Deliverable reviewed", criteria));
        Assert.Equal(MilestoneAcceptanceState.Accepted, await StateAsync());
        await Assert.ThrowsAsync<WorkItemWriteException>(() => SaveWorkAsync(work,
            new AddTaskDraft(Guid.NewGuid(), "Late", "Late", new(milestone), CompleteDraft)));
        await SaveWorkAsync(work, new ReopenMilestone(milestone, "Review deliverable again"));
        Assert.Equal(MilestoneAcceptanceState.PendingAcceptance, await StateAsync());
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM acceptance;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM acceptance_invalidation;"));
        await AssertAcceptanceIntegrityAsync();

        Task<MilestoneAcceptanceState> StateAsync() => work.GetMilestoneAcceptanceStateAsync(workspace, project, milestone);
    }

    [Fact]
    public async Task ReopeningPrerequisitePreservesDoneDependentAndBlocksNewExecutionUntilReaccepted()
    {
        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var c = Guid.NewGuid();
        await AddReadyInputsAsync(work, a, "A");
        await AddReadyInputsAsync(work, b, "B");
        await AddReadyInputsAsync(work, c, "C");
        await SaveWorkAsync(work, new AddDependency(Guid.NewGuid(), a, b));
        await SaveWorkAsync(work, new AddDependency(Guid.NewGuid(), b, c));
        await StartAndSubmitAsync(work, a);
        await AcceptLeafAsync(work, a);
        await StartAndSubmitAsync(work, b);
        await AcceptLeafAsync(work, b);
        await SaveWorkAsync(work, new MarkTaskReady(c, true));

        await SaveWorkAsync(work, new ReopenTask(a, "Regression", 25));
        Assert.Equal("Done:1", await SqlAsync("SELECT status || ':' || acceptance_review_required FROM task WHERE code = 'B';"));
        Assert.Equal("Blocked", await SqlAsync("SELECT status FROM task WHERE code = 'C';"));
        Assert.Equal("InProgress:25", await SqlAsync("SELECT status || ':' || remaining_minutes FROM task WHERE code = 'A';"));
        Assert.Equal(2L, await SqlAsync("SELECT count(*) FROM acceptance_result;"));
        Assert.Equal(1L, await SqlAsync("SELECT count(*) FROM acceptance_invalidation;"));
        await Assert.ThrowsAsync<TaskReadinessException>(() => SaveWorkAsync(work, new MarkTaskReady(c, true)));
        await Assert.ThrowsAsync<WorkItemWriteException>(() => AcceptLeafAsync(work, b));

        await SaveWorkAsync(work, new SubmitTaskReview(a, "Regression corrected"));
        await AcceptLeafAsync(work, a);
        var review = await Assert.ThrowsAsync<TaskReadinessException>(() => SaveWorkAsync(work, new MarkTaskReady(c, true)));
        Assert.Equal(b, Assert.Single(review.Readiness.UnsatisfiedPrerequisites));
        await AcceptLeafAsync(work, b);
        await SaveWorkAsync(work, new MarkTaskReady(c, true));
        await SaveWorkAsync(work, new StartTask(c));
        Assert.Equal(4L, await SqlAsync("SELECT count(*) FROM acceptance;"));
        await AssertAcceptanceIntegrityAsync();
    }

    private const string AcceptanceCrashDirectory = "PROJECTOS_T013_CRASH_DIRECTORY";
    private const string AcceptanceState = """
        SELECT (SELECT revision FROM workspace) || ':' || (SELECT count(*) FROM acceptance) || ':' ||
            (SELECT count(*) FROM acceptance_result) || ':' || (SELECT count(*) FROM audit_event) || ':' ||
            (SELECT count(*) FROM command_receipt);
        """;

    [Fact]
    public async Task AbruptAcceptanceProcessExitBeforeCommitRollsBackEverything()
    {
        if (Environment.GetEnvironmentVariable(AcceptanceCrashDirectory) is { } childDirectory)
        {
            var request = System.Text.Json.JsonSerializer.Deserialize<WorkItemWriteRequest>(
                await File.ReadAllTextAsync(Path.Combine(childDirectory, "request.json")))!;
            var path = Path.Combine(childDirectory, "workspace.db");
            var interceptor = new ExitBeforeAcceptanceCommit(Path.Combine(childDirectory, "before-commit"));
            await using var crashProvider = new ServiceCollection().AddWorkspacePersistence(path)
                .AddDbContext<WorkspaceDbContext>(options => options.AddInterceptors(interceptor))
                .BuildServiceProvider();
            await crashProvider.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
            interceptor.Armed = true;
            await crashProvider.GetRequiredService<WorkItemService>().SaveAsync(Guid.NewGuid(), request);
            throw new InvalidOperationException("The transaction committed without the configured termination.");
        }

        await using var provider = await OpenAsync();
        await RegisterActiveProjectAsync(provider);
        var work = provider.GetRequiredService<WorkItemService>();
        var task = Guid.NewGuid();
        await AddReadyInputsAsync(work, task, "A");
        await StartAndSubmitAsync(work, task);
        var requestToCrash = new WorkItemWriteRequest(workspace, device, Guid.NewGuid(), project,
            (long)(await SqlAsync("SELECT revision FROM workspace;"))!,
            new AcceptTask(task, await NodeRevisionAsync("task", task), "Crash fixture", [Attested(await CurrentCriterionAsync(task))]));
        await File.WriteAllTextAsync(Path.Combine(directory, "request.json"),
            System.Text.Json.JsonSerializer.Serialize(requestToCrash));
        var before = await SqlAsync(AcceptanceState);
        var bin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Microsoft", "dotnet", "dotnet.exe");
        var info = new ProcessStartInfo(File.Exists(bin) ? bin : Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            WorkingDirectory = directory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        info.ArgumentList.Add("vstest");
        info.ArgumentList.Add(typeof(ProjectStoreTests).Assembly.Location);
        info.ArgumentList.Add("/TestCaseFilter:FullyQualifiedName~AbruptAcceptanceProcessExitBeforeCommitRollsBackEverything");
        info.Environment.Add(AcceptanceCrashDirectory, directory);
        using var child = Process.Start(info)!;
        var output = child.StandardOutput.ReadToEndAsync();
        var errors = child.StandardError.ReadToEndAsync();
        try
        {
            await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(60));
        }
        finally
        {
            if (!child.HasExited)
            {
                child.Kill(entireProcessTree: true);
            }
        }

        var logs = await output + await errors;
        Assert.True(child.ExitCode != 0 && File.Exists(Path.Combine(directory, "before-commit")), logs);
        await using var reopened = new ServiceCollection().AddWorkspacePersistence(DatabasePath).BuildServiceProvider();
        await reopened.GetRequiredService<IWorkspaceRecovery>().InitializeAsync();
        Assert.Equal(before, await SqlAsync(AcceptanceState));
        Assert.Equal("InReview", await SqlAsync("SELECT status FROM task;"));
        await AssertAcceptanceIntegrityAsync();
        await reopened.GetRequiredService<WorkItemService>().SaveAsync(Guid.NewGuid(), requestToCrash);
        Assert.Equal("Done:0", await SqlAsync("SELECT status || ':' || remaining_minutes FROM task;"));
    }

    private async Task StartAndSubmitAsync(WorkItemService work, Guid id)
    {
        await SaveWorkAsync(work, new MarkTaskReady(id, true));
        await SaveWorkAsync(work, new StartTask(id));
        await SaveWorkAsync(work, new SubmitTaskReview(id, "Implementation ready for review"));
    }

    private async Task AcceptLeafAsync(WorkItemService work, Guid id)
    {
        var checklist = await work.GetAcceptanceChecklistAsync(workspace, project, id);
        await SaveWorkAsync(work, new AcceptTask(id, checklist.NodeRevision,
            "Owner reviewed", [Attested(Assert.Single(checklist.Criteria).RevisionId)]));
    }

    private static CriterionResult Attested(Guid id) => new(id, AcceptanceOutcome.Attested, [], "Personally verified");

    private async Task<Guid> CurrentCriterionAsync(Guid id) =>
        Guid.Parse((string)(await SqlAsync($"SELECT id FROM current_criterion_revision WHERE node_id = '{id:D}';"))!);

    private async Task<long> NodeRevisionAsync(string table, Guid id) =>
        (long)(await SqlAsync($"SELECT revision FROM {table} WHERE id = '{id:D}';"))!;

    private async Task AssertAcceptanceIntegrityAsync()
    {
        Assert.Equal("ok", await SqlAsync("PRAGMA integrity_check;"));
        Assert.Equal(0L, await SqlAsync("SELECT count(*) FROM pragma_foreign_key_check;"));
    }

    private sealed class ExitBeforeAcceptanceCommit(string marker) : DbTransactionInterceptor
    {
        public bool Armed { get; set; }

        public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction,
            TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        {
            if (Armed)
            {
                File.WriteAllText(marker, "Acceptance transaction reached commit");
                Process.GetCurrentProcess().Kill();
            }
            return ValueTask.FromResult(result);
        }
    }
}
