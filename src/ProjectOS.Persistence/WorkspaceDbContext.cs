using Microsoft.EntityFrameworkCore;

namespace ProjectOS.Persistence;

public sealed class WorkspaceDbContext(DbContextOptions<WorkspaceDbContext> options) : DbContext(options)
{
    public DbSet<WorkspaceRow> Workspaces => Set<WorkspaceRow>();
    internal DbSet<CommandReceiptRow> Receipts => Set<CommandReceiptRow>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var workspace = model.Entity<WorkspaceRow>();
        workspace.ToTable("workspace", table => table.HasCheckConstraint("ck_workspace_revision", "revision >= 0"));
        workspace.HasKey(row => row.Id);
        workspace.Property(row => row.Id).HasColumnName("id").HasConversion(
            id => id.ToString("D"), value => Guid.Parse(value)).ValueGeneratedNever();
        workspace.Property(row => row.Name).HasColumnName("name");
        workspace.Property(row => row.CreatedAt).HasColumnName("created_at").HasConversion(
            date => date.ToUnixTimeMilliseconds(), value => DateTimeOffset.FromUnixTimeMilliseconds(value));
        workspace.Property(row => row.Revision).HasColumnName("revision").HasDefaultValue(0L).IsConcurrencyToken();

        var receipt = model.Entity<CommandReceiptRow>();
        receipt.ToTable("command_receipt",
            table => table.HasCheckConstraint("ck_command_receipt_result", "json_valid(result)"));
        receipt.HasKey(row => row.CommandId);
        receipt.Property(row => row.CommandId).HasColumnName("command_id").HasConversion(
            id => id.ToString("D"), value => Guid.Parse(value)).ValueGeneratedNever();
        receipt.Property(row => row.WorkspaceId).HasColumnName("workspace_id").HasConversion(
            id => id.ToString("D"), value => Guid.Parse(value));
        receipt.Property(row => row.RequestHash).HasColumnName("request_hash");
        receipt.Property(row => row.Result).HasColumnName("result");
        receipt.Property(row => row.CommittedAt).HasColumnName("committed_at");
        receipt.HasOne<WorkspaceRow>().WithMany().HasForeignKey(row => row.WorkspaceId)
            .OnDelete(DeleteBehavior.NoAction);
        receipt.HasIndex(row => row.WorkspaceId).HasDatabaseName("ix_command_receipt_workspace_id");
    }
}

public sealed class WorkspaceRow
{
    public Guid Id { get; init; }
    public required string Name { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public long Revision { get; set; }
}

internal sealed class CommandReceiptRow
{
    public Guid CommandId { get; init; }
    public Guid WorkspaceId { get; init; }
    public required string RequestHash { get; init; }
    public required string Result { get; init; }
    public long CommittedAt { get; init; }
}
