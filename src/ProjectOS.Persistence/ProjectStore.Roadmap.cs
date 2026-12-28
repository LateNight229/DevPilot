using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class ProjectStore
{
    internal static Task<RoadmapPreview> PlanNodeAsync(WorkspaceDbContext db, ProjectSnapshot? project,
        long revision, SaveRoadmapNode change, CancellationToken token)
    {
        if (project?.Roadmap is null || project.Revision != revision)
            throw new ProjectWriteException("Dự án hoặc revision đã thay đổi.");
        var node = change.Node;
        if (node is null || node.Id == Guid.Empty || node.Prerequisites is null ||
            string.IsNullOrWhiteSpace(node.Title) || node.Order < 0)
            throw new ProjectWriteException("UUID, tiêu đề hoặc thứ tự không hợp lệ.");
        var previous = project.Roadmap.SingleOrDefault(n => n.Id == node.Id);
        if (change.Create != (previous is null) || previous is not null && previous.Kind != node.Kind)
            throw new ProjectWriteException("UUID đã tồn tại hoặc sai loại node.");
        if (node.Kind != "Task" && (node.Code is not null || node.Deadline is not null || node.Prerequisites.Length > 0))
            throw new ProjectWriteException("Trường dữ liệu không hợp lệ.");

        var document = new RoadmapDocument(1, project.Id, revision, [], [], []);
        document = node.Kind switch
        {
            "Phase" when node.ParentId is null => document with
                { Phases = [new(node.Id, node.Title, node.Order)] },
            "Milestone" => document with
                { Milestones = [new(node.Id, node.Title, node.Order, node.ParentId)] },
            "Task" when node.ParentId is Guid parent && !string.IsNullOrWhiteSpace(node.Code) => document with
                { Tasks = [new(node.Id, node.Title, node.Order, parent, node.Code, node.Deadline, node.Prerequisites)] },
            _ => throw new ProjectWriteException("Vị trí hoặc trường dữ liệu không hợp lệ.")
        };
        return PlanAsync(db, project, document.Serialize(), token);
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
}
