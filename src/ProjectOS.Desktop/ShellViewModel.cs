using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectOS.Infrastructure;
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

    public ShellViewModel(WindowsStartup startup, Func<uint, uint, bool> registerHotkey, Action<bool> setDarkTheme)
    {
        this.startup = startup;
        this.registerHotkey = registerHotkey;
        this.setDarkTheme = setDarkTheme;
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

    [RelayCommand]
    internal void ApplyHotkey()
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

        var name = gesture.GetDisplayStringForCulture(CultureInfo.InvariantCulture);
        HotkeyStatus = registerHotkey((uint)gesture.Modifiers, (uint)KeyInterop.VirtualKeyFromKey(gesture.Key))
            ? $"Đã đăng ký {name} để mở hoặc ẩn Project OS."
            : $"Không thể đăng ký {name}. Tổ hợp có thể đang được sử dụng. Dùng mục Mở Project OS trong khay hoặc chọn tổ hợp khác.";
    }

    partial void OnDarkThemeChanged(bool value) => setDarkTheme(value);
}
