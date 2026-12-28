using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ProjectOS.Application;

public sealed record PhaseEntry(Guid? Id, string Title, int Order);
public sealed record MilestoneEntry(Guid? Id, string Title, int Order, Guid? PhaseId);
public sealed record TaskEntry(Guid? Id, string Title, int Order, Guid MilestoneId, string Code,
    DateOnly? Deadline = null, Guid[]? Prerequisites = null);

public sealed record RoadmapDocument(int SchemaVersion, Guid ProjectId, long BaseRevision,
    PhaseEntry[] Phases, MilestoneEntry[] Milestones, TaskEntry[] Tasks)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false,
        MaxDepth = 8
    };

    public string Serialize() => JsonSerializer.Serialize(this, Options);

    public static RoadmapDocument Export(ProjectSnapshot project)
    {
        var nodes = project.Roadmap!.OrderBy(n => n.Order).ThenBy(n => n.Id).ToArray();
        return new(1, project.Id, project.Revision,
            nodes.Where(n => n.Kind == "Phase").Select(n => new PhaseEntry(n.Id, n.Title, n.Order)).ToArray(),
            nodes.Where(n => n.Kind == "Milestone").Select(n => new MilestoneEntry(n.Id, n.Title, n.Order, n.ParentId)).ToArray(),
            nodes.Where(n => n.Kind == "Task").Select(n => new TaskEntry(n.Id, n.Title, n.Order, n.ParentId!.Value,
                n.Code!, n.Deadline, n.Prerequisites.Order().ToArray())).ToArray());
    }

    public static RoadmapDocument Parse(string document)
    {
        if (string.IsNullOrWhiteSpace(document) || document.Length > 1048576)
            throw new ProjectWriteException("Tệp trống hoặc quá lớn.");
        var json = document.Trim().TrimStart('\uFEFF').TrimStart();
        if (!json.StartsWith('{'))
        {
            var blocks = Regex.Matches(json, @"(?m)^[ \t]*\x60\x60\x60([^\r\n]*)\r?$");
            if (blocks.Count != 2 || blocks[0].Groups[1].Value.Trim() != "json" ||
                blocks[1].Groups[1].Value.Trim() != "")
                throw new ProjectWriteException("Markdown cần đúng một khối JSON.");
            json = json[(blocks[0].Index + blocks[0].Length)..blocks[1].Index];
        }
        try
        {
            var data = JsonSerializer.Deserialize<RoadmapDocument>(json, Options);
            if (data is null || data.SchemaVersion != 1 || data.Phases.Length + data.Milestones.Length + data.Tasks.Length > 2000 ||
                data.Phases.Any(n => n is null) || data.Milestones.Any(n => n is null) ||
                data.Tasks.Any(n => n is null || string.IsNullOrWhiteSpace(n.Code)))
                throw new JsonException();
            return data with
            {
                Phases = data.Phases.Select(n => n with { Id = n.Id ?? Guid.NewGuid(), Title = n.Title.Trim() }).ToArray(),
                Milestones = data.Milestones.Select(n => n with { Id = n.Id ?? Guid.NewGuid(), Title = n.Title.Trim() }).ToArray(),
                Tasks = data.Tasks.Select(n => n with { Id = n.Id ?? Guid.NewGuid(), Title = n.Title.Trim(),
                    Code = n.Code.Trim().ToUpperInvariant(), Prerequisites = n.Prerequisites?.Order().ToArray() ?? [] }).ToArray()
            };
        }
        catch (JsonException error)
        {
            throw new ProjectWriteException($"Roadmap JSON v1 không hợp lệ tại {error.Path}.");
        }
    }

    public IEnumerable<RoadmapNode> Nodes() =>
        Phases.Select(n => new RoadmapNode(n.Id!.Value, "Phase", null, n.Title, n.Order, null, null, []))
        .Concat(Milestones.Select(n => new RoadmapNode(n.Id!.Value, "Milestone", n.PhaseId, n.Title, n.Order, null, null, [])))
        .Concat(Tasks.Select(n => new RoadmapNode(n.Id!.Value, "Task", n.MilestoneId, n.Title, n.Order,
            n.Code, n.Deadline, n.Prerequisites!)));
}

public sealed record RoadmapDelta(RoadmapNode? Before, RoadmapNode After, bool InvalidatesAcceptance = false);
public sealed record RoadmapProgress(Guid Id, string Title, int Accepted, int Total);
public sealed record RoadmapPreview(string Document, string Hash, long Revision, RoadmapDelta[] Changes,
    RoadmapNode[] CancellationProposals, RoadmapProgress[] Before, RoadmapProgress[] After, string Proof);
