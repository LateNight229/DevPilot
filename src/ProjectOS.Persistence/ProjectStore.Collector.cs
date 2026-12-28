using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProjectOS.Application;
using ProjectOS.Domain;

namespace ProjectOS.Persistence;

internal sealed partial class ProjectReader
{
    public Task<CollectorSource[]> SourcesAsync(Guid workspace, Guid? project, CancellationToken token) =>
        QueryAsync(async db =>
        {
            var id = project?.ToString("D");
            return await db.Database.SqlQuery<CollectorSource>($"""
                SELECT s.id AS Id,p.id AS ProjectId,p.revision AS Revision,s.root AS Root,s.path AS Path,
                    s.enabled AS Enabled,s.trusted AS Trusted,s.hash AS Hash,s.error AS Error,s.read_at AS ReadAt,
                    s.length AS Length,s.modified AS Modified,s.prefix AS Prefix
                FROM dp11_source s JOIN project p ON p.id=s.project_id JOIN dp04_project d ON d.project_id=p.id
                WHERE p.workspace_id={workspace.ToString("D")} AND ({id} IS NULL OR p.id={id})
                    AND ( {id} IS NOT NULL OR (s.enabled=1 AND s.root=d.repo_path AND p.lifecycle='Active'))
                ORDER BY s.path
                """).ToArrayAsync(token);
        }, token);

    public Task<WorkEvidence[]> WorkEvidenceAsync(Guid workspace, Guid project, CancellationToken token) =>
        QueryAsync(db => WorkEvidenceAsync(db, workspace, project, token), token);

    private static Task<WorkEvidence[]> WorkEvidenceAsync(WorkspaceDbContext db, Guid workspace, Guid project,
        CancellationToken token) => db.Database.SqlQuery<WorkEvidence>($"""
            WITH evidence AS (
                SELECT o.task_id AS TaskId, o.event_at AS EventAt, o.read_at AS ReadAt,
                    o.executor AS Executor, o.started_at AS StartedAt, o.state AS State, o.result AS Result,
                    s.enabled AND s.error IS NULL AND s.root=d.repo_path AND p.lifecycle='Active' AS Available,
                    dense_rank() OVER (PARTITION BY o.task_id ORDER BY o.event_at DESC) AS position
                FROM dp11_observation o JOIN dp11_source s ON s.id=o.source_id JOIN project p ON p.id=s.project_id
                JOIN dp04_project d ON d.project_id=p.id
                WHERE p.id={project.ToString("D")} AND p.workspace_id={workspace.ToString("D")}
                    AND o.task_id IS NOT NULL AND o.result IN ('Applied','Unchanged','Observed','Conflict')
            )
            SELECT TaskId,EventAt,ReadAt,Executor,StartedAt,State,Result,Available
            FROM evidence WHERE position=1
            """).ToArrayAsync(token);

    public Task<Observation[]> ObservationsAsync(Guid workspace, Guid project, CancellationToken token) =>
        QueryAsync(db => db.Database.SqlQuery<Observation>($"""
            SELECT o.locator AS Locator,o.result AS Result,o.state AS State,o.task_id AS TaskId,
                o.event_at AS EventAt,o.read_at AS ReadAt,o.hash AS Hash,o.parser AS Parser,
                o.executor AS Executor,o.started_at AS StartedAt
            FROM dp11_observation o JOIN dp11_source s ON s.id=o.source_id JOIN project p ON p.id=s.project_id
            WHERE p.id={project.ToString("D")} AND p.workspace_id={workspace.ToString("D")}
            ORDER BY o.read_at DESC,o.rowid DESC LIMIT 100
            """).ToArrayAsync(token), token);
}

internal sealed partial class ProjectStore
{
    private async Task ConfigureAsync(ProjectSnapshot project, ConfigureSource config, CancellationToken token)
    {
        var root = project.Details.Profile?.RepoPath;
        if (!database.WebProjects || string.IsNullOrWhiteSpace(root) || !Path.IsPathFullyQualified(root) ||
            string.IsNullOrWhiteSpace(config.Path) || Path.IsPathRooted(config.Path) ||
            config.Path.Split('/', '\\').Any(s => s is "" or "." or "..") || config.Path.Contains(':'))
            throw new ProjectWriteException("Cần repo tuyệt đối và đường dẫn tương đối trong repo.");
        var path = config.Path.Replace('\\', '/');
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO dp11_source(id,project_id,root,path,enabled,trusted)
            VALUES ({Guid.NewGuid().ToString("D")},{project.Id.ToString("D")},{root},{path},{config.Enabled},{config.Trusted})
            ON CONFLICT(project_id,root,path) DO UPDATE SET enabled=excluded.enabled,trusted=excluded.trusted
            """, token);
    }

    private async Task<JsonElement> CollectAsync(CommitProjectChange command, ProjectSnapshot project,
        CollectSnapshot batch, long now, CancellationToken token)
    {
        var id = batch.SourceId.ToString("D");
        var projectId = project.Id.ToString("D");
        var root = project.Details.Profile?.RepoPath;
        var source = await db.Database.SqlQuery<SourceGuard>($"""
            SELECT trusted AS Trusted,hash AS Hash FROM dp11_source
            WHERE id={id} AND project_id={projectId} AND enabled=1 AND root={root}
            """).SingleOrDefaultAsync(token);
        if (!database.WebProjects || project.Lifecycle != ProjectLifecycle.Active ||
            source is null || source.Hash != batch.PreviousHash || batch.Events.Length > 1000)
            throw new ProjectWriteException("Nguồn hoặc revision đã thay đổi.");

        var applied = 0;
        var newEvents = 0;
        var accepted = 0;
        var leaves = project.Leaves!.ToDictionary(t => t.Id);
        foreach (var item in batch.Events)
        {
            var hashes = await db.Database.SqlQuery<string>($"""
                SELECT hash AS Value FROM dp11_observation WHERE source_id={id} AND event_key={item.Key}
                """).ToListAsync(token);
            if (hashes.Contains(item.Hash)) continue;
            newEvents++;
            var matches = project.Roadmap!.Where(n => n.Kind == "Task" &&
                (item.TaskId is not null || item.Code is not null) &&
                (item.TaskId is null || n.Id == item.TaskId) &&
                (item.Code is null || string.Equals(item.Code,n.Code,StringComparison.OrdinalIgnoreCase))).ToArray();
            var task = item.ProjectId == project.Id && matches.Length == 1 ? matches[0].Id : (Guid?)null;
            var key = task?.ToString("D");
            var result = item.Error ?? (hashes.Count > 0 ? "Conflict" : task is null ? "Mapping" :
                !source.Trusted || item.At is null ? "Observed" : "Pending");
            if (result == "Pending")
            {
                var last = await db.Database.SqlQuery<long>($"""
                    SELECT coalesce(max(event_at),0) AS Value FROM dp11_observation
                    WHERE task_id={key} AND result IN ('Applied','Unchanged')
                    """).SingleAsync(token);
                var owner = await db.Database.SqlQuery<long>($"""
                    SELECT coalesce(max(occurred_at),0) AS Value FROM audit_event
                    WHERE entity_kind='Task' AND entity_id={key} AND source='Local' AND operation<>'AddActivityNote'
                    """).SingleAsync(token);
                if (item.At > now || item.At <= owner || item.At < last) result = "Stale";
                else if (item.At == last) result = "Conflict";
                else if (!leaves.TryGetValue(task!.Value, out var leaf)) result = "Protected";
                else
                {
                    if (item.State == "Done" && batch.Parser == ".jsonl/1" && item.OwnerConfirmed &&
                        !string.IsNullOrWhiteSpace(item.EvidenceRef) &&
                        leaf is { State: "Review", Blocker: null, Dependencies.Length: 0 })
                    {
                        var before = project with { Leaves = leaves.Values.ToArray() };
                        var decision = new TaskDecision(leaf.Id, "Accept", true,
                            $"Owner confirmed via JSONL ({item.Locator})", item.EvidenceRef);
                        await DecideAsync(before, decision, command.Request.DeviceId.ToString("D"), now, token);
                        accepted++;
                        applied++;
                        leaves[leaf.Id] = leaf with { State = "Done", AcceptedAt = now };
                        foreach (var dependent in leaves.Values.Where(t => t.Dependencies.Contains(leaf.Code)).ToArray())
                            leaves[dependent.Id] = dependent with { Dependencies = dependent.Dependencies.Except([leaf.Code]).ToArray() };
                        var original = leaf;
                        var after = project with { Revision = project.Revision + accepted, Leaves = leaves.Values.ToArray() };
                        var updated = leaves[leaf.Id];
                        var diff = JsonSerializer.Serialize(new { operation = "Accept", entity = leaf.Id,
                            Before = original, After = new { Task = updated, decision.EvidenceRef } });
                        var request = command.Request;
                        var device = request.DeviceId.ToString("D");
                        await RecordScopeAsync(before, after, device, now, decision.Reason, diff, token);
                        await db.Database.ExecuteSqlInterpolatedAsync($"""
                            INSERT INTO audit_event(id,workspace_id,device_id,command_id,correlation_id,actor,source,
                                entity_kind,entity_id,operation,occurred_at,recorded_at,before_json,after_json,reason)
                            VALUES ({Guid.NewGuid().ToString("D")},{request.WorkspaceId.ToString("D")},{device},
                                {command.CommandId.ToString("D")},{request.CorrelationId.ToString("D")},'Owner',{id},
                                'Task',{leaf.Id.ToString("D")},'Accept',{now},{now},{JsonSerializer.Serialize(original)},
                                {JsonSerializer.Serialize(new { Task = updated, decision.EvidenceRef })},{decision.Reason})
                            """, token);
                        result = "Applied";
                    }
                    else
                    {
                        result = await ApplyObservationAsync(command, id, item, leaf, now, token);
                    }
                    if (result == "Applied" && item.State != "Done")
                    {
                        applied++;
                        leaves[leaf.Id] = leaf with
                        {
                            State = item.State is "In Progress" or "Review" ? item.State : leaf.State,
                            Blocker = item.State == "Blocked" ? "Collector" : item.State == "Unblocked" ? null : leaf.Blocker
                        };
                    }
                }
            }
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO dp11_observation(source_id,event_key,hash,locator,parser,task_id,event_at,read_at,
                    result,state,executor,started_at)
                VALUES ({id},{item.Key},{item.Hash},{item.Locator},{batch.Parser},{key},{item.At},{now},
                    {result},{item.State},{item.Executor},{item.StartedAt})
                """, token);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE dp11_source SET hash={batch.Hash},error={batch.Error},read_at={now},
                length={batch.Length},modified={batch.Modified},prefix={batch.Prefix} WHERE id={id};
            UPDATE project SET updated_at={now},revision=revision+{Math.Max(1, accepted)} WHERE id={projectId} AND {applied}>0;
            UPDATE workspace SET revision=revision+1 WHERE id={project.WorkspaceId.ToString("D")};
            """, token);
        return JsonSerializer.SerializeToElement(new { Applied = applied, NewEvents = newEvents });
    }

    private sealed record SourceGuard(bool Trusted, string? Hash);

    private async Task<string> ApplyObservationAsync(CommitProjectChange command, string source, SourceEvent item,
        ProjectLeaf leaf, long now, CancellationToken token)
    {
        if (leaf.State is not ("To Do" or "In Progress" or "Review") ||
            item.State is not ("In Progress" or "Review" or "Blocked" or "Unblocked"))
            return "Protected";
        var key = leaf.Id.ToString("D");
        var state = leaf.State;
        var blocker = leaf.Blocker;
        if (item.State == "Blocked")
        {
            if (blocker is not null) return "Unchanged";
            blocker = "Collector";
        }
        else if (item.State == "Unblocked")
        {
            if (blocker is null) return "Unchanged";
            var owned = await db.Database.SqlQuery<int>($"""
                SELECT count(*) AS Value FROM audit_event WHERE id=(
                    SELECT id FROM audit_event WHERE entity_id={key} AND operation IN ('Block','Unblock','Blocked','Unblocked')
                    ORDER BY rowid DESC LIMIT 1) AND source={source} AND operation='Blocked'
                """).SingleAsync(token);
            if (owned != 1) return "Conflict";
            blocker = null;
        }
        else
        {
            if (state == item.State) return "Unchanged";
            if (blocker is not null || leaf.Dependencies.Length != 0 || state == "Review") return "Conflict";
            state = item.State;
        }
        await SetTaskAsync(key, state, leaf.ContentRevision, token);
        var before = JsonSerializer.Serialize(leaf);
        var after = JsonSerializer.Serialize(new { Task = leaf with { State = state, Blocker = blocker } });
        var request = command.Request;
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE dp07_task SET blocker={blocker} WHERE task_id={key};
            UPDATE dp04_project SET next_task_id=NULL WHERE next_task_id={key} AND {state}<>'To Do';
            INSERT INTO audit_event(id,workspace_id,device_id,command_id,correlation_id,actor,source,
                entity_kind,entity_id,operation,occurred_at,recorded_at,before_json,after_json,reason)
            VALUES ({Guid.NewGuid().ToString("D")},{request.WorkspaceId.ToString("D")},{request.DeviceId.ToString("D")},
                {command.CommandId.ToString("D")},{request.CorrelationId.ToString("D")},'Collector',{source},
                'Task',{key},{item.State},{item.At},{now},{before},{after},{item.Locator});
            """, token);
        return "Applied";
    }
}
