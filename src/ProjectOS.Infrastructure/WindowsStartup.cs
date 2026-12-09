using Microsoft.Win32;
using System.Runtime.Versioning;

namespace ProjectOS.Infrastructure;

[SupportedOSPlatform("windows")]
public sealed class WindowsStartup(string executablePath)
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "ProjectOS";

    public bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        return key?.GetValue(ValueName) is string { Length: > 0 };
    }

    public void SetEnabled(bool enabled)
    {
        if (!enabled)
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            key?.DeleteValue(ValueName, throwOnMissingValue: false);
            return;
        }

        using var writableKey = Registry.CurrentUser.CreateSubKey(RunKey);
        writableKey.SetValue(ValueName, $"\"{executablePath}\"", RegistryValueKind.String);
    }
}
