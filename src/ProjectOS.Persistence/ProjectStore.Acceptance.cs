using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class ProjectStore
{
    private static RoadmapProgress[] Counts(ProjectSnapshot project, IEnumerable<RoadmapNode> nodes,
        HashSet<Guid> active, HashSet<Guid> accepted)
    {
        var groups = nodes.Where(n => n.Kind != "Task").ToDictionary(n => n.Id);
        var totals = groups.Keys.Append(project.Id).ToDictionary(id => id, _ => 0);
        var done = totals.Keys.ToDictionary(id => id, _ => 0);
        foreach (var task in nodes.Where(n => active.Contains(n.Id)))
        {
            var group = task.ParentId ?? project.Id;
            while (true)
            {
                totals[group]++;
                if (accepted.Contains(task.Id)) done[group]++;
                if (group == project.Id) break;
                group = groups[group].ParentId ?? project.Id;
            }
        }
        return totals.Keys.Select(id => new RoadmapProgress(id,
            id == project.Id ? project.Details.Name : groups[id].Title, done[id], totals[id])).ToArray();
    }

    private static HashSet<Guid> Accepted(ProjectSnapshot project) =>
        project.Leaves!.Where(t => t.State == "Done" && t.AcceptedAt != null).Select(t => t.Id).ToHashSet();

    private static RoadmapProgress[] Counts(ProjectSnapshot project) =>
        Counts(project, project.Roadmap!, project.Leaves!.Select(t => t.Id).ToHashSet(), Accepted(project));

    internal static ScopePreview PreviewScope(ProjectSnapshot? project, Guid task, string action)
    {
        if (project?.Roadmap is null || project.Lifecycle is ProjectLifecycle.Completed or ProjectLifecycle.Archived ||
            project.Roadmap.All(n => n.Id != task || n.Kind != "Task"))
            throw new ProjectWriteException("Task hoặc dự án không hợp lệ.");
        var active = project.Leaves!.Select(t => t.Id).ToHashSet();
        if (action == "Cancel" && active.Contains(task))
        {
            if (project.Roadmap.Any(n => active.Contains(n.Id) && n.Prerequisites.Contains(task)))
                throw new ProjectWriteException("Task còn dependency đang sử dụng.");
            active.Remove(task);
        }
        else if (action == "Restore" && !active.Contains(task))
        {
            if (project.Roadmap.Single(n => n.Id == task).Prerequisites.Any(id => !active.Contains(id)))
                throw new ProjectWriteException("Dependency đã hủy.");
            active.Add(task);
        }
        else throw new ProjectWriteException("Thao tác scope không hợp lệ.");
        var before = Counts(project);
        var after = Counts(project, project.Roadmap, active, Accepted(project));
        var hash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            new { project.Id, project.Revision, task, action, before, after })));
        return new(project.Revision, PreviewProof(hash), before, after);
    }

    private async Task DecideAsync(ProjectSnapshot project, TaskDecision decision, string device, long now,
        CancellationToken token)
    {
        if (!database.WebProjects || project.Lifecycle is ProjectLifecycle.Completed or ProjectLifecycle.Archived ||
            !decision.Confirmed || string.IsNullOrWhiteSpace(decision.Reason))
            throw new ProjectWriteException("Cần xác nhận Owner, lý do và dự án có quyền sửa.");
        var leaf = project.Leaves!.SingleOrDefault(t => t.Id == decision.TaskId);
        var key = decision.TaskId.ToString("D");
        var revision = leaf?.ContentRevision ?? 0;
        var reason = decision.Reason.Trim();
        string state;
        switch (decision.Action)
        {
            case "Start" when leaf is { State: "To Do", Blocker: null, Dependencies.Length: 0 }:
            case "Return" when leaf is { State: "Review" }:
                state = "In Progress";
                break;
            case "Submit" when leaf is { State: "In Progress", Blocker: null, Dependencies.Length: 0 }:
                state = "Review";
                break;
            case "Block" when leaf is { State: "To Do" or "In Progress" or "Review", Blocker: null }:
            case "Unblock" when leaf is { State: "To Do" or "In Progress" or "Review", Blocker: not null }:
                await SetTaskAsync(key, leaf.State, revision, token);
                var blocker = decision.Action == "Block" ? reason : null;
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE dp07_task SET blocker={blocker} WHERE task_id={key}", token);
                if (blocker is null)
                    await db.Database.ExecuteSqlInterpolatedAsync($"""
                        UPDATE blocker SET resolved_at={now}, resolution={reason}, revision=revision+1
                        WHERE node_id={key} AND resolved_at IS NULL
                        """, token);
                return;
            case "Accept" when leaf is { State: "Review", Blocker: null, Dependencies.Length: 0 } &&
                !string.IsNullOrWhiteSpace(decision.EvidenceRef):
                state = "Done";
                var evidence = decision.EvidenceRef.Trim();
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO dp07_acceptance(id,task_id,content_revision,owner_id,accepted_at,evidence_ref)
                    VALUES ({Guid.NewGuid().ToString("D")},{key},{revision},{device},{now},{evidence})
                    """, token);
                break;
            case "Reopen" when leaf is { State: "Done", AcceptedAt: not null }:
                state = "Review";
                await InvalidateAsync(key, reason, now, token);
                break;
            case "Cancel":
            case "Restore":
                if (PreviewScope(project, decision.TaskId, decision.Action).Hash != decision.PreviewHash)
                    throw new ProjectWriteException("Cần preview scope hiện hành.");
                state = decision.Action == "Cancel" ? "Cancelled" : "To Do";
                await InvalidateAsync(key, reason, now, token);
                if (state == "Cancelled")
                    await db.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE dp04_project SET next_task_id=NULL WHERE next_task_id={key}", token);
                else
                    revision = await db.Database.SqlQuery<int>($"""
                        SELECT coalesce((SELECT content_revision FROM dp07_task WHERE task_id={key}),0) AS Value
                        """).SingleAsync(token);
                break;
            default:
                throw new ProjectWriteException("Trạng thái, chứng cứ, blocker hoặc dependency không hợp lệ.");
        }
        await SetTaskAsync(key, state, revision, token);
        if (decision.Action == "Start")
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE dp04_project SET next_task_id=NULL WHERE next_task_id={key}", token);
    }

    private Task InvalidateAsync(string key, string reason, long now, CancellationToken token) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE dp07_acceptance SET invalidated_at={now},invalidation_reason={reason}
            WHERE task_id={key} AND invalidated_at IS NULL
            """, token);

    private Task SetTaskAsync(string key, string state, long revision, CancellationToken token) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO dp07_task(task_id,content_revision,state) VALUES ({key},{revision},{state})
            ON CONFLICT(task_id) DO UPDATE SET state=excluded.state,content_revision=excluded.content_revision
            """, token);

    private async Task RecordScopeAsync(ProjectSnapshot before, ProjectSnapshot after, string device, long now,
        string reason, string diff, CancellationToken token)
    {
        var project = after.Id.ToString("D");
        var snapshot = JsonSerializer.Serialize(new { after.Roadmap, after.Leaves });
        var previous = JsonSerializer.Serialize(Counts(before));
        var current = JsonSerializer.Serialize(Counts(after));
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO dp07_scope(id,project_id,parent_id,revision,snapshot,diff,before_counts,after_counts,
                reason,approved_by,approved_at)
            VALUES ({Guid.NewGuid().ToString("D")},{project},
                (SELECT id FROM dp07_scope WHERE project_id={project} ORDER BY revision DESC LIMIT 1),
                {after.Revision},{snapshot},{diff},{previous},{current},{reason},{device},{now})
            """, token);
    }
}
