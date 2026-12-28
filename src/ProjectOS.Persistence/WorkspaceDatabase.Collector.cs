namespace ProjectOS.Persistence;

public sealed partial class WorkspaceDatabase
{
    private const string CollectorSchema = """
        CREATE TABLE IF NOT EXISTS dp11_source(
            id TEXT PRIMARY KEY, project_id TEXT NOT NULL REFERENCES project(id),
            root TEXT NOT NULL, path TEXT NOT NULL COLLATE NOCASE,
            enabled INTEGER NOT NULL, trusted INTEGER NOT NULL,
            hash TEXT, error TEXT, read_at INTEGER, length INTEGER NOT NULL DEFAULT 0,
            modified INTEGER NOT NULL DEFAULT 0, prefix TEXT,
            UNIQUE(project_id,root,path));
        CREATE TABLE IF NOT EXISTS dp11_observation(
            source_id TEXT NOT NULL REFERENCES dp11_source(id), event_key TEXT NOT NULL,
            hash TEXT NOT NULL, locator TEXT NOT NULL, parser TEXT NOT NULL,
            task_id TEXT REFERENCES dp05_node(id), event_at INTEGER, read_at INTEGER NOT NULL,
            result TEXT NOT NULL, state TEXT, executor TEXT, started_at INTEGER,
            PRIMARY KEY(source_id,event_key,hash));
        CREATE INDEX IF NOT EXISTS ix_dp11_task ON dp11_observation(task_id,event_at);
        """;
}
