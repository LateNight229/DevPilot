using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ProjectOS.Persistence.Migrations;

[DbContext(typeof(WorkspaceDbContext))]
public sealed class WorkspaceModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder model)
    {
        model.HasAnnotation("ProductVersion", "10.0.15");

        var workspace = model.Entity("ProjectOS.Persistence.WorkspaceRow");
        workspace.ToTable("workspace", table => table.HasCheckConstraint("ck_workspace_revision", "revision >= 0"));
        workspace.Property<string>("Id").HasColumnName("id").HasColumnType("TEXT");
        workspace.HasKey("Id");
        workspace.Property<string>("Name").IsRequired().HasColumnName("name").HasColumnType("TEXT");
        workspace.Property<long>("CreatedAt").HasColumnName("created_at").HasColumnType("INTEGER");
        workspace.Property<long>("Revision").IsConcurrencyToken().ValueGeneratedOnAdd()
            .HasColumnName("revision").HasColumnType("INTEGER").HasDefaultValue(0L);

        var receipt = model.Entity("ProjectOS.Persistence.CommandReceiptRow");
        receipt.ToTable("command_receipt",
            table => table.HasCheckConstraint("ck_command_receipt_result", "json_valid(result)"));
        receipt.Property<string>("CommandId").HasColumnName("command_id").HasColumnType("TEXT");
        receipt.HasKey("CommandId");
        receipt.Property<string>("WorkspaceId").IsRequired().HasColumnName("workspace_id").HasColumnType("TEXT");
        receipt.Property<string>("RequestHash").IsRequired().HasColumnName("request_hash").HasColumnType("TEXT");
        receipt.Property<string>("Result").IsRequired().HasColumnName("result").HasColumnType("TEXT");
        receipt.Property<long>("CommittedAt").HasColumnName("committed_at").HasColumnType("INTEGER");
        receipt.HasIndex("WorkspaceId").HasDatabaseName("ix_command_receipt_workspace_id");
        receipt.HasOne("ProjectOS.Persistence.WorkspaceRow").WithMany().HasForeignKey("WorkspaceId")
            .OnDelete(DeleteBehavior.NoAction).IsRequired();
    }
}
