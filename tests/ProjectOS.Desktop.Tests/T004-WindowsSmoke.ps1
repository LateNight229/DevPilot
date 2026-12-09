# Run in an interactive Windows 11 x64 session from the repository root with no Project OS instance.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Windows.Forms, System.Drawing.Common
Add-Type @'
using System.Runtime.InteropServices;
public static class T004Input {
    [DllImport("user32.dll")] public static extern bool RegisterHotKey(nint window, int id, uint modifiers, uint key);
    [DllImport("user32.dll")] public static extern bool UnregisterHotKey(nint window, int id);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint x, uint y, uint data, nuint extra);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(nint window);
}
'@

$root = [Windows.Automation.AutomationElement]::RootElement
function Find-Element($parent, $property, $value) {
    $parent.FindFirst('Descendants', [Windows.Automation.PropertyCondition]::new($property, $value))
}
function Find-Name($parent, $name) {
    Find-Element $parent ([Windows.Automation.AutomationElement]::NameProperty) $name
}
function Wait-Until([scriptblock]$condition) {
    $timer = [Diagnostics.Stopwatch]::StartNew()
    do {
        $value = & $condition
        if ($value) { return $value }
        Start-Sleep -Milliseconds 100
    } until ($timer.Elapsed.TotalSeconds -ge 8)
    throw "Timed out: $condition"
}
function Get-Control($id) {
    Wait-Until { Find-Element $window ([Windows.Automation.AutomationElement]::AutomationIdProperty) $id }
}
function Assert-Focus($id) {
    [void](Wait-Until { [Windows.Automation.AutomationElement]::FocusedElement.Current.AutomationId -eq $id })
}
function Send-Key($keys) {
    [Windows.Forms.SendKeys]::SendWait($keys)
}
function Find-TrayMenuItem($label) {
    $overflow = {
        $panel = $root.FindAll('Children', [Windows.Automation.Condition]::TrueCondition) |
            Where-Object { $_.Current.ClassName -eq 'TopLevelWindowForOverflowXamlIsland' } | Select-Object -First 1
        if ($panel) {
            $candidate = Find-Name $panel 'Project OS'
            if ($candidate -and !$candidate.Current.BoundingRectangle.IsEmpty) { $candidate }
        }
    }
    $icon = & $overflow
    if (!$icon) {
        $chevron = Find-Name $root 'Show Hidden Icons'
        if (!$chevron) { throw 'Explorer notification overflow control unavailable' }
        $chevron.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
        $icon = Wait-Until $overflow
    }
    Start-Sleep -Milliseconds 350
    $rect = $icon.Current.BoundingRectangle
    [void][T004Input]::SetCursorPos([int]($rect.X + $rect.Width/2), [int]($rect.Y + $rect.Height/2))
    [T004Input]::mouse_event(8, 0, 0, 0, 0)
    [T004Input]::mouse_event(16, 0, 0, 0, 0)
    for ($attempt = 0; $attempt -lt 10; $attempt++) {
        if ($item = Find-Name $root $label) { return $item }
        Start-Sleep -Milliseconds 120
    }
}
function Invoke-Tray($label) {
    $item = $null
    for ($attempt = 0; !$item -and $attempt -lt 3; $attempt++) {
        $item = Find-TrayMenuItem $label
    }
    if (!$item) { throw "Tray menu item unavailable: $label" }
    if ($item.Current.ProcessId -ne $appProcess.Id) { throw 'Unexpected tray menu owner' }
    $item.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
}
function Get-ShellBackground {
    $rect = $window.Current.BoundingRectangle
    $bit = [Drawing.Bitmap]::new(1, 1)
    try {
        $graphics = [Drawing.Graphics]::FromImage($bit)
        try {
            $graphics.CopyFromScreen([int]($rect.Right - 50), [int]($rect.Bottom - 50), 0, 0, $bit.Size)
            return $bit.GetPixel(0, 0).Name
        } finally { $graphics.Dispose() }
    } finally { $bit.Dispose() }
}
function Get-StartupValue {
    $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($runKey)
    if ($key) {
        try { $key.GetValue('ProjectOS', $null) } finally { $key.Dispose() }
    }
}

$runKey = 'Software\Microsoft\Windows\CurrentVersion\Run'
if ($null -ne (Get-StartupValue)) { throw 'Existing Project OS startup value. Use a clean test profile.' }
if (Get-Process ProjectOS.Desktop -ErrorAction SilentlyContinue) { throw 'Project OS already running.' }
if ([Windows.Forms.SystemInformation]::HighContrast) { throw 'Use a standard Windows theme for the light/dark pixel assertions.' }

$env:DOTNET_ROOT = "$env:LOCALAPPDATA/Microsoft/dotnet"
$app = (Resolve-Path 'src/ProjectOS.Desktop/bin/x64/Release/net10.0-windows10.0.22000.0/ProjectOS.Desktop.exe').Path
$cursor = [Windows.Forms.Cursor]::Position
$held = [T004Input]::RegisterHotKey(0, 42, 6, 0x50)
if (!$held) { throw 'Ctrl+Shift+P already reserved. Use a clean test session.' }

try {
    $appProcess = Start-Process $app -PassThru
    $handle = Wait-Until { $appProcess.Refresh(); if ($appProcess.MainWindowHandle -ne 0) { $appProcess.MainWindowHandle } }
    $window = [Windows.Automation.AutomationElement]::FromHandle($handle)
    $startup = Get-Control 'StartupEnabled'
    $toggle = $startup.GetCurrentPattern([Windows.Automation.TogglePattern]::Pattern)
    if ($toggle.Current.ToggleState -ne 'Off' -or $null -ne (Get-StartupValue)) { throw 'Startup was enabled by default' }
    'PASS NFR-01 M0: startup is off and HKCU Run value absent after launch.'

    $collision = (Get-Control 'HotkeyStatus').Current.Name
    if ($collision -notlike '*Không thể đăng ký*trong khay*') { throw "Missing collision guidance: $collision" }
    if (!$appProcess.CloseMainWindow()) { throw 'Cannot close shell to tray' }
    [void](Wait-Until { ![T004Input]::IsWindowVisible($handle) })
    Invoke-Tray 'Mở Project OS'
    [void](Wait-Until { [T004Input]::IsWindowVisible($handle) })
    'PASS UX-T24: real default collision leaves app alive, displays warning and tray Open restores original HWND.'

    $startup.SetFocus()
    Assert-Focus 'StartupEnabled'
    Send-Key ' '
    Send-Key '{TAB}'
    Assert-Focus 'ApplyStartup'
    Send-Key '{ENTER}'
    [void](Wait-Until { (Get-StartupValue) -ceq ('"' + $app + '"') })
    Send-Key '+{TAB}'
    Assert-Focus 'StartupEnabled'
    Send-Key ' '
    Send-Key '{TAB}'
    Send-Key '{ENTER}'
    [void](Wait-Until { $null -eq (Get-StartupValue) })
    'PASS NFR-01 M0: keyboard opt-in writes quoted executable to HKCU Run; opt-out removes it.'

    Send-Key '{TAB}'
    Assert-Focus 'HotkeyInput'
    Send-Key '^a'
    Send-Key ('Ctrl+Shift+F10'.Replace('+', '{+}'))
    Send-Key '{TAB}'
    Assert-Focus 'ApplyHotkey'
    Send-Key '{ENTER}'
    [void](Wait-Until { (Get-Control 'HotkeyStatus').Current.Name -like '*Đã đăng ký Ctrl+Shift+F10*' })
    Send-Key '^+{F10}'
    [void](Wait-Until { ![T004Input]::IsWindowVisible($handle) })
    Send-Key '^+{F10}'
    [void](Wait-Until { [T004Input]::IsWindowVisible($handle) })
    'PASS UX-T24: new global hotkey hides and restores the same HWND while collision fixture remains registered.'

    $theme = Get-Control 'DarkTheme'
    $theme.SetFocus()
    Assert-Focus 'DarkTheme'
    [void](Wait-Until { (Get-ShellBackground) -eq 'fff5f6fa' })
    Send-Key ' '
    [void](Wait-Until { (Get-ShellBackground) -eq 'ff111318' })
    Assert-Focus 'DarkTheme'
    Send-Key ' '
    [void](Wait-Until { (Get-ShellBackground) -eq 'fff5f6fa' })
    'PASS UX-T29 M0: keyboard changes light/dark/light window pixels in place and retains focus.'

    if (!$appProcess.CloseMainWindow()) { throw 'Cannot close shell to tray for secondary launch' }
    [void](Wait-Until { ![T004Input]::IsWindowVisible($handle) })
    $second = Start-Process $app -PassThru
    try {
        if (!$second.WaitForExit(6500) -or $second.ExitCode -ne 0) { throw 'Secondary activation failed' }
        [void](Wait-Until { [T004Input]::IsWindowVisible($handle) })
    } finally { if (!$second.HasExited) { $second.Kill() } }

    Invoke-Tray 'Thoát'
    if (!$appProcess.WaitForExit(7000) -or $appProcess.ExitCode -ne 0) { throw 'Tray Exit failed' }
    if (![T004Input]::RegisterHotKey(0, 43, 6, 0x79)) { throw 'Replacement hotkey remained unavailable after Exit' }
    [void][T004Input]::UnregisterHotKey(0, 43)
    'PASS T003 lifecycle: secondary launch restores original HWND and tray Exit returns 0 and releases global hotkey.'
} finally {
    if ($appProcess -and !$appProcess.HasExited) { $appProcess.Kill(); $appProcess.WaitForExit() }
    [void][T004Input]::UnregisterHotKey(0, 42)
    if ((Get-StartupValue) -ceq ('"' + $app + '"')) {
        $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($runKey, $true)
        try { $key.DeleteValue('ProjectOS', $false) } finally { $key.Dispose() }
    }
    [Windows.Forms.Cursor]::Position = $cursor
}
