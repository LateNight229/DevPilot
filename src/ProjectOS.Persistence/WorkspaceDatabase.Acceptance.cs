using Microsoft.Data.Sqlite;

namespace ProjectOS.Persistence;

public sealed partial class WorkspaceDatabase
{
    private const string WebTaskSchema = """
        CREATE TABLE IF NOT EXISTS dp07_task(
            task_id TEXT PRIMARY KEY REFERENCES dp05_node(id),
            content_revision INTEGER NOT NULL CHECK(content_revision>=0),
            state TEXT NOT NULL CHECK(state IN ('To Do','In Progress','Review','Done','Cancelled')),
            blocker TEXT CHECK(blocker IS NULL OR length(trim(blocker))>0));
        """;

    private const string WebAcceptanceSchema = WebTaskSchema + """
        CREATE TABLE IF NOT EXISTS dp07_acceptance(
            id TEXT PRIMARY KEY, task_id TEXT NOT NULL REFERENCES dp05_node(id),
            content_revision INTEGER NOT NULL, owner_id TEXT NOT NULL REFERENCES device(id),
            accepted_at INTEGER NOT NULL, evidence_ref TEXT NOT NULL CHECK(trim(evidence_ref)<>''),
            invalidated_at INTEGER, invalidation_reason TEXT,
            CHECK((invalidated_at IS NULL)=(invalidation_reason IS NULL)));
        CREATE UNIQUE INDEX IF NOT EXISTS dp07_effective ON dp07_acceptance(task_id)
            WHERE invalidated_at IS NULL;
        CREATE TABLE IF NOT EXISTS dp07_scope(
            id TEXT PRIMARY KEY, project_id TEXT NOT NULL REFERENCES project(id),
            parent_id TEXT REFERENCES dp07_scope(id), revision INTEGER NOT NULL,
            snapshot TEXT NOT NULL, diff TEXT NOT NULL, before_counts TEXT NOT NULL, after_counts TEXT NOT NULL,
            reason TEXT NOT NULL, approved_by TEXT NOT NULL REFERENCES device(id), approved_at INTEGER NOT NULL,
            UNIQUE(project_id,revision));
        """;
    private static void UpgradeWebTasks(SqliteConnection connection)
    {
        if (Equals(Scalar(connection, "SELECT count(*) FROM pragma_table_info('dp07_task') WHERE name='blocker'"), 1L))
            return;

        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "ALTER TABLE dp07_task RENAME TO dp07_task_v1;" + WebTaskSchema + """
            INSERT INTO dp07_task(task_id,content_revision,state)
                SELECT task_id,content_revision,state FROM dp07_task_v1;
            DROP TABLE dp07_task_v1;
            """;
        command.ExecuteNonQuery();
        transaction.Commit();
    }
}
