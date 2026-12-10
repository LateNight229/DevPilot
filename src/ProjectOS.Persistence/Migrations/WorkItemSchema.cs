using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
[Migration(Id)]
public sealed class WorkItemSchema : Migration
{
    internal const string Id = "20261210000200_WorkItemSchema";

    protected override void Up(MigrationBuilder migration) => migration.Sql("""
        CREATE TABLE work_node (
          id TEXT NOT NULL PRIMARY KEY,
          project_id TEXT NOT NULL REFERENCES project(id),
          kind TEXT NOT NULL CHECK(kind IN ('Milestone','Task','Action')),
          created_at INTEGER NOT NULL,
          retired_at INTEGER,
          UNIQUE(id,project_id)
        );
        CREATE INDEX ix_work_node_project_kind ON work_node(project_id,kind);

        CREATE TABLE milestone (
          id TEXT NOT NULL PRIMARY KEY,
          project_id TEXT NOT NULL,
          goal_id TEXT,
          code TEXT NOT NULL,
          title TEXT NOT NULL,
          deliverable TEXT,
          revision INTEGER NOT NULL DEFAULT 0,
          UNIQUE(id,project_id),
          UNIQUE(project_id,code),
          FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id),
          FOREIGN KEY(goal_id,project_id) REFERENCES goal(id,project_id)
        );
        CREATE TABLE phase (
          id TEXT NOT NULL PRIMARY KEY,
          milestone_id TEXT NOT NULL REFERENCES milestone(id),
          name TEXT NOT NULL,
          sort_order INTEGER NOT NULL DEFAULT 0,
          retired_at INTEGER,
          UNIQUE(id,milestone_id)
        );
        CREATE INDEX ix_phase_milestone ON phase(milestone_id);

        CREATE TABLE task (
          id TEXT NOT NULL PRIMARY KEY,
          project_id TEXT NOT NULL,
          milestone_id TEXT,
          phase_id TEXT,
          parent_task_id TEXT,
          code TEXT NOT NULL,
          title TEXT NOT NULL,
          is_container INTEGER NOT NULL DEFAULT 0 CHECK(is_container IN (0,1)),
          status TEXT NOT NULL CHECK(status IN ('Backlog','Ready','InProgress','Blocked','InReview','Done','Cancelled')),
          goal TEXT,
          scope TEXT,
          input_spec TEXT,
          output_spec TEXT,
          next_action TEXT,
          estimate_minutes INTEGER CHECK(estimate_minutes >= 0),
          remaining_minutes INTEGER CHECK(remaining_minutes >= 0),
          dependency_reviewed INTEGER NOT NULL DEFAULT 0 CHECK(dependency_reviewed IN (0,1)),
          readiness_confirmed_revision INTEGER,
          acceptance_review_required INTEGER NOT NULL DEFAULT 0 CHECK(acceptance_review_required IN (0,1)),
          created_at INTEGER NOT NULL,
          updated_at INTEGER NOT NULL,
          revision INTEGER NOT NULL DEFAULT 0,
          UNIQUE(id,project_id),
          UNIQUE(id,milestone_id),
          UNIQUE(project_id,code),
          FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id),
          FOREIGN KEY(milestone_id,project_id) REFERENCES milestone(id,project_id),
          FOREIGN KEY(phase_id,milestone_id) REFERENCES phase(id,milestone_id),
          FOREIGN KEY(parent_task_id,project_id) REFERENCES task(id,project_id),
          CHECK(phase_id IS NULL OR milestone_id IS NOT NULL),
          CHECK(parent_task_id IS NULL OR parent_task_id <> id),
          CHECK(status <> 'Done' OR (remaining_minutes IS NOT NULL AND remaining_minutes = 0))
        );
        CREATE INDEX ix_task_project_status ON task(project_id,status);
        CREATE INDEX ix_task_milestone_status ON task(milestone_id,status);
        CREATE INDEX ix_task_parent ON task(parent_task_id);
        PRAGMA user_version = 5;
        """);

    protected override void Down(MigrationBuilder migration) =>
        throw new NotSupportedException("Restore a verified backup to downgrade a workspace database.");
}
