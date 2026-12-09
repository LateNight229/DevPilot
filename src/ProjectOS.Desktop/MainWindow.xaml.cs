using ProjectOS.Infrastructure;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Data;
using System.Windows.Interop;

namespace ProjectOS.Desktop;

public partial class MainWindow : Window
{
    private HwndSource? source;
    private WindowsHotkey? hotkey;

    public event Action? HotkeyActivated;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnStatusUpdated(object sender, DataTransferEventArgs e)
    {
        if (sender is UIElement status)
        {
            UIElementAutomationPeer.CreatePeerForElement(status)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }
    }

    internal void FocusSettings() => StartupCheckBox.Focus();

    internal bool RegisterHotkey(uint modifiers, uint key)
    {
        if (source is null)
        {
            var handle = new WindowInteropHelper(this).EnsureHandle();
            source = HwndSource.FromHwnd(handle);
            source.AddHook(OnWindowMessage);
            hotkey = new WindowsHotkey(handle);
        }

        return hotkey!.TryRegister(modifiers, key);
    }

    internal void ReleaseHotkey()
    {
        hotkey?.Dispose();
        source?.RemoveHook(OnWindowMessage);
        hotkey = null;
        source = null;
    }

    private nint OnWindowMessage(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (hotkey?.IsActivation(message, wParam) == true)
        {
            handled = true;
            HotkeyActivated?.Invoke();
        }

        return 0;
    }
}
