using System.Security.Cryptography;
using System.Text.Json;
using ProjectOS.Domain;

namespace ProjectOS.Application;

public enum WorkspaceChange { InitializeSettings, SaveSettings, ApproveRule }

public sealed record DevicePreferences(bool DarkTheme, bool CloseToTray, bool StartWithWindows,
    uint HotkeyModifiers, uint HotkeyKey);

public sealed record SaveWorkspaceSettings(Guid WorkspaceId, Guid DeviceId, Guid CorrelationId,
    long ExpectedWorkspaceRevision, WorkspaceChange Change, string TimeZone, DevicePreferences Preferences,
    RuleConfiguration Rules);

public sealed record SettingsSnapshot(Guid WorkspaceId, Guid DeviceId, long WorkspaceRevision, long SettingsRevision,
    string TimeZone, DevicePreferences Preferences, Guid RuleId, long RuleVersion, RuleConfiguration Rules,
    DateTimeOffset UpdatedAt);

public interface IWorkspaceSettingsReader
{
    Task<SettingsSnapshot?> ReadAsync(Guid workspaceId, Guid deviceId, CancellationToken cancellationToken = default);
}

public sealed class WorkspaceSettingsService(IWorkspaceWriter writer, IWorkspaceSettingsReader reader)
{
    public Task<SettingsSnapshot?> ReadAsync(Guid workspaceId, Guid deviceId, CancellationToken cancellationToken = default)
        => reader.ReadAsync(workspaceId, deviceId, cancellationToken);

    public Task<WriteReceipt> SaveAsync(Guid commandId, SaveWorkspaceSettings settings,
        CancellationToken cancellationToken = default)
    {
        var command = new CommitWorkspaceSettings(commandId, settings);
        var hash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(command)));
        return writer.ExecuteAsync(new WorkspaceWrite<CommitWorkspaceSettings>(commandId,
            settings.WorkspaceId, hash, command), cancellationToken);
    }
}

public sealed record CommitWorkspaceSettings(Guid CommandId, SaveWorkspaceSettings Settings);

public sealed class InvalidWorkspaceSettingsException()
    : InvalidOperationException("Workspace settings are invalid.");

public sealed class WorkspaceSettingsConflictException()
    : InvalidOperationException("Workspace settings changed or the device is unavailable.");

public interface ISecretProtector
{
    byte[] Protect(ReadOnlySpan<byte> secret);
    byte[] Unprotect(ReadOnlySpan<byte> protectedSecret);
}
