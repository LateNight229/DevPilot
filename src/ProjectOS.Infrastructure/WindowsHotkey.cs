using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace ProjectOS.Infrastructure;

[SupportedOSPlatform("windows")]
public sealed class WindowsHotkey(nint windowHandle) : IDisposable
{
    private const int RegistrationId = 1;
    private const uint NoRepeat = 0x4000;
    public const int Message = 0x0312;

    private bool registered;

    public bool TryRegister(uint modifiers, uint virtualKey)
    {
        Dispose();
        registered = RegisterHotKey(windowHandle, RegistrationId, modifiers | NoRepeat, virtualKey);
        return registered;
    }

    public bool IsActivation(int message, nint id) =>
        registered && message == Message && id == RegistrationId;

    public void Dispose()
    {
        if (registered)
        {
            UnregisterHotKey(windowHandle, RegistrationId);
            registered = false;
        }
    }

    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(nint hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(nint hWnd, int id);
}
