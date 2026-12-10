using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
[Migration(Id)]
public sealed class ScopePlanSchema : Migration
{
    internal const string Id = "20261210000500_ScopePlanSchema";

    protected override void Up(MigrationBuilder migration)
    {
        migration.Sql("""
            CREATE TABLE plan_revision (
                id TEXT NOT NULL PRIMARY KEY,
                project_id TEXT NOT NULL REFERENCES project(id),
                version INTEGER NOT NULL CHECK(version > 0),
                parent_id TEXT,
                kind TEXT NOT NULL CHECK(kind IN ('Baseline','Current')),
                status TEXT NOT NULL CHECK(status IN ('Draft','Approved','Rejected')),
                reason TEXT NOT NULL CHECK(trim(reason) <> ''),
                created_at INTEGER NOT NULL,
                approved_at INTEGER,
                approved_by TEXT,
                UNIQUE(project_id,version), UNIQUE(id,project_id),
                FOREIGN KEY(parent_id,project_id) REFERENCES plan_revision(id,project_id),
                CHECK(status <> 'Approved' OR (approved_at IS NOT NULL AND approved_by IS NOT NULL))
            );
            CREATE INDEX ix_plan_revision_project_status ON plan_revision(project_id,status);

            CREATE TABLE plan_head (
                project_id TEXT NOT NULL PRIMARY KEY REFERENCES project(id),
                original_baseline_id TEXT,
                selected_baseline_id TEXT,
                current_plan_id TEXT,
                revision INTEGER NOT NULL DEFAULT 0 CHECK(revision >= 0),
                FOREIGN KEY(original_baseline_id,project_id) REFERENCES plan_revision(id,project_id),
                FOREIGN KEY(selected_baseline_id,project_id) REFERENCES plan_revision(id,project_id),
                FOREIGN KEY(current_plan_id,project_id) REFERENCES plan_revision(id,project_id)
            );
            CREATE TRIGGER plan_head_keep_original BEFORE UPDATE ON plan_head
            WHEN OLD.original_baseline_id IS NOT NULL AND NEW.original_baseline_id IS NOT OLD.original_baseline_id
            BEGIN SELECT RAISE(ABORT,'The original baseline is immutable'); END;
            CREATE TRIGGER plan_head_keep_baseline BEFORE DELETE ON plan_head
            WHEN OLD.original_baseline_id IS NOT NULL
            BEGIN SELECT RAISE(ABORT,'The original baseline is immutable'); END;

            CREATE TABLE plan_milestone (
                id TEXT NOT NULL PRIMARY KEY,
                plan_revision_id TEXT NOT NULL,
                project_id TEXT NOT NULL,
                milestone_id TEXT NOT NULL,
                start_date TEXT,
                due_date TEXT,
                due_exclusive INTEGER,
                timezone TEXT NOT NULL,
                weight_mode TEXT NOT NULL CHECK(weight_mode IN ('EffortMinutes','Points')),
                rollup_weight INTEGER CHECK(rollup_weight > 0),
                required INTEGER NOT NULL DEFAULT 1 CHECK(required IN (0,1)),
                acceptance_spec TEXT NOT NULL CHECK(json_valid(acceptance_spec)),
                FOREIGN KEY(plan_revision_id,project_id) REFERENCES plan_revision(id,project_id),
                FOREIGN KEY(milestone_id,project_id) REFERENCES milestone(id,project_id),
                UNIQUE(plan_revision_id,milestone_id), UNIQUE(id,project_id),
                CHECK(start_date IS NULL OR due_date IS NULL OR start_date <= due_date),
                CHECK((due_date IS NULL) = (due_exclusive IS NULL))
            );
            CREATE INDEX ix_plan_milestone_milestone_revision ON plan_milestone(milestone_id,plan_revision_id);

            CREATE TABLE plan_leaf (
                id TEXT NOT NULL PRIMARY KEY,
                plan_milestone_id TEXT NOT NULL,
                project_id TEXT NOT NULL,
                task_id TEXT NOT NULL,
                weight INTEGER CHECK(weight > 0),
                planned_completion_date TEXT,
                planned_completion_exclusive INTEGER,
                required INTEGER NOT NULL DEFAULT 1 CHECK(required IN (0,1)),
                deliverable_spec TEXT NOT NULL CHECK(json_valid(deliverable_spec)),
                FOREIGN KEY(plan_milestone_id,project_id) REFERENCES plan_milestone(id,project_id),
                FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id),
                UNIQUE(plan_milestone_id,task_id),
                CHECK((planned_completion_date IS NULL) = (planned_completion_exclusive IS NULL))
            );
            CREATE INDEX ix_plan_leaf_task ON plan_leaf(task_id);
            CREATE INDEX ix_plan_leaf_milestone_completion ON plan_leaf(plan_milestone_id,planned_completion_exclusive);

            CREATE TABLE baseline_mapping (
                id TEXT NOT NULL PRIMARY KEY,
                original_leaf_id TEXT NOT NULL REFERENCES plan_leaf(id),
                current_plan_id TEXT NOT NULL REFERENCES plan_revision(id),
                version INTEGER NOT NULL CHECK(version > 0),
                mode TEXT NOT NULL CHECK(mode IN ('ReplacementAll','Removed','Unchanged','Unknown')),
                reason TEXT NOT NULL CHECK(trim(reason) <> ''),
                approved_at INTEGER NOT NULL,
                approved_by TEXT NOT NULL,
                removed_acceptance_id TEXT REFERENCES acceptance(id),
                CHECK(mode = 'Removed' OR removed_acceptance_id IS NULL),
                UNIQUE(original_leaf_id,current_plan_id,version)
            );
            CREATE TABLE baseline_mapping_member (
                mapping_id TEXT NOT NULL REFERENCES baseline_mapping(id),
                replacement_leaf_id TEXT NOT NULL REFERENCES plan_leaf(id),
                PRIMARY KEY(mapping_id,replacement_leaf_id)
            );
            CREATE VIEW latest_baseline_mapping AS
            SELECT b.* FROM baseline_mapping b WHERE b.version = (
                SELECT max(v.version) FROM baseline_mapping v
                WHERE v.original_leaf_id = b.original_leaf_id AND v.current_plan_id = b.current_plan_id);
            """);

        ProtectApproved(migration, "plan_revision", "SELECT status FROM plan_revision WHERE id = ", "id", false);
        ProtectApproved(migration, "plan_milestone", "SELECT status FROM plan_revision WHERE id = ", "plan_revision_id", true);
        ProtectApproved(migration, "plan_leaf", """
            SELECT r.status FROM plan_milestone m JOIN plan_revision r ON r.id = m.plan_revision_id WHERE m.id =
            """, "plan_milestone_id", true);

        migration.Sql("""
            DROP VIEW milestone_acceptance_state;
            DROP VIEW effective_acceptance;
            -- Schema 7 never wrote a plan ID. Fail safely if a database contains an unexpected value.
            CREATE TEMP TABLE legacy_plan_reference_check(value INTEGER CHECK(value = 0));
            INSERT INTO legacy_plan_reference_check SELECT count(*) FROM acceptance WHERE plan_revision_id IS NOT NULL;
            DROP TABLE legacy_plan_reference_check;
            ALTER TABLE acceptance DROP COLUMN plan_revision_id;
            ALTER TABLE acceptance ADD COLUMN plan_revision_id TEXT REFERENCES plan_revision(id);
            CREATE INDEX ix_acceptance_plan_revision ON acceptance(plan_revision_id);

            CREATE VIEW effective_task_acceptance AS
            SELECT a.*, n.project_id FROM acceptance a JOIN work_node n ON n.id = a.node_id JOIN task t ON t.id = n.id
            WHERE n.kind = 'Task' AND n.retired_at IS NULL AND a.actor = 'Owner' AND trim(a.reason) <> ''
                AND t.status = 'Done' AND t.is_container = 0 AND t.acceptance_review_required = 0
                AND a.node_revision = t.revision
                AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id)
                AND NOT EXISTS (SELECT 1 FROM acceptance_invalidation i WHERE i.acceptance_id = a.id);

            CREATE VIEW plan_leaf_acceptance AS
            SELECT l.id AS leaf_id, a.id AS acceptance_id, a.accepted_at
            FROM plan_leaf l JOIN effective_task_acceptance a ON a.node_id = l.task_id
            WHERE EXISTS (SELECT 1 FROM acceptance_result r JOIN json_each(l.deliverable_spec, '$.Criteria') c
                ON r.criterion_revision_id = json_extract(c.value,'$.Id')
                WHERE r.acceptance_id = a.id AND r.result IN ('Pass','Attested'))
                AND NOT EXISTS (SELECT 1 FROM json_each(l.deliverable_spec, '$.Criteria') c
                    WHERE json_extract(c.value,'$.Mandatory') = 1 AND NOT EXISTS (
                        SELECT 1 FROM acceptance_result r WHERE r.acceptance_id = a.id
                            AND r.criterion_revision_id = json_extract(c.value,'$.Id') AND r.result IN ('Pass','Attested')));

            CREATE VIEW current_required_leaf AS
            SELECT m.milestone_id, l.task_id,
                EXISTS (SELECT 1 FROM plan_leaf_acceptance a WHERE a.leaf_id = l.id) AS accepted
            FROM plan_head h JOIN plan_milestone m ON m.plan_revision_id = h.current_plan_id
            JOIN plan_leaf l ON l.plan_milestone_id = m.id WHERE l.required = 1
            UNION ALL
            SELECT t.milestone_id, t.id,
                EXISTS (SELECT 1 FROM effective_task_acceptance a WHERE a.node_id = t.id)
            FROM task t JOIN work_node n ON n.id = t.id
            LEFT JOIN plan_head h ON h.project_id = t.project_id
            WHERE h.current_plan_id IS NULL AND t.milestone_id IS NOT NULL AND t.is_container = 0
                AND n.retired_at IS NULL AND NOT EXISTS (SELECT 1 FROM task child WHERE child.parent_task_id = t.id);

            CREATE VIEW milestone_ready_for_acceptance AS
            SELECT milestone_id FROM current_required_leaf GROUP BY milestone_id HAVING min(accepted) = 1;

            CREATE VIEW effective_acceptance AS
            SELECT * FROM effective_task_acceptance
            UNION ALL
            SELECT a.*, n.project_id FROM acceptance a JOIN work_node n ON n.id = a.node_id JOIN milestone m ON m.id = n.id
            LEFT JOIN plan_head h ON h.project_id = n.project_id
            WHERE n.kind = 'Milestone' AND n.retired_at IS NULL AND a.actor = 'Owner' AND trim(a.reason) <> ''
                AND m.acceptance_review_required = 0 AND a.node_revision = m.revision
                AND NOT EXISTS (SELECT 1 FROM acceptance_invalidation i WHERE i.acceptance_id = a.id)
                AND (h.current_plan_id IS NULL OR (
                    EXISTS (SELECT 1 FROM milestone_ready_for_acceptance ready WHERE ready.milestone_id = m.id)
                    AND EXISTS (
                        SELECT 1 FROM plan_milestone prior JOIN plan_milestone live ON live.milestone_id = prior.milestone_id
                        WHERE prior.milestone_id = m.id AND prior.plan_revision_id = a.plan_revision_id
                            AND live.plan_revision_id = h.current_plan_id
                            AND json_remove(prior.acceptance_spec,'$.CapturedAt','$.ScheduleException') =
                                json_remove(live.acceptance_spec,'$.CapturedAt','$.ScheduleException')
                            AND NOT EXISTS (
                                SELECT l.task_id, json_remove(l.deliverable_spec,'$.CapturedAt') FROM plan_leaf l
                                WHERE l.plan_milestone_id = prior.id AND l.required = 1
                                EXCEPT
                                SELECT l.task_id, json_remove(l.deliverable_spec,'$.CapturedAt') FROM plan_leaf l
                                WHERE l.plan_milestone_id = live.id AND l.required = 1)
                            AND NOT EXISTS (
                                SELECT l.task_id, json_remove(l.deliverable_spec,'$.CapturedAt') FROM plan_leaf l
                                WHERE l.plan_milestone_id = live.id AND l.required = 1
                                EXCEPT
                                SELECT l.task_id, json_remove(l.deliverable_spec,'$.CapturedAt') FROM plan_leaf l
                                WHERE l.plan_milestone_id = prior.id AND l.required = 1))));

            CREATE VIEW milestone_acceptance_state AS
            SELECT m.id, m.project_id, m.revision, CASE
                WHEN EXISTS (SELECT 1 FROM effective_acceptance a WHERE a.node_id = m.id) THEN 'Accepted'
                WHEN m.acceptance_review_required = 1 THEN 'ReviewRequired'
                WHEN EXISTS (SELECT 1 FROM milestone_ready_for_acceptance r WHERE r.milestone_id = m.id)
                    THEN 'PendingAcceptance'
                ELSE 'Incomplete' END AS state
            FROM milestone m JOIN work_node n ON n.id = m.id WHERE n.retired_at IS NULL;

            PRAGMA user_version = 8;
            """);
    }

    private static void ProtectApproved(MigrationBuilder migration, string table, string statusQuery, string key,
        bool protectInsert)
    {
        migration.Sql($"""
            CREATE TRIGGER {table}_approved_update BEFORE UPDATE ON {table}
            WHEN ({statusQuery} OLD.{key}) = 'Approved' OR ({statusQuery} NEW.{key}) = 'Approved'
            BEGIN SELECT RAISE(ABORT,'An approved plan is immutable'); END;
            CREATE TRIGGER {table}_approved_delete BEFORE DELETE ON {table}
            WHEN ({statusQuery} OLD.{key}) = 'Approved'
            BEGIN SELECT RAISE(ABORT,'An approved plan is immutable'); END;
            """);
        if (protectInsert)
        {
            migration.Sql($"""
                CREATE TRIGGER {table}_approved_insert BEFORE INSERT ON {table}
                WHEN ({statusQuery} NEW.{key}) = 'Approved'
                BEGIN SELECT RAISE(ABORT,'An approved plan is immutable'); END;
                """);
        }
    }

    protected override void Down(MigrationBuilder migration) =>
        throw new NotSupportedException("Restore a verified backup to downgrade a workspace database.");
}
