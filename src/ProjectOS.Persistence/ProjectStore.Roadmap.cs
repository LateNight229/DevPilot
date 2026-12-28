using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class ProjectStore
{
    private async Task SaveNodeAsync(ProjectSnapshot project, SaveRoadmapNode change, CancellationToken token)
    {
        if (!database.WebProjects || project.Lifecycle is ProjectLifecycle.Completed or ProjectLifecycle.Archived)
            throw new ProjectWriteException("Roadmap chỉ đọc.");
        var node = change.Node;
        if (node is null || node.Id == Guid.Empty || node.Prerequisites is null ||
            string.IsNullOrWhiteSpace(node.Title) || node.Order < 0)
            throw new ProjectWriteException("UUID, tiêu đề hoặc thứ tự không hợp lệ.");
        var nodes = project.Roadmap!.ToDictionary(n => n.Id);
        var previous = nodes.GetValueOrDefault(node.Id);
        if (change.Create != (previous is null) || previous is not null && previous.Kind != node.Kind)
            throw new ProjectWriteException("UUID đã tồn tại hoặc sai loại node.");
        var parent = node.ParentId is Guid id ? nodes.GetValueOrDefault(id) : null;
        var valid = node.Kind switch
        {
            "Phase" => node.ParentId is null,
            "Milestone" => node.ParentId is null || parent?.Kind == "Phase",
            "Task" => parent?.Kind == "Milestone" && !string.IsNullOrWhiteSpace(node.Code),
            _ => false
        };
        if (!valid || node.Kind != "Task" && (node.Code is not null || node.Deadline is not null || node.Prerequisites.Length > 0))
            throw new ProjectWriteException("Vị trí hoặc trường dữ liệu không hợp lệ.");
        var projectId = project.Id.ToString("D");
        var key = node.Id.ToString("D");
        if (change.Create && await db.Database.SqlQuery<int>($"""
            SELECT EXISTS(SELECT 1 FROM dp05_node WHERE id={key} UNION ALL
                SELECT 1 FROM work_node WHERE id={key} UNION ALL SELECT 1 FROM project WHERE id={key}) AS Value
            """).SingleAsync(token).ConfigureAwait(false) != 0)
            throw new ProjectWriteException("UUID đã được sử dụng.");

        var code = node.Code?.Trim().ToUpperInvariant();
        if (node.Kind == "Task")
        {
            if (!change.Create && project.Leaves!.All(t => t.Id != node.Id || t.State != "To Do"))
                throw new ProjectWriteException("Chỉ sửa task To Do.");
            if (nodes.Values.Any(n => n.Id != node.Id && string.Equals(n.Code, code, StringComparison.OrdinalIgnoreCase)))
                throw new ProjectWriteException("Mã task đã tồn tại.");
            ValidateDependencies(project, node);
        }
        var parentId = node.ParentId?.ToString("D");
        var title = node.Title.Trim();
        if (change.Create)
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO dp05_node(id,project_id,kind,parent_id,title,position,code,deadline)
                VALUES ({key},{projectId},{node.Kind},{parentId},{title},{node.Order},{code},{FormatDate(node.Deadline)})
                """, token).ConfigureAwait(false);
        else
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE dp05_node SET parent_id={parentId},title={title},position={node.Order},
                    code={code},deadline={FormatDate(node.Deadline)}
                WHERE id={key} AND project_id={projectId}
                """, token).ConfigureAwait(false);
        if (node.Kind == "Task") await SaveDependenciesAsync(projectId, node, token).ConfigureAwait(false);
    }

    private async Task SaveDependenciesAsync(string projectId, RoadmapNode node, CancellationToken token)
    {
        var key = node.Id.ToString("D");
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            DELETE FROM dp05_dependency WHERE task_id={key} AND project_id={projectId}
            """, token).ConfigureAwait(false);
        foreach (var prerequisite in node.Prerequisites)
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO dp05_dependency(project_id,task_id,prerequisite_id)
                VALUES ({projectId},{key},{prerequisite.ToString("D")})
                """, token).ConfigureAwait(false);
    }

    private static void ValidateDependencies(ProjectSnapshot project, RoadmapNode node)
    {
        var leaves = project.Leaves!.Select(t => t.Id).ToHashSet();
        if (node.Prerequisites.Distinct().Count() != node.Prerequisites.Length ||
            node.Prerequisites.Any(id => !leaves.Contains(id) || id == node.Id))
            throw new ProjectWriteException("Dependency phải là leaf khác trong cùng dự án, không trùng.");
        var edges = project.Roadmap!.Where(t => t.Id != node.Id)
            .SelectMany(t => t.Prerequisites.Select(id => (id.ToString("D"), t.Id.ToString("D")))).ToArray();
        foreach (var prerequisite in node.Prerequisites)
        {
            try { WorkItemStore.EnsureAcyclic(prerequisite, node.Id, edges); }
            catch (DependencyCycleException) { throw new ProjectWriteException("Dependency tạo chu trình."); }
        }
    }
}
