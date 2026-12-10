using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
[Migration(Id)]
public sealed class ProjectAllocationMetadata : Migration
{
    internal const string Id = "20261210000100_ProjectAllocationMetadata";

    protected override void Up(MigrationBuilder migration) => migration.Sql("""
        ALTER TABLE project ADD COLUMN planned_hours_per_week REAL
            CHECK(planned_hours_per_week >= 0);
        PRAGMA user_version = 4;
        """);

    protected override void Down(MigrationBuilder migration) =>
        throw new NotSupportedException("Restore a verified backup to downgrade a workspace database.");
}
