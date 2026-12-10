using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
[Migration(Id)]
public sealed class DependencyReadinessSchema : Migration
{
    internal const string Id = "20261210000300_DependencyReadinessSchema";

    protected override void Up(MigrationBuilder migration) => migration.Sql("""
        ALTER TABLE milestone ADD COLUMN acceptance_review_required INTEGER NOT NULL DEFAULT 0
            CHECK(acceptance_review_required IN (0,1));

        CREATE TABLE dependency (
            id TEXT NOT NULL PRIMARY KEY,
            prerequisite_node_id TEXT NOT NULL REFERENCES work_node(id),
            dependent_node_id TEXT NOT NULL REFERENCES work_node(id),
            created_at INTEGER NOT NULL,
            retired_at INTEGER,
            reason TEXT,
            CHECK(prerequisite_node_id <> dependent_node_id)
        );
        CREATE UNIQUE INDEX ux_dependency_active ON dependency(prerequisite_node_id,dependent_node_id)
            WHERE retired_at IS NULL;
        CREATE INDEX ix_dependency_dependent ON dependency(dependent_node_id,retired_at);
        CREATE INDEX ix_dependency_prerequisite ON dependency(prerequisite_node_id,retired_at);

        CREATE TABLE criterion (
            id TEXT NOT NULL PRIMARY KEY,
            node_id TEXT NOT NULL REFERENCES work_node(id),
            code TEXT NOT NULL,
            retired_at INTEGER,
            UNIQUE(node_id,code),
            UNIQUE(id,node_id)
        );
        CREATE TABLE criterion_revision (
            id TEXT NOT NULL PRIMARY KEY,
            criterion_id TEXT NOT NULL REFERENCES criterion(id),
            version INTEGER NOT NULL CHECK(version > 0),
            statement TEXT NOT NULL,
            mandatory INTEGER NOT NULL DEFAULT 1 CHECK(mandatory IN (0,1)),
            created_at INTEGER NOT NULL,
            reason TEXT,
            UNIQUE(criterion_id,version),
            UNIQUE(id,criterion_id)
        );

        CREATE TABLE acceptance (
            id TEXT NOT NULL PRIMARY KEY,
            node_id TEXT NOT NULL REFERENCES work_node(id),
            node_revision INTEGER NOT NULL CHECK(node_revision >= 0),
            accepted_at INTEGER NOT NULL,
            actor TEXT NOT NULL,
            reason TEXT NOT NULL,
            command_id TEXT NOT NULL,
            UNIQUE(command_id,node_id),
            UNIQUE(id,node_id)
        );
        CREATE INDEX ix_acceptance_node ON acceptance(node_id,accepted_at);
        CREATE TABLE acceptance_invalidation (
            id TEXT NOT NULL PRIMARY KEY,
            acceptance_id TEXT NOT NULL REFERENCES acceptance(id),
            reason TEXT NOT NULL,
            invalidated_at INTEGER NOT NULL,
            actor TEXT NOT NULL,
            command_id TEXT NOT NULL,
            UNIQUE(acceptance_id,command_id)
        );

        CREATE TABLE blocker (
            id TEXT NOT NULL PRIMARY KEY,
            node_id TEXT NOT NULL REFERENCES work_node(id),
            kind TEXT NOT NULL,
            summary TEXT NOT NULL,
            severity TEXT NOT NULL,
            next_action TEXT,
            next_review_date TEXT,
            opened_at INTEGER NOT NULL,
            resolved_at INTEGER,
            resolution TEXT,
            revision INTEGER NOT NULL DEFAULT 0,
            CHECK(resolved_at IS NULL OR resolution IS NOT NULL)
        );
        CREATE INDEX ix_blocker_node ON blocker(node_id,resolved_at);
        CREATE TABLE action_item (
            id TEXT NOT NULL PRIMARY KEY,
            project_id TEXT NOT NULL REFERENCES project(id),
            target_node_id TEXT NOT NULL REFERENCES work_node(id),
            kind TEXT NOT NULL,
            issue_key TEXT NOT NULL,
            title TEXT NOT NULL,
            estimate_minutes INTEGER NOT NULL CHECK(estimate_minutes > 0),
            status TEXT NOT NULL CHECK(status IN ('Open','InProgress','Done','Cancelled')),
            outcome TEXT,
            next_review_date TEXT,
            created_at INTEGER NOT NULL,
            closed_at INTEGER,
            revision INTEGER NOT NULL DEFAULT 0,
            FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id),
            FOREIGN KEY(target_node_id,project_id) REFERENCES work_node(id,project_id)
        );
        CREATE UNIQUE INDEX ux_action_open_issue ON action_item(project_id,issue_key) WHERE closed_at IS NULL;
        CREATE INDEX ix_action_project_status ON action_item(project_id,status);
        CREATE TABLE evidence (
            id TEXT NOT NULL PRIMARY KEY,
            node_id TEXT NOT NULL REFERENCES work_node(id),
            kind TEXT NOT NULL,
            safe_ref TEXT NOT NULL,
            content_hash TEXT,
            verification_state TEXT NOT NULL,
            recorded_at INTEGER NOT NULL,
            verified_at INTEGER,
            invalidated_at INTEGER
        );
        CREATE INDEX ix_evidence_node ON evidence(node_id,verification_state);
        PRAGMA user_version = 6;
        """);

    protected override void Down(MigrationBuilder migration) =>
        throw new NotSupportedException("Restore a verified backup to downgrade a workspace database.");
}
