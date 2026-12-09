using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
[Migration(Id)]
public sealed class ProjectSchema : Migration
{
    internal const string Id = "20261209000200_ProjectSchema";

    protected override void Up(MigrationBuilder migration) => migration.Sql("""
        CREATE TABLE project (
          id TEXT NOT NULL PRIMARY KEY,
          workspace_id TEXT NOT NULL REFERENCES workspace(id),
          code TEXT NOT NULL,
          name TEXT NOT NULL,
          description TEXT,
          lifecycle TEXT NOT NULL,
          previous_lifecycle TEXT,
          value_rating INTEGER,
          activated_at INTEGER,
          resumed_at INTEGER,
          next_review_date TEXT,
          pause_reason TEXT,
          created_at INTEGER NOT NULL,
          updated_at INTEGER NOT NULL,
          revision INTEGER NOT NULL DEFAULT 0,
          tags_json TEXT NOT NULL DEFAULT '[]' CHECK(json_valid(tags_json) AND json_type(tags_json) = 'array'),
          UNIQUE(workspace_id,code),
          CHECK(lifecycle IN ('Draft','Active','Paused','Completed','Archived')),
          CHECK(value_rating BETWEEN 1 AND 5),
          CHECK(lifecycle <> 'Paused' OR (pause_reason IS NOT NULL AND next_review_date IS NOT NULL))
        );
        CREATE INDEX ix_project_workspace_lifecycle ON project(workspace_id,lifecycle);
        CREATE INDEX ix_project_workspace_review ON project(workspace_id,next_review_date);
        CREATE TABLE goal (
          id TEXT NOT NULL PRIMARY KEY,
          project_id TEXT NOT NULL REFERENCES project(id),
          title TEXT NOT NULL,
          description TEXT,
          required INTEGER NOT NULL DEFAULT 1 CHECK(required IN (0,1)),
          retired_at INTEGER,
          revision INTEGER NOT NULL DEFAULT 0,
          UNIQUE(id,project_id)
        );
        CREATE INDEX ix_goal_project ON goal(project_id);
        PRAGMA user_version = 3;
        """);

    protected override void Down(MigrationBuilder migration) =>
        throw new NotSupportedException("Restore a verified backup to downgrade a workspace database.");
}
