using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectOS.Infrastructure;
using ProjectOS.Application;
using System.Windows;
using System.Globalization;
using System.IO;
using System.Security;
using System.Windows.Input;

namespace ProjectOS.Desktop;

public sealed partial class ShellViewModel : ObservableObject
{
    private readonly WindowsStartup startup;
    private readonly Func<uint, uint, bool> registerHotkey;
    private readonly Action<bool> setDarkTheme;
    private readonly string lastWorkspacePath;
    private LocalWorkspace? workspace;

    [ObservableProperty]
    private bool available = true;

    [ObservableProperty]
    private bool workspaceReady;

    [ObservableProperty]
    private bool workspaceSelected;

    [ObservableProperty]
    private string workspaceMessage = "Chọn thư mục trống để tạo workspace hoặc chọn thư mục workspace đã có.";

    [ObservableProperty]
    private string status = "Project OS đang chạy. Đóng cửa sổ để giữ ứng dụng trong khay hệ thống.";

    [ObservableProperty]
    private bool startupEnabled;

    [ObservableProperty]
    private string startupStatus = "";

    [ObservableProperty]
    private string hotkeyText = "Ctrl+Shift+P";

    [ObservableProperty]
    private string hotkeyStatus = "";

    [ObservableProperty]
    private bool darkTheme;

    public ShellViewModel(WindowsStartup startup, Func<uint, uint, bool> registerHotkey, Action<bool> setDarkTheme,
        string dataRoot)
    {
        this.startup = startup;
        this.registerHotkey = registerHotkey;
        this.setDarkTheme = setDarkTheme;
        lastWorkspacePath = Path.Combine(dataRoot, "last-workspace.txt");
        try
        {
            StartupEnabled = startup.IsEnabled();
        }
        catch (Exception ex) when (IsStartupAccessFailure(ex))
        {
            StartupStatus = "Không thể đọc cài đặt khởi động cùng Windows.";
        }
    }

    public void ReportActivationUnavailable()
    {
        Status = "Không thể nhận yêu cầu mở từ phiên thứ hai. Dùng biểu tượng Project OS trong khay để mở cửa sổ.";
    }

    [RelayCommand]
    private void ApplyStartup()
    {
        try
        {
            startup.SetEnabled(StartupEnabled);
            StartupStatus = StartupEnabled
                ? "Đã bật mở Project OS khi đăng nhập Windows."
                : "Đã tắt mở Project OS khi đăng nhập Windows.";
        }
        catch (Exception ex) when (IsStartupAccessFailure(ex))
        {
            StartupStatus = "Không thể lưu cài đặt khởi động cùng Windows.";
        }
    }

    private static bool IsStartupAccessFailure(Exception ex) =>
        ex is UnauthorizedAccessException or SecurityException or IOException;

    public async Task OpenLastWorkspaceAsync()
    {
        if (File.Exists(lastWorkspacePath))
        {
            await RunWorkspaceOperationAsync(async () =>
                await OpenWorkspaceAsync(await File.ReadAllTextAsync(lastWorkspacePath), remember: false));
        }
    }

    [RelayCommand]
    private async Task OpenPortfolioAsync()
    {
        if (WorkspaceReady && Available && workspace is { } active)
        {
            var window = new PortfolioWindow { Owner = System.Windows.Application.Current.MainWindow };
            window.DataContext = active.CreatePortfolio(window.Confirm);
            await RunWorkspaceOperationAsync(async () =>
            {
                window.ShowDialog();
                await active.ReloadAsync();
            });
        }
    }

    [RelayCommand]
    private async Task ChooseWorkspaceAsync()
    {
        var directory = ChooseDirectory("Chọn thư mục workspace local");
        if (directory is not null)
        {
            await RunWorkspaceOperationAsync(() => OpenWorkspaceAsync(directory, remember: true));
        }
    }

    private async Task OpenWorkspaceAsync(string directory, bool remember)
    {
        if (string.Equals(workspace?.Directory, directory, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var opened = await LocalWorkspace.OpenAsync(directory, allowCreate: remember);
        if (workspace is not null)
        {
            await workspace.DisposeAsync();
        }
        workspace = opened;
        RefreshWorkspace();
        if (remember)
        {
            await Task.Run(async () =>
            {
                Directory.CreateDirectory(Path.GetDirectoryName(lastWorkspacePath)!);
                var staged = lastWorkspacePath + ".tmp";
                await File.WriteAllTextAsync(staged, directory);
                File.Move(staged, lastWorkspacePath, overwrite: true);
            });
        }
    }

    private void RefreshWorkspace()
    {
        WorkspaceSelected = workspace is not null;
        WorkspaceReady = workspace?.Recovery.State == WorkspaceDatabaseState.Ready && workspace.Snapshot is not null;
        WorkspaceMessage = WorkspaceReady
            ? $"Workspace local đang mở tại {workspace!.Directory}"
            : "Chế độ phục hồi. Chọn bản sao lưu của workspace để thử khôi phục hoặc chọn thư mục khác.";
        if (WorkspaceReady)
        {
            var preferences = workspace!.Snapshot!.Preferences;
            DarkTheme = preferences.DarkTheme;
            var gesture = new KeyGesture(KeyInterop.KeyFromVirtualKey((int)preferences.HotkeyKey),
                (ModifierKeys)preferences.HotkeyModifiers);
            HotkeyText = gesture.GetDisplayStringForCulture(CultureInfo.InvariantCulture);
            RegisterHotkey(gesture);
        }
    }

    [RelayCommand]
    private async Task BackupAsync()
    {
        var parent = ChooseDirectory("Chọn nơi lưu bản sao");
        if (parent is null)
        {
            return;
        }
        var destination = Path.Combine(parent, $"ProjectOS-backup-{Guid.NewGuid():N}");
        await RunWorkspaceOperationAsync(async () =>
        {
            await workspace!.BackupAsync(destination);
            WorkspaceMessage = $"Đã tạo và xác minh bản sao tại {destination}";
        });
    }

    [RelayCommand]
    private async Task RestoreAsync()
    {
        var source = ChooseDirectory("Chọn thư mục bản sao chứa manifest.json");
        if (source is null || System.Windows.MessageBox.Show(System.Windows.Application.Current.MainWindow,
                $"Khôi phục workspace đang chọn từ {source}? Cài đặt workspace sẽ được thay bằng bản sao.",
                "Xác nhận khôi phục Project OS", MessageBoxButton.YesNo, MessageBoxImage.Warning,
                MessageBoxResult.No) != MessageBoxResult.Yes)
        {
            return;
        }

        await RunWorkspaceOperationAsync(async () =>
        {
            await workspace!.RestoreAsync(source);
            RefreshWorkspace();
            if (WorkspaceReady)
            {
                WorkspaceMessage = "Đã xác minh và khôi phục bản sao lưu.";
            }
        });
    }

    private static string? ChooseDirectory(string title)
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog { Title = title };
        return dialog.ShowDialog(System.Windows.Application.Current.MainWindow) == true ? dialog.FolderName : null;
    }

    private async Task RunWorkspaceOperationAsync(Func<Task> operation)
    {
        if (!Available)
        {
            return;
        }

        Available = false;
        try
        {
            await operation();
        }
        catch (Exception)
        {
            if (workspace is not null && workspace.Recovery.State != WorkspaceDatabaseState.Ready)
            {
                RefreshWorkspace();
                WorkspaceMessage += " Không thể hoàn thành thao tác vừa yêu cầu.";
            }
            else
            {
                WorkspaceMessage = "Không thể hoàn thành thao tác. Kiểm tra thư mục, quyền truy cập hoặc tính hợp lệ của bản sao.";
            }
        }
        finally
        {
            Available = true;
        }
    }

    public ValueTask DisposeWorkspaceAsync() => workspace?.DisposeAsync() ?? ValueTask.CompletedTask;

    [RelayCommand]
    private async Task ApplyHotkeyAsync()
    {
        var input = HotkeyText.Trim();
        KeyGesture? gesture;
        try
        {
            gesture = new KeyGestureConverter().ConvertFromInvariantString(input) as KeyGesture;
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or NotSupportedException)
        {
            gesture = null;
        }

        if (gesture is null || gesture.Modifiers == ModifierKeys.None ||
            gesture.Key is not (>= Key.A and <= Key.Z or >= Key.D0 and <= Key.D9 or >= Key.F1 and <= Key.F24))
        {
            HotkeyStatus = "Nhập phím bổ trợ cùng chữ cái, số hoặc phím chức năng. Ví dụ Ctrl+Shift+P.";
            return;
        }

        await RunWorkspaceOperationAsync(async () =>
        {
            var previous = workspace!.Snapshot!.Preferences;
            await workspace.SaveAsync(previous with
            {
                HotkeyModifiers = (uint)gesture.Modifiers,
                HotkeyKey = (uint)KeyInterop.VirtualKeyFromKey(gesture.Key)
            });
            RegisterHotkey(gesture);
        });
    }

    [RelayCommand]
    private async Task SaveThemeAsync()
    {
        await RunWorkspaceOperationAsync(async () =>
        {
            var previous = workspace!.Snapshot!.Preferences;
            await workspace.SaveAsync(previous with { DarkTheme = DarkTheme });
            WorkspaceMessage = "Đã lưu giao diện cho lần mở tiếp theo.";
        });
    }

    private void RegisterHotkey(KeyGesture gesture)
    {
        var name = gesture.GetDisplayStringForCulture(CultureInfo.InvariantCulture);
        HotkeyStatus = registerHotkey((uint)gesture.Modifiers, (uint)KeyInterop.VirtualKeyFromKey(gesture.Key))
            ? $"Đã đăng ký {name} để mở hoặc ẩn Project OS."
            : $"Không thể đăng ký {name}. Tổ hợp có thể đang được sử dụng. Dùng mục Mở Project OS trong khay hoặc chọn tổ hợp khác.";
    }

    partial void OnDarkThemeChanged(bool value) => setDarkTheme(value);
}
