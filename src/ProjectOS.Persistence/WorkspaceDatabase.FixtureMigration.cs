using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace ProjectOS.Persistence;

public sealed partial class WorkspaceDatabase
{
    public static string MigrateFixture(string backup, Guid workspaceId)
    {
        var manifest = ReadManifest(backup);
        if (manifest.SchemaVersion != SchemaVersion || manifest.WorkspaceId != workspaceId)
            throw new InvalidDataException("Expected verified v8 fixture.");
        var output = Directory.CreateTempSubdirectory("DevPilot-DP03-").FullName;
        var copy = Path.Combine(output, DatabaseFile);
        CopyVerified(backup, manifest, copy);
        ApplyFixtureMigration(copy, manifest.Sha256);
        return output;
    }

    public static (Guid Workspace, Guid Device) ReadWebIdentity(string copy)
    {
        using var db = Open(copy, SqliteOpenMode.ReadOnly);
        using var command = db.CreateCommand();
        command.CommandText = """
            SELECT w.id,d.id FROM workspace w JOIN device d ON d.workspace_id=w.id WHERE d.revoked_at IS NULL
            """;
        using var rows = command.ExecuteReader();
        if (!rows.Read()) throw new InvalidDataException("Missing local device.");
        var result = (Guid.Parse(rows.GetString(0)), Guid.Parse(rows.GetString(1)));
        if (rows.Read()) throw new InvalidDataException("Ambiguous local device.");
        return result;
    }

    public static void PrepareWebCopy(string copy)
    {
        using var db = Open(copy, SqliteOpenMode.ReadWrite);
        using var transaction = db.BeginTransaction();
        if (!Equals(Scalar(db, "PRAGMA user_version"), 9L) ||
            !Equals(Scalar(db, "SELECT count(*) FROM dp03_source"), 1L))
            throw new UnsupportedWorkspaceSchemaException();
        using var command = db.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS dp04_project(
                project_id TEXT PRIMARY KEY REFERENCES project(id), scope TEXT,
                priority INTEGER NOT NULL CHECK(priority BETWEEN 1 AND 5), repo_path TEXT,
                deadline TEXT, next_task_id TEXT REFERENCES dp03_task(id));
            UPDATE dp03_task SET state='Review'
                WHERE reason='PendingEvidenceReview' AND state IS NULL;
            """;
        command.ExecuteNonQuery();
        if (Equals(Scalar(db, "SELECT count(*) FROM sqlite_schema WHERE name='dp05_node'"), 0L))
        {
            command.CommandText = RoadmapSchema;
            command.ExecuteNonQuery();
        }
        command.CommandText = WebAcceptanceSchema;
        command.ExecuteNonQuery();
        new WorkspaceDatabase(copy) { WebProjects = true }
            .CheckProjectSchemaAsync(db, transaction, CancellationToken.None).GetAwaiter().GetResult();
        if (!Equals(Scalar(db, "PRAGMA integrity_check"), "ok") ||
            Scalar(db, "PRAGMA foreign_key_check") is not null)
            throw new InvalidDataException("Invalid DevPilot copy.");
        transaction.Commit();
    }

    internal static void ApplyFixtureMigration(string copy, string sourceHash, Action? beforeCommit = null)
    {
        var matchesArchive = Hash(copy) == sourceHash;
        using var db = Open(copy, SqliteOpenMode.ReadWrite);
        using var transaction = db.BeginTransaction();
        var version = (long)Scalar(db, "PRAGMA user_version")!;
        if (version == SchemaVersion)
        {
            if (!matchesArchive)
                throw new InvalidDataException("Fixture differs from archive.");
            db.CreateFunction("split_id", (string phase) =>
            {
                var bytes = SHA256.HashData(Encoding.UTF8.GetBytes("DevPilot.Milestone:" + Guid.Parse(phase)));
                bytes[6] = (byte)((bytes[6] & 15) | 128);
                bytes[8] = (byte)((bytes[8] & 63) | 128);
                return new Guid(bytes.AsSpan(0, 16), bigEndian: true).ToString("D");
            });
            using var command = db.CreateCommand();
            command.CommandText = MappingSql;
            command.ExecuteNonQuery();
            command.CommandText = "INSERT INTO dp03_source VALUES ($hash)";
            command.Parameters.AddWithValue("$hash", sourceHash);
            command.ExecuteNonQuery();
            beforeCommit?.Invoke();
        }
        else if (version != 9 || !Equals(Scalar(db, "SELECT sha256 FROM dp03_source"), sourceHash))
            throw new InvalidDataException("Unexpected fixture version or source.");

        if (!Equals(Scalar(db, "PRAGMA integrity_check"), "ok") ||
            Scalar(db, "PRAGMA foreign_key_check") is not null ||
            !Equals(Scalar(db, "SELECT count(*) FROM task"), Scalar(db, "SELECT count(*) FROM dp03_task")))
            throw new InvalidDataException("Invalid migration result.");
        transaction.Commit();
        WriteMapping(db, Path.Combine(Path.GetDirectoryName(copy)!, "mapping.jsonl"));
    }

    private static void WriteMapping(SqliteConnection db, string file)
    {
        using var command = db.CreateCommand();
        command.CommandText = """
            SELECT json_object('source',sha256,'version',9) FROM dp03_source
            UNION ALL SELECT json_object('project',id,'state',lifecycle,'reason',
                CASE WHEN lifecycle='Draft' THEN 'PendingOwner' ELSE 'Preserved' END) FROM project
            UNION ALL SELECT json_object('oldMilestone',old_id,'phase',phase_id,'milestone',id,
                'reason',CASE WHEN phase_id IS NULL THEN 'Direct' ELSE 'PhaseSplit' END) FROM dp03_milestone
            UNION ALL SELECT json_object('task',t.id,'oldMilestone',t.old_id,'milestone',t.milestone_id,
                'oldState',s.status,'state',t.state,'reason',t.reason,'acceptance',t.acceptance_id)
                FROM dp03_task t JOIN task s ON s.id=t.id
            UNION ALL SELECT json_object('dependency',d.id,'reason','ContainerDependency')
                FROM dependency d JOIN dp03_task t ON t.id IN (d.prerequisite_node_id,d.dependent_node_id)
                WHERE d.retired_at IS NULL AND t.reason='Container'
            UNION ALL SELECT json_object('project',h.project_id,'B0',h.original_baseline_id,
                'leaf',l.id,'task',l.task_id,'weight',l.weight)
                FROM plan_head h JOIN plan_milestone m ON m.plan_revision_id=h.original_baseline_id
                JOIN plan_leaf l ON l.plan_milestone_id=m.id
            UNION ALL SELECT json_object('project',p.id,'leaves',count(t.id),
                'cancelled',count(CASE WHEN s.status='Cancelled' THEN 1 END),
                'accepted',count(t.acceptance_id))
                FROM project p LEFT JOIN dp03_task t ON t.project_id=p.id AND t.reason<>'Container'
                LEFT JOIN task s ON s.id=t.id
                GROUP BY p.id
            """;
        using var rows = command.ExecuteReader();
        var temporary = file + "." + Guid.NewGuid().ToString("N");
        using (var writer = File.CreateText(temporary))
            while (rows.Read()) writer.WriteLine(rows.GetString(0));
        File.Move(temporary, file, overwrite: true);
    }

    private const string MappingSql = """
        CREATE TABLE dp03_source(sha256 TEXT NOT NULL);
        CREATE TABLE dp03_phase(
            id TEXT PRIMARY KEY REFERENCES phase(id), project_id TEXT NOT NULL REFERENCES project(id),
            title TEXT NOT NULL, sort_order INTEGER NOT NULL);
        INSERT INTO dp03_phase
            SELECT p.id,m.project_id,p.name,p.sort_order FROM phase p JOIN milestone m ON m.id=p.milestone_id;
        CREATE TABLE dp03_milestone(
            id TEXT PRIMARY KEY, project_id TEXT NOT NULL REFERENCES project(id),
            old_id TEXT NOT NULL REFERENCES milestone(id), phase_id TEXT UNIQUE REFERENCES dp03_phase(id),
            title TEXT NOT NULL);
        INSERT INTO dp03_milestone SELECT id,project_id,id,NULL,title FROM milestone;
        INSERT INTO dp03_milestone
            SELECT split_id(p.id),p.project_id,old.milestone_id,p.id,m.title
            FROM dp03_phase p JOIN phase old ON old.id=p.id JOIN milestone m ON m.id=old.milestone_id;
        CREATE TABLE dp03_task(
            id TEXT PRIMARY KEY REFERENCES task(id), project_id TEXT NOT NULL REFERENCES project(id),
            old_id TEXT REFERENCES milestone(id), milestone_id TEXT REFERENCES dp03_milestone(id),
            state TEXT, reason TEXT NOT NULL, acceptance_id TEXT REFERENCES acceptance(id));
        CREATE TEMP VIEW eligible AS
            SELECT a.node_id, min(a.id) acceptance_id FROM effective_task_acceptance a
            WHERE (SELECT count(*) FROM effective_task_acceptance other WHERE other.node_id=a.node_id)=1
            AND EXISTS (
                SELECT 1 FROM acceptance_result r JOIN json_each(r.evidence_refs) ref
                JOIN evidence e ON e.id=json_extract(ref.value,'$.EvidenceId') AND e.node_id=a.node_id
                WHERE r.acceptance_id=a.id AND r.result IN ('Pass','Attested')
                  AND json_extract(ref.value,'$.Verified')=1
                  AND e.verification_state='Verified' AND e.invalidated_at IS NULL AND trim(e.safe_ref)<>'')
            GROUP BY a.node_id HAVING count(*)=1;
        INSERT INTO dp03_task
            WITH classified AS (
                SELECT t.*,m.id target,a.acceptance_id,CASE
                    WHEN t.is_container=1 OR EXISTS(SELECT 1 FROM task c WHERE c.parent_task_id=t.id) THEN 'Container'
                    WHEN t.milestone_id IS NULL THEN 'MissingMilestone'
                    WHEN t.status='Done' AND a.acceptance_id IS NULL THEN 'PendingEvidenceReview'
                    WHEN t.status='Blocked' THEN 'PendingBlockedColumn'
                    WHEN t.status='Done' THEN 'VerifiedOwner'
                    ELSE 'Preserved' END reason
                FROM task t LEFT JOIN eligible a ON a.node_id=t.id
                LEFT JOIN dp03_milestone m ON m.old_id=t.milestone_id AND m.phase_id IS t.phase_id)
            SELECT id,project_id,milestone_id,target,CASE
                WHEN reason='PendingEvidenceReview' THEN 'Review'
                WHEN reason IN ('Container','MissingMilestone','PendingBlockedColumn') THEN NULL
                WHEN status IN ('Backlog','Ready') THEN 'To Do'
                WHEN status='InReview' THEN 'Review' ELSE status END,
                reason,CASE WHEN reason='VerifiedOwner' THEN acceptance_id END FROM classified;
        PRAGMA user_version=9;
        """;
}
