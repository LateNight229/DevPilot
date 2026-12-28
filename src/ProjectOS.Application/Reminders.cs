using ProjectOS.Domain;

namespace ProjectOS.Application;

public sealed record ReminderSettings(int Deadline = 3, int Inactivity = 3, int Stale = 2)
{
    public bool Valid => Deadline is >= 1 and <= 365 && Inactivity is >= 1 and <= 365 && Stale is >= 1 and <= 365;
}

public sealed record Reminder(Guid Id, Guid ProjectId, Guid? TaskId, string Rule, long DueAt,
    bool Overdue, long? ReadAt, string? Detail);

public sealed record Inbox(ReminderSettings Settings, Reminder[] Items);

public interface IReminderService
{
    Task<Inbox> ScanAsync(Guid workspace, CancellationToken token, ReminderSettings? settings = null,
        Guid? markRead = null);
}

public static class ReminderRules
{
    public static IEnumerable<Reminder> Evaluate(ProjectSnapshot project, WorkEvidence[] evidence,
        ReminderSettings settings, TimeZoneInfo zone, DateTimeOffset now)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        var timestamp = now.ToUnixTimeMilliseconds();
        Reminder Item(string rule, long due, Guid? task = null, string? detail = null) =>
            new(Guid.Empty, project.Id, task, rule, due, rule == "Deadline" && timestamp >= due, null, detail);

        long Midnight(DateOnly date)
        {
            var local = date.ToDateTime(TimeOnly.MinValue);
            while (zone.IsInvalidTime(local)) local = local.AddMinutes(1);
            var offset = zone.IsAmbiguousTime(local) ? zone.GetAmbiguousTimeOffsets(local).Max() : zone.GetUtcOffset(local);
            return new DateTimeOffset(local, offset).ToUnixTimeMilliseconds();
        }

        long EndOfDay(DateOnly date) => date == DateOnly.MaxValue ? DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() :
            Midnight(date.AddDays(1));

        if (project.Lifecycle == ProjectLifecycle.Paused)
        {
            if (project.Details.NextReviewDate is DateOnly review && review <= today)
                yield return Item("Paused", Midnight(review));
            yield break;
        }
        if (project.Lifecycle != ProjectLifecycle.Active) yield break;
        if (project.Details.Profile?.Deadline is DateOnly deadline && deadline.DayNumber - today.DayNumber <= settings.Deadline)
            yield return Item("Deadline", EndOfDay(deadline));
        var inactive = project.UpdatedAt.AddDays(settings.Inactivity).ToUnixTimeMilliseconds();
        if (timestamp >= inactive) yield return Item("Inactivity", inactive);
        var observed = evidence.ToLookup(e => e.TaskId);
        var deadlines = (project.Roadmap ?? []).Where(node => node.Deadline.HasValue)
            .ToDictionary(node => node.Id, node => node.Deadline!.Value);
        foreach (var task in project.Leaves ?? [])
        {
            if (task.State is "Done" or "Cancelled") continue;
            if (deadlines.TryGetValue(task.Id, out var due) && due.DayNumber - today.DayNumber <= settings.Deadline)
                yield return Item("Deadline", EndOfDay(due), task.Id);
            if (task.Blocker is not null) yield return Item("Blocked", timestamp, task.Id, task.Blocker);
            if (task.State == "Review") yield return Item("Review", timestamp, task.Id);
            if (task.State != "In Progress") continue;
            var events = observed[task.Id];
            if (events.Count() != 1) continue;
            var item = events.First();
            if (!item.Available || item.Result == "Conflict" || item.Executor is null || item.EventAt is not long at)
                continue;
            var stale = at + settings.Stale * 3600000L;
            if (timestamp >= stale) yield return Item("Stale", stale, task.Id, item.Executor);
        }
    }
}
