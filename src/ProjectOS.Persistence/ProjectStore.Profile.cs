using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;

namespace ProjectOS.Persistence;

internal sealed partial class ProjectStore
{
    private async Task SaveProfileAsync(string project, ProjectProfile profile, ProjectSnapshot? before,
        CancellationToken token)
    {
        if (profile.Priority is < 1 or > 5 || string.IsNullOrWhiteSpace(profile.Goal))
            throw new ProjectWriteException("Cần mục tiêu và priority từ 1 đến 5.");
        if (profile.NextTaskId is Guid next && before?.Leaves?.Any(t => t.Id == next && t.State == "To Do") != true)
            throw new ProjectWriteException("Next Task phải thuộc To Do của dự án.");
        if (before is not null)
        {
            var goal = before.Goals.FirstOrDefault(g => g.RetiredAt is null);
            if (goal is null)
                await InsertGoalAsync(project, new GoalDetails(profile.Goal, null), token).ConfigureAwait(false);
            else if (goal.Details.Title != profile.Goal)
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE goal SET title={profile.Goal}, revision=revision+1 WHERE id={goal.Id.ToString("D")}
                    """, token).ConfigureAwait(false);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO dp04_project(project_id,scope,priority,repo_path,deadline,next_task_id)
            VALUES ({project},{profile.Scope},{profile.Priority},{profile.RepoPath},
                {FormatDate(profile.Deadline)},{profile.NextTaskId?.ToString("D")})
            ON CONFLICT(project_id) DO UPDATE SET scope=excluded.scope,priority=excluded.priority,
                repo_path=excluded.repo_path,deadline=excluded.deadline,next_task_id=excluded.next_task_id
            """, token).ConfigureAwait(false);
    }

    private static async Task<ProjectSnapshot> ReadProfileAsync(WorkspaceDbContext db, ProjectSnapshot snapshot,
        CancellationToken token)
    {
        var project = snapshot.Id.ToString("D");
        var row = await db.Database.SqlQuery<ProfileRow>($"""
            SELECT scope AS Scope, priority AS Priority, repo_path AS Repo, deadline AS Deadline,
                next_task_id AS NextTask FROM dp04_project WHERE project_id={project}
            """).SingleOrDefaultAsync(token).ConfigureAwait(false);
        var rows = await db.Database.SqlQuery<LeafRow>($"""
            SELECT t.id AS Id,t.code AS Code,t.title AS Title,t.kind AS Kind,t.parent_id AS Parent,
                t.position AS Position,t.deadline AS Deadline,
                CASE WHEN v.task_id IS NOT NULL THEN v.state WHEN m.id IS NULL THEN 'To Do' ELSE m.state END AS State,
                coalesce(v.content_revision,0) AS ContentRevision,
                milestone.title AS Milestone,p.title AS Phase,coalesce(approved.accepted_at,a.accepted_at) AS AcceptedAt,
                coalesce(v.blocker,(SELECT group_concat(b.summary,' · ') FROM blocker b
                    WHERE b.node_id=t.id AND b.resolved_at IS NULL)) AS Blocker,
                (SELECT json_group_array(d.prerequisite_id) FROM dp05_dependency d
                    WHERE d.task_id=t.id) AS Dependencies
            FROM dp05_node t
            LEFT JOIN dp03_task m ON m.id=t.id
            LEFT JOIN dp05_node milestone ON milestone.id=t.parent_id AND t.kind='Task'
            LEFT JOIN dp05_node p ON p.id=milestone.parent_id
            LEFT JOIN dp07_task v ON v.task_id=t.id
            LEFT JOIN dp07_acceptance approved ON approved.task_id=t.id AND approved.invalidated_at IS NULL
                AND approved.content_revision=v.content_revision AND v.state='Done'
            LEFT JOIN effective_task_acceptance a ON a.id=m.acceptance_id AND v.task_id IS NULL AND m.state='Done'
            WHERE t.project_id={project}
            ORDER BY t.position,t.code,t.title,t.id
            """).ToListAsync(token).ConfigureAwait(false);
        var roadmap = rows.Select(t => new RoadmapNode(Guid.Parse(t.Id), t.Kind,
            t.Parent is null ? null : Guid.Parse(t.Parent), t.Title, t.Position, t.Code,
            t.Deadline is null ? null : DateOnly.ParseExact(t.Deadline, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            JsonSerializer.Deserialize<Guid[]>(t.Dependencies)!)).ToArray();
        var byId = rows.ToDictionary(t => Guid.Parse(t.Id));
        var leaves = roadmap.Where(t => t.Kind == "Task" && byId[t.Id].State != "Cancelled").Select(t =>
        {
            var data = byId[t.Id];
            var waiting = t.Prerequisites.Where(id => byId[id].AcceptedAt is null).Select(id => byId[id].Code!).ToArray();
            return new ProjectLeaf(t.Id, t.Code!, t.Title,
                data.State == "Done" && data.AcceptedAt is null ? null : data.State, data.Blocker,
                waiting, data.Milestone, data.Phase, data.AcceptedAt, data.ContentRevision);
        }).ToArray();
        var goal = snapshot.Goals.FirstOrDefault(g => g.RetiredAt is null)?.Details.Title ?? "";
        var profile = new ProjectProfile(row?.Scope, row?.Priority ?? 3, row?.Repo,
            row?.Deadline is null ? null : DateOnly.ParseExact(row.Deadline, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            row?.NextTask is null ? null : Guid.Parse(row.NextTask), goal);
        var current = snapshot with { Details = snapshot.Details with { Profile = profile }, Leaves = leaves, Roadmap = roadmap };
        return current with { Progress = Counts(current) };
    }

    private sealed record ProfileRow(string? Scope, int Priority, string? Repo, string? Deadline, string? NextTask);
    private sealed record LeafRow(string Id, string? Code, string Title, string Kind, string? Parent, int Position,
        string? Deadline, string? State, string? Milestone, string? Phase, long? AcceptedAt, string? Blocker, string Dependencies, long ContentRevision);
}
