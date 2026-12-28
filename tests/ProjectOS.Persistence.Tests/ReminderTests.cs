using ProjectOS.Application;
using ProjectOS.Domain;
using Xunit;

namespace ProjectOS.Persistence.Tests;

public sealed class ReminderTests
{
    [Fact]
    public void LocalDeadlineAndElapsedThresholdsRespectExactBoundaries()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
        var midnight = new DateTimeOffset(2026, 12, 31, 17, 0, 0, TimeSpan.Zero);
        var task = Guid.NewGuid();
        var project = new ProjectSnapshot(Guid.NewGuid(), Guid.NewGuid(), "P",
            new("Project", null, null, [], new DateOnly(2027, 1, 1),
                Profile: new(null, 1, null, new DateOnly(2026, 12, 31), null, "Goal")),
            ProjectLifecycle.Active, null, null, midnight.AddDays(-3), midnight.AddDays(-3),
            null, null, 0, [], [new(task, "T", "Task", "In Progress", "Blocked", [], null, null, null)]);
        var at = midnight.AddHours(-2).ToUnixTimeMilliseconds();
        var evidence = new WorkEvidence(task, at, at, "Codex", null, "In Progress", "Applied", true);
        Reminder[] Scan(DateTimeOffset now, ReminderSettings? settings = null) =>
            ReminderRules.Evaluate(project, [evidence], settings ?? new(), zone, now).ToArray();

        Assert.DoesNotContain(Scan(midnight.AddDays(-4).AddMilliseconds(-1)), r => r.Rule == "Deadline");
        Assert.Contains(Scan(midnight.AddDays(-4)), r => r.Rule == "Blocked");
        Assert.Contains(Scan(midnight.AddDays(-4).AddMilliseconds(1)), r => r.Rule == "Deadline");
        var before = Scan(midnight.AddMilliseconds(-1));
        Assert.False(before.Single(r => r.Rule == "Deadline").Overdue);
        Assert.DoesNotContain(before, r => r.Rule is "Stale" or "Inactivity");
        var after = Scan(midnight);
        Assert.True(after.Single(r => r.Rule == "Deadline").Overdue);
        Assert.Contains(after, r => r.Rule == "Stale");
        Assert.Contains(after, r => r.Rule == "Inactivity");
        Assert.DoesNotContain(Scan(midnight, new(1, 4, 3)), r => r.Rule is "Stale" or "Inactivity");
        evidence = evidence with { Available = false };
        Assert.DoesNotContain(Scan(midnight), r => r.Rule == "Stale");
        project = project with { Lifecycle = ProjectLifecycle.Paused };
        Assert.Empty(Scan(midnight.AddMilliseconds(-1)));
        Assert.Equal("Paused", Assert.Single(Scan(midnight)).Rule);
        project = project with { Lifecycle = ProjectLifecycle.Completed };
        Assert.Empty(Scan(midnight));
        project = project with { Lifecycle = ProjectLifecycle.Archived };
        Assert.Empty(Scan(midnight));
    }
}
