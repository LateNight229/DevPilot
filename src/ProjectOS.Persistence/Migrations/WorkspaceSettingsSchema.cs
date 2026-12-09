using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
[Migration(Id)]
public sealed class WorkspaceSettingsSchema : Migration
{
    internal const string Id = "20261209000100_WorkspaceSettings";

    protected override void Up(MigrationBuilder migration) => migration.Sql("""
        CREATE TABLE device (
          id TEXT NOT NULL PRIMARY KEY,
          workspace_id TEXT NOT NULL REFERENCES workspace(id),
          label TEXT NOT NULL,
          registered_at INTEGER NOT NULL,
          revoked_at INTEGER,
          last_seen_at INTEGER
        );
        CREATE TABLE rule_set (
          id TEXT NOT NULL PRIMARY KEY,
          workspace_id TEXT NOT NULL REFERENCES workspace(id),
          version INTEGER NOT NULL,
          config TEXT NOT NULL CHECK(json_valid(config)),
          schema_version INTEGER NOT NULL,
          approved_at INTEGER NOT NULL,
          reason TEXT NOT NULL,
          UNIQUE(workspace_id,version),
          CHECK(version>0 AND schema_version>0)
        );
        CREATE TABLE workspace_settings (
          workspace_id TEXT NOT NULL PRIMARY KEY REFERENCES workspace(id),
          active_rule_id TEXT NOT NULL REFERENCES rule_set(id),
          timezone TEXT NOT NULL,
          settings TEXT NOT NULL CHECK(json_valid(settings)),
          revision INTEGER NOT NULL DEFAULT 0,
          updated_at INTEGER NOT NULL
        );
        CREATE TABLE device_settings (
          device_id TEXT NOT NULL PRIMARY KEY REFERENCES device(id),
          settings TEXT NOT NULL CHECK(json_valid(settings)),
          updated_at INTEGER NOT NULL
        );
        CREATE TABLE audit_event (
          id TEXT NOT NULL PRIMARY KEY,
          workspace_id TEXT NOT NULL REFERENCES workspace(id),
          device_id TEXT REFERENCES device(id),
          command_id TEXT NOT NULL,
          correlation_id TEXT NOT NULL,
          actor TEXT NOT NULL,
          source TEXT NOT NULL,
          entity_kind TEXT NOT NULL,
          entity_id TEXT NOT NULL,
          operation TEXT NOT NULL,
          occurred_at INTEGER NOT NULL,
          recorded_at INTEGER NOT NULL,
          before_json TEXT CHECK(json_valid(before_json)),
          after_json TEXT CHECK(json_valid(after_json)),
          reason TEXT
        );
        CREATE INDEX ix_device_workspace ON device(workspace_id);
        CREATE INDEX ix_workspace_settings_active_rule ON workspace_settings(active_rule_id);
        CREATE INDEX ix_audit_workspace_recorded ON audit_event(workspace_id, recorded_at);
        CREATE INDEX ix_audit_entity_recorded ON audit_event(entity_kind, entity_id, recorded_at);
        CREATE INDEX ix_audit_command ON audit_event(command_id);
        CREATE INDEX ix_audit_device ON audit_event(device_id);
        PRAGMA user_version = 2;
        """);

    protected override void Down(MigrationBuilder migration) =>
        throw new NotSupportedException("Restore a verified backup to downgrade a workspace database.");
}
