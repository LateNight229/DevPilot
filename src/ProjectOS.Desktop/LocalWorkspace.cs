using System.IO;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;
using ProjectOS.Domain;
using ProjectOS.Persistence;

namespace ProjectOS.Desktop;

internal sealed class LocalWorkspace : IAsyncDisposable
{
    private const string IdentityFile = "workspace.identity.json";
    private readonly ServiceProvider provider;
    private readonly Identity identity;

    private LocalWorkspace(string directory, Identity identity)
    {
        Directory = directory;
        this.identity = identity;
        provider = new ServiceCollection().AddWorkspacePersistence(Path.Combine(directory, "workspace.db"))
            .BuildServiceProvider();
        Recovery = provider.GetRequiredService<IWorkspaceRecovery>();
    }

    public string Directory { get; }
    public IWorkspaceRecovery Recovery { get; }
    public SettingsSnapshot? Snapshot { get; private set; }

    public static async Task<LocalWorkspace> OpenAsync(string directory, bool allowCreate)
    {
        var (identity, created) = await Task.Run(async () =>
        {
            var path = Path.Combine(directory, IdentityFile);
            if (File.Exists(path))
            {
                var saved = JsonSerializer.Deserialize<Identity>(await File.ReadAllTextAsync(path));
                if (saved is null || saved.WorkspaceId == Guid.Empty || saved.DeviceId == Guid.Empty)
                {
                    throw new InvalidDataException("Invalid workspace identity.");
                }

                return (saved, false);
            }

            if (!allowCreate || System.IO.Directory.EnumerateFileSystemEntries(directory).Any())
            {
                throw new InvalidDataException("Select an empty directory or an existing Project OS workspace.");
            }

            var newIdentity = new Identity(Guid.NewGuid(), Guid.NewGuid());
            var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(newIdentity));
                File.Move(temporary, path);
            }
            finally
            {
                File.Delete(temporary);
            }

            return (newIdentity, true);
        });

        var workspace = new LocalWorkspace(directory, identity);
        try
        {
            if (!created && !File.Exists(Path.Combine(directory, "workspace.db")))
            {
                return workspace;
            }

            try
            {
                await workspace.Recovery.InitializeAsync();
            }
            catch (Exception) when (workspace.Recovery.State == WorkspaceDatabaseState.SafeMode)
            {
                return workspace;
            }
            if (workspace.Recovery.State == WorkspaceDatabaseState.Ready)
            {
                await workspace.ReloadAsync();
                if (created && workspace.Snapshot is null)
                {
                    await workspace.SaveAsync(new DevicePreferences(false, true, false, 6, 0x50));
                }
            }
            return workspace;
        }
        catch
        {
            await workspace.DisposeAsync();
            throw;
        }
    }

    public PortfolioViewModel CreatePortfolio(Func<string, bool> confirm) =>
        new(provider.GetRequiredService<ProjectService>(), identity.WorkspaceId, identity.DeviceId, confirm);

    private WorkspaceSettingsService Settings => provider.GetRequiredService<WorkspaceSettingsService>();

    public async Task SaveAsync(DevicePreferences preferences)
    {
        var snapshot = Snapshot;
        var change = snapshot is null ? WorkspaceChange.InitializeSettings : WorkspaceChange.SaveSettings;
        var command = new SaveWorkspaceSettings(identity.WorkspaceId, identity.DeviceId, Guid.NewGuid(),
            snapshot?.WorkspaceRevision ?? 0, change, snapshot?.TimeZone ?? TimeZoneInfo.Local.Id,
            preferences, snapshot?.Rules ?? new RuleConfiguration());
        await Settings.SaveAsync(Guid.NewGuid(), command);
        await ReloadAsync();
    }

    public async Task ReloadAsync() =>
        Snapshot = await Settings.ReadAsync(identity.WorkspaceId, identity.DeviceId);

    public Task BackupAsync(string destination) => Recovery.BackupAsync(destination, identity.WorkspaceId);

    public async Task RestoreAsync(string source)
    {
        await Recovery.RestoreAsync(source, identity.WorkspaceId);
        await ReloadAsync();
    }

    public ValueTask DisposeAsync() => provider.DisposeAsync();

    private sealed record Identity(Guid WorkspaceId, Guid DeviceId);
}
