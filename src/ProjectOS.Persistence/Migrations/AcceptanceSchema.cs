using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
[Migration(Id)]
public sealed class AcceptanceSchema : Migration
{
    internal const string Id = "20261210000400_AcceptanceSchema";

    protected override void Up(MigrationBuilder migration) => migration.Sql("""
        ALTER TABLE acceptance ADD COLUMN plan_revision_id TEXT;
        CREATE TABLE acceptance_result (
            id TEXT NOT NULL PRIMARY KEY,
            acceptance_id TEXT NOT NULL REFERENCES acceptance(id),
            criterion_revision_id TEXT NOT NULL REFERENCES criterion_revision(id),
            result TEXT NOT NULL CHECK(result IN ('Pass','Fail','Attested','NotApplicable')),
            attestation TEXT,
            evidence_refs TEXT NOT NULL CHECK(json_valid(evidence_refs) AND json_type(evidence_refs) = 'array'),
            recorded_at INTEGER NOT NULL,
            UNIQUE(acceptance_id,criterion_revision_id),
            CHECK(result <> 'Attested' OR attestation IS NOT NULL)
        );
        CREATE VIEW current_criterion_revision AS
        SELECT c.node_id, r.* FROM criterion c JOIN criterion_revision r ON r.criterion_id = c.id
        WHERE c.retired_at IS NULL
            AND r.version = (SELECT max(latest.version) FROM criterion_revision latest WHERE latest.criterion_id = c.id);

        CREATE VIEW effective_acceptance AS
        SELECT a.*, n.project_id FROM acceptance a JOIN work_node n ON n.id = a.node_id
        LEFT JOIN task t ON t.id = n.id
        LEFT JOIN milestone m ON m.id = n.id
        WHERE n.retired_at IS NULL AND a.actor = 'Owner' AND trim(a.reason) <> ''
            AND NOT EXISTS (SELECT 1 FROM acceptance_invalidation i WHERE i.acceptance_id = a.id)
            AND ((n.kind = 'Task' AND t.status = 'Done' AND t.is_container = 0
                  AND t.acceptance_review_required = 0 AND a.node_revision = t.revision
                  AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id))
              OR (n.kind = 'Milestone' AND m.acceptance_review_required = 0 AND a.node_revision = m.revision));

        CREATE VIEW milestone_acceptance_state AS
        SELECT m.id, m.project_id, m.revision, CASE
            WHEN m.acceptance_review_required = 1 THEN 'ReviewRequired'
            WHEN EXISTS (SELECT 1 FROM effective_acceptance a WHERE a.node_id = m.id) THEN 'Accepted'
            WHEN EXISTS (SELECT 1 FROM task t JOIN work_node n ON n.id = t.id
                WHERE t.milestone_id = m.id AND n.retired_at IS NULL AND t.is_container = 0)
                AND NOT EXISTS (SELECT 1 FROM task t JOIN work_node n ON n.id = t.id
                    WHERE t.milestone_id = m.id AND n.retired_at IS NULL AND t.is_container = 0
                        AND NOT EXISTS (SELECT 1 FROM effective_acceptance a WHERE a.node_id = t.id))
                THEN 'PendingAcceptance'
            ELSE 'Incomplete' END AS state
        FROM milestone m JOIN work_node n ON n.id = m.id WHERE n.retired_at IS NULL;

        PRAGMA user_version = 7;
        """);

    protected override void Down(MigrationBuilder migration) =>
        throw new NotSupportedException("Restore a verified backup to downgrade a workspace database.");
}
