using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
[Migration(Id)]
public sealed class InitialWorkspace : Migration
{
    internal const string Id = "20261209000000_InitialWorkspace";

    protected override void Up(MigrationBuilder migration)
    {
        migration.CreateTable(
            "workspace",
            columns => new
            {
                id = columns.Column<string>(type: "TEXT", nullable: false),
                name = columns.Column<string>(type: "TEXT", nullable: false),
                created_at = columns.Column<long>(type: "INTEGER", nullable: false),
                revision = columns.Column<long>(type: "INTEGER", nullable: false, defaultValue: 0L)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_workspace", row => row.id);
                table.CheckConstraint("ck_workspace_revision", "revision >= 0");
            });

        migration.CreateTable(
            "command_receipt",
            columns => new
            {
                command_id = columns.Column<string>(type: "TEXT", nullable: false),
                workspace_id = columns.Column<string>(type: "TEXT", nullable: false),
                request_hash = columns.Column<string>(type: "TEXT", nullable: false),
                result = columns.Column<string>(type: "TEXT", nullable: false),
                committed_at = columns.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_command_receipt", row => row.command_id);
                table.ForeignKey("FK_command_receipt_workspace_workspace_id", row => row.workspace_id,
                    "workspace", "id");
                table.CheckConstraint("ck_command_receipt_result", "json_valid(result)");
            });
        migration.CreateIndex("ix_command_receipt_workspace_id", "command_receipt", "workspace_id");
        migration.Sql("PRAGMA user_version = 1;");
    }

    protected override void Down(MigrationBuilder migration) =>
        throw new NotSupportedException("Restore a verified backup to downgrade a workspace database.");
}
