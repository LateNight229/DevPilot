using Microsoft.EntityFrameworkCore;

using ProjectOS.Application;

namespace ProjectOS.Persistence;

public sealed partial class WorkspaceDatabase
{
    private const string ReminderSchema = """
        CREATE TABLE IF NOT EXISTS dp13_settings(
            workspace_id TEXT PRIMARY KEY REFERENCES workspace(id),
            deadline INTEGER NOT NULL, inactivity INTEGER NOT NULL, stale INTEGER NOT NULL);
        CREATE TABLE IF NOT EXISTS dp13_reminder(
            id TEXT PRIMARY KEY, project_id TEXT NOT NULL REFERENCES project(id),
            task_id TEXT NOT NULL, rule TEXT NOT NULL, due_at INTEGER NOT NULL,
            overdue INTEGER NOT NULL, detail TEXT, read_at INTEGER, closed_at INTEGER);
        CREATE UNIQUE INDEX IF NOT EXISTS ix_dp13_open
            ON dp13_reminder(project_id,task_id,rule) WHERE closed_at IS NULL;
        """;
}

internal sealed partial class ProjectReader : IReminderService
{
    public Task<Inbox> ScanAsync(Guid workspace, CancellationToken token, ReminderSettings? settings = null,
        Guid? markRead = null) => QueryAsync(async db =>
    {
        if (settings is { Valid: false }) throw new ArgumentOutOfRangeException(nameof(settings));
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        var key = workspace.ToString("D");
        var now = clock.GetUtcNow();
        var at = now.ToUnixTimeMilliseconds();
        var zone = TimeZoneInfo.FindSystemTimeZoneById(await db.Database.SqlQuery<string>($"""
            SELECT timezone AS Value FROM workspace_settings WHERE workspace_id={key}
            """).SingleAsync(token));
        if (settings is not null)
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO dp13_settings VALUES ({key},{settings.Deadline},{settings.Inactivity},{settings.Stale})
                ON CONFLICT(workspace_id) DO UPDATE SET deadline=excluded.deadline,
                    inactivity=excluded.inactivity,stale=excluded.stale
                """, token);
        settings ??= await db.Database.SqlQuery<ReminderSettings>($"""
            SELECT deadline AS Deadline,inactivity AS Inactivity,stale AS Stale
            FROM dp13_settings WHERE workspace_id={key}
            """).SingleOrDefaultAsync(token) ?? new ReminderSettings();

        var open = await db.Database.SqlQuery<Reminder>($"""
            SELECT r.id AS Id,r.project_id AS ProjectId,nullif(r.task_id,'') AS TaskId,
                r.rule AS Rule,r.due_at AS DueAt,r.overdue AS Overdue,r.read_at AS ReadAt,r.detail AS Detail
            FROM dp13_reminder r JOIN project p ON p.id=r.project_id
            WHERE p.workspace_id={key} AND r.closed_at IS NULL
            """).ToArrayAsync(token);
        var previous = open.ToDictionary(r => (r.ProjectId,r.TaskId,r.Rule));
        var projects = await db.Database.SqlQuery<Guid>($"""
            SELECT id AS Value FROM project WHERE workspace_id={key} AND lifecycle IN ('Active','Paused')
            """).ToArrayAsync(token);
        var items = new List<Reminder>();
        foreach (var id in projects)
        {
            var project = (await ProjectStore.ReadAsync(db, workspace, id, token, true))!;
            var evidence = await WorkEvidenceAsync(db, workspace, id, token);
            foreach (var candidate in ReminderRules.Evaluate(project, evidence, settings, zone, now))
            {
                previous.Remove((id,candidate.TaskId,candidate.Rule), out var old);
                var item = candidate with { Id = old?.Id ?? Guid.NewGuid(), ReadAt = old?.ReadAt };
                if (old is not null && item.Rule is "Review" or "Blocked") item = item with { DueAt = old.DueAt };
                if (item.Id == markRead) item = item with { ReadAt = item.ReadAt ?? at };
                items.Add(item);
                if (item == old) continue;
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO dp13_reminder(id,project_id,task_id,rule,due_at,overdue,detail,read_at)
                    VALUES ({item.Id.ToString("D")},{id.ToString("D")},{item.TaskId?.ToString("D") ?? ""},
                        {item.Rule},{item.DueAt},{item.Overdue},{item.Detail},{item.ReadAt})
                    ON CONFLICT(id) DO UPDATE SET due_at=excluded.due_at,overdue=excluded.overdue,
                        detail=excluded.detail,read_at=excluded.read_at
                    """, token);
            }
        }
        foreach (var obsolete in previous.Values)
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE dp13_reminder SET closed_at={at} WHERE id={obsolete.Id.ToString("D")}
                """, token);
        await transaction.CommitAsync(token);
        return new Inbox(settings, items.ToArray());
    }, token);
}
