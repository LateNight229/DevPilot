namespace ProjectOS.Application;

public enum WorkspaceDatabaseState
{
    Closed,
    Ready,
    SafeMode
}

public enum WorkspaceBackupKind
{
    Snapshot,
    BeforeMigration,
    BeforeRestore
}

public sealed record WorkspaceBackupManifest(int FormatVersion, string AppVersion, int SchemaVersion,
    DateTimeOffset CreatedAt, Guid? WorkspaceId, WorkspaceBackupKind Kind, string Sha256);

public interface IWorkspaceRecovery
{
    WorkspaceDatabaseState State { get; }

    Task InitializeAsync(CancellationToken cancellationToken = default);

    Task<WorkspaceBackupManifest> BackupAsync(string backupDirectory, Guid workspaceId,
        CancellationToken cancellationToken = default);

    Task RestoreAsync(string backupDirectory, Guid workspaceId, CancellationToken cancellationToken = default);
}
