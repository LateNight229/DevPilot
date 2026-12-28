using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class ProjectStore
{
    internal static async Task<RoadmapPreview> PlanAsync(WorkspaceDbContext db, ProjectSnapshot? project,
        string document, CancellationToken token)
    {
        var data = RoadmapDocument.Parse(document);
        if (project?.Roadmap is null || project.Id != data.ProjectId || project.Revision != data.BaseRevision ||
            project.Lifecycle is ProjectLifecycle.Completed or ProjectLifecycle.Archived)
            throw new ProjectWriteException("Dự án, revision hoặc trạng thái không hợp lệ. Hãy xem lại bản mới.");

        var old = project.Roadmap.ToDictionary(n => n.Id);
        var merged = new Dictionary<Guid, RoadmapNode>(old);
        var included = new HashSet<Guid>();
        var changes = new List<RoadmapDelta>();
        var leaves = project.Leaves!.ToDictionary(t => t.Id);
        foreach (var node in data.Nodes())
        {
            var previous = old.GetValueOrDefault(node.Id);
            if (!included.Add(node.Id) || node.Id == Guid.Empty || node.Order < 0 ||
                node.Title.Length == 0 || node.Title.Contains('\0') || node.Code?.Contains('\0') == true ||
                previous is not null && previous.Kind != node.Kind)
                throw new ProjectWriteException("UUID, loại, tiêu đề, mã hoặc thứ tự không hợp lệ.");
            if (previous is not null && previous with { Prerequisites = node.Prerequisites } == node &&
                previous.Prerequisites.Order().SequenceEqual(node.Prerequisites))
                continue;
            if (previous is not null && node.Kind == "Task" && leaves.GetValueOrDefault(node.Id)?.State != "To Do")
                throw new ProjectWriteException("Chỉ sửa task To Do.");
            if (previous is null)
            {
                var key = node.Id.ToString("D");
                if (await db.Database.SqlQuery<int>($"""
                    SELECT EXISTS(SELECT 1 FROM dp05_node WHERE id={key} UNION ALL
                        SELECT 1 FROM work_node WHERE id={key} UNION ALL SELECT 1 FROM project WHERE id={key}) AS Value
                    """).SingleAsync(token) != 0)
                    throw new ProjectWriteException("UUID đã được sử dụng.");
            }
            changes.Add(new(previous, node));
            merged[node.Id] = node;
        }

        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var tasks = merged.Values.Where(n => n.Kind == "Task").ToDictionary(n => n.Id);
        foreach (var node in merged.Values)
        {
            var parent = node.ParentId is Guid id ? merged.GetValueOrDefault(id) : null;
            if (node.Kind == "Milestone" && node.ParentId != null && parent?.Kind != "Phase" ||
                node.Kind == "Task" && parent?.Kind != "Milestone")
                throw new ProjectWriteException("Phase hoặc milestone không hợp lệ.");
            if (node.Kind != "Task") continue;
            if (!codes.Add(node.Code!)) throw new ProjectWriteException("Trùng mã task.");
            if (node.Prerequisites.Distinct().Count() != node.Prerequisites.Length ||
                node.Prerequisites.Any(id => !tasks.ContainsKey(id) || old.ContainsKey(id) && !leaves.ContainsKey(id)))
                throw new ProjectWriteException("Dependency trùng hoặc thiếu task.");
        }
        var pending = tasks.Values.ToDictionary(n => n.Id, n => n.Prerequisites.Length);
        var dependents = tasks.Values.SelectMany(n => n.Prerequisites.Select(id => (id, n.Id))).ToLookup(x => x.id);
        var ready = new Queue<Guid>(pending.Keys.Where(id => pending[id] == 0));
        while (ready.TryDequeue(out var id))
            foreach (var edge in dependents[id])
                if (--pending[edge.Id] == 0) ready.Enqueue(edge.Id);
        if (pending.Values.Any(count => count > 0))
            throw new ProjectWriteException("Dependency tạo chu trình.");

        RoadmapProgress[] Progress(Dictionary<Guid, RoadmapNode> nodes)
        {
            var groups = nodes.Values.Where(n => n.Kind != "Task").ToDictionary(n => n.Id, n => n.Title);
            groups.Add(project.Id, project.Details.Name);
            var totals = groups.Keys.ToDictionary(id => id, id => 0);
            var accepted = groups.Keys.ToDictionary(id => id, id => 0);
            foreach (var task in nodes.Values.Where(n => n.Kind == "Task"))
            {
                if (old.ContainsKey(task.Id) && !leaves.ContainsKey(task.Id)) continue;
                var group = task.ParentId ?? project.Id;
                while (true)
                {
                    totals[group]++;
                    if (leaves.GetValueOrDefault(task.Id)?.AcceptedAt != null) accepted[group]++;
                    if (group == project.Id) break;
                    group = nodes[group].ParentId ?? project.Id;
                }
            }
            return groups.Select(g => new RoadmapProgress(g.Key, g.Value, accepted[g.Key], totals[g.Key])).ToArray();
        }

        var normalized = data.Serialize();
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
        return new(normalized, hash, project.Revision, changes.ToArray(),
            old.Values.Where(n => leaves.ContainsKey(n.Id) && !included.Contains(n.Id)).ToArray(),
            Progress(old), Progress(merged));
    }

    private async Task ApplyAsync(ProjectSnapshot project, ImportRoadmap import, CancellationToken token)
    {
        var plan = await PlanAsync(db, project, import.Document, token);
        if (plan.Hash != import.Hash || string.IsNullOrWhiteSpace(import.Reason) || plan.Changes.Length == 0)
            throw new ProjectWriteException("Preview không khớp, thiếu lý do hoặc không có thay đổi.");

        // Reserve temporary codes so exchanging two existing codes remains atomic.
        foreach (var change in plan.Changes.Where(c => c.Before?.Code != c.After.Code && c.Before != null))
        {
            var key = change.After.Id.ToString("D");
            var temporary = Guid.NewGuid().ToString("D");
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE dp05_node SET code={temporary} WHERE id={key}", token);
        }
        foreach (var change in plan.Changes)
        {
            var node = change.After;
            var key = node.Id.ToString("D");
            var parent = node.ParentId?.ToString("D");
            var owner = project.Id.ToString("D");
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO dp05_node(id,project_id,kind,parent_id,title,position,code,deadline)
                VALUES ({key},{owner},{node.Kind},{parent},{node.Title},{node.Order},{node.Code},{FormatDate(node.Deadline)})
                ON CONFLICT(id) DO UPDATE SET parent_id=excluded.parent_id,title=excluded.title,
                    position=excluded.position,code=excluded.code,deadline=excluded.deadline
                """, token);
        }
        foreach (var change in plan.Changes.Where(c => c.After.Kind == "Task"))
            await SaveDependenciesAsync(project.Id.ToString("D"), change.After, token);
    }
}
