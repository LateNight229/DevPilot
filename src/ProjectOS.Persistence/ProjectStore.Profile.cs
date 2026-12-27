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
            SELECT t.id AS Id,t.code AS Code,t.title AS Title,m.state AS State,
                milestone.title AS Milestone,p.title AS Phase,a.accepted_at AS AcceptedAt,
                (SELECT group_concat(b.summary,' · ') FROM blocker b
                    WHERE b.node_id=t.id AND b.resolved_at IS NULL) AS Blocker,
                (SELECT json_group_array(coalesce(pre.code,d.prerequisite_node_id))
                    FROM dependency d LEFT JOIN task pre ON pre.id=d.prerequisite_node_id
                    LEFT JOIN dp03_task mapped ON mapped.id=pre.id
                    WHERE d.dependent_node_id=t.id AND d.retired_at IS NULL
                    AND (mapped.state IS NULL OR mapped.state<>'Done')) AS Dependencies
            FROM dp03_task m JOIN task t ON t.id=m.id
            LEFT JOIN dp03_milestone milestone ON milestone.id=m.milestone_id
            LEFT JOIN dp03_phase p ON p.id=milestone.phase_id
            LEFT JOIN effective_task_acceptance a ON a.id=m.acceptance_id
            WHERE m.project_id={project} AND m.reason<>'Container' AND t.status<>'Cancelled'
            ORDER BY t.code
            """).ToListAsync(token).ConfigureAwait(false);
        var leaves = rows.Select(t => new ProjectLeaf(Guid.Parse(t.Id), t.Code, t.Title,
            t.State == "Done" && t.AcceptedAt is null ? null : t.State, t.Blocker,
            JsonSerializer.Deserialize<string[]>(t.Dependencies)!, t.Milestone, t.Phase, t.AcceptedAt)).ToArray();
        var goal = snapshot.Goals.FirstOrDefault(g => g.RetiredAt is null)?.Details.Title ?? "";
        var profile = new ProjectProfile(row?.Scope, row?.Priority ?? 3, row?.Repo,
            row?.Deadline is null ? null : DateOnly.ParseExact(row.Deadline, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            row?.NextTask is null ? null : Guid.Parse(row.NextTask), goal);
        return snapshot with { Details = snapshot.Details with { Profile = profile }, Leaves = leaves };
    }

    private sealed record ProfileRow(string? Scope, int Priority, string? Repo, string? Deadline, string? NextTask);
    private sealed record LeafRow(string Id, string Code, string Title, string? State, string? Milestone,
        string? Phase, long? AcceptedAt, string? Blocker, string Dependencies);
}
