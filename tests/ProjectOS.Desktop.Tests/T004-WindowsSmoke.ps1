# T004 lifecycle regression and T008 local workspace smoke. Run in interactive Windows 11 x64.
param([switch]$RequireOffline)
$ErrorActionPreference = 'Stop'
function Assert-Offline {
    if ($RequireOffline -and (Get-NetIPConfiguration | Where-Object {
        $_.NetAdapter.Status -eq 'Up' -and ($_.IPv4DefaultGateway -or $_.IPv6DefaultGateway)
    })) {
        throw 'An active adapter has a default gateway. Disconnect the test session before offline smoke.'
    }
}
Assert-Offline
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Windows.Forms, System.Drawing.Common
Add-Type @'
using System.Runtime.InteropServices;
public static class T004Input {
    [DllImport("user32.dll")] public static extern bool RegisterHotKey(nint window, int id, uint modifiers, uint key);
    [DllImport("user32.dll")] public static extern bool UnregisterHotKey(nint window, int id);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint x, uint y, uint data, nuint extra);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(nint window);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(nint window);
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
function Invoke-Control($id) {
    (Get-Control $id).GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
}
function Select-Folder($control, $caption, $directory) {
    Invoke-Control $control
    $dialog = Wait-Until { Find-Name $root $caption }
    [void][T004Input]::SetForegroundWindow($dialog.Current.NativeWindowHandle)
    $edit = Wait-Until {
        Find-Element $dialog ([Windows.Automation.AutomationElement]::AutomationIdProperty) '1152'
    }
    $edit.GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).SetValue($directory)
    $edit.SetFocus()
    Send-Key '{ENTER}'
    $parentName = Split-Path (Split-Path $directory -Parent) -Leaf
    [void](Wait-Until { Find-Name $dialog ('Up to "' + $parentName + '" (Alt + Up Arrow)') })
    (Find-Element $dialog ([Windows.Automation.AutomationElement]::AutomationIdProperty) '1').
        GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
    try {
        [void](Wait-Until { !(Find-Name $root $caption) })
    } catch {
        $dialog.FindAll('Descendants', [Windows.Automation.Condition]::TrueCondition) | ForEach-Object {
            $c = $_.Current
            if ($c.IsKeyboardFocusable) {
                Write-Host "$($c.ControlType.ProgrammaticName) id=$($c.AutomationId) name=$($c.Name)"
            }
        }
        throw
    }
}
function Restore-Backup($directory) {
    Select-Folder 'RestoreWorkspace' 'Chọn thư mục bản sao chứa manifest.json' $directory
    $confirmation = Wait-Until { Find-Name $root 'Xác nhận khôi phục Project OS' }
    $yes = Find-Element $confirmation ([Windows.Automation.AutomationElement]::AutomationIdProperty) '6'
    if (!$yes) { throw 'Restore confirmation missing Yes button' }
    $yes.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
}
function Assert-Focus($id) {
    [void](Wait-Until { [Windows.Automation.AutomationElement]::FocusedElement.Current.AutomationId -eq $id })
}
function Send-Key($keys) {
    [Windows.Forms.SendKeys]::SendWait($keys)
}
function Find-TrayMenuItem($label) {
    [void][T004Input]::SetCursorPos(10, 10)
    $overflow = {
        $panel = $root.FindAll('Children', [Windows.Automation.Condition]::TrueCondition) |
            Where-Object { $_.Current.ClassName -eq 'TopLevelWindowForOverflowXamlIsland' } | Select-Object -First 1
        if ($panel) {
            $candidate = Find-Name $panel 'Project OS'
            if ($candidate -and !$candidate.Current.IsOffscreen -and
                !$candidate.Current.BoundingRectangle.IsEmpty) { $candidate }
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
    $icon = & $overflow
    if (!$icon) { return }
    try {
        $rect = $icon.Current.BoundingRectangle
    } catch [Windows.Automation.ElementNotAvailableException] {
        return
    }
    if ($rect.IsEmpty) { return }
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
        if ($attempt -gt 0) {
            Send-Key '{ESC}'
            $chevron = Find-Name $root 'Show Hidden Icons'
            if ($chevron -and $chevron.Current.HasKeyboardFocus) { Send-Key '{ESC}' }
        }
        $item = Find-TrayMenuItem $label
    }
    if (!$item) { throw "Tray menu item unavailable: $label" }
    if ($item.Current.ProcessId -ne $appProcess.Id) { throw 'Unexpected tray menu owner' }
    $item.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
    [void][T004Input]::SetCursorPos(10, 10)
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

$originalLocal = $env:LOCALAPPDATA
$originalDotnet = $env:DOTNET_ROOT
$env:DOTNET_ROOT = "$originalLocal/Microsoft/dotnet"
$app = (Resolve-Path 'src/ProjectOS.Desktop/bin/x64/Release/net10.0-windows10.0.22000.0/ProjectOS.Desktop.exe').Path
$cursor = [Windows.Forms.Cursor]::Position
$held = [T004Input]::RegisterHotKey(0, 42, 6, 0x50)
if (!$held) { throw 'Ctrl+Shift+P already reserved. Use a clean test session.' }

$fixture = Join-Path ([IO.Path]::GetTempPath()) ("projectos-t008-" + [guid]::NewGuid().ToString('N'))
try {
    $workspace = (New-Item -ItemType Directory -Path (Join-Path $fixture 'workspace') -Force).FullName
    $backups = (New-Item -ItemType Directory -Path (Join-Path $fixture 'backups')).FullName
    $env:LOCALAPPDATA = Join-Path $fixture 'local'
    $start = [Diagnostics.Stopwatch]::StartNew()
    $appProcess = Start-Process $app -PassThru
    $handle = Wait-Until { $appProcess.Refresh(); if ($appProcess.MainWindowHandle -ne 0) { $appProcess.MainWindowHandle } }
    $window = [Windows.Automation.AutomationElement]::FromHandle($handle)
    $null = Get-Control 'ChooseWorkspace'
    "First-profile process launch to onboarding UIA (100 ms polling, OS file cache uncontrolled): $($start.ElapsedMilliseconds) ms"
    if (Test-Path (Join-Path $workspace 'workspace.db')) { throw 'DB created before workspace selection' }
    Select-Folder 'ChooseWorkspace' 'Chọn thư mục workspace local' $workspace
    try {
        [void](Wait-Until { (Get-Control 'WorkspaceMessage').Current.Name -like 'Workspace local đang mở*' })
    } catch {
        Write-Host (Get-Control 'WorkspaceMessage').Current.Name
        Write-Host "Fixture files: $((Get-ChildItem -LiteralPath $workspace -Force).Name -join ', ')"
        throw
    }
    if (!(Test-Path (Join-Path $workspace 'workspace.db'))) { throw 'Local database missing' }
    Assert-Offline
    'PASS UX-T01 local flow: fresh app data, explicit workspace creation, no account or integrations.'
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
    if (!$appProcess.CloseMainWindow()) { throw 'Cannot close shell to tray for secondary launch' }
    [void](Wait-Until { ![T004Input]::IsWindowVisible($handle) })
    $second = Start-Process $app -WindowStyle Hidden -PassThru
    try {
        if (!$second.WaitForExit(6500) -or $second.ExitCode -ne 0) { throw 'Secondary activation failed' }
        [void](Wait-Until { [T004Input]::IsWindowVisible($handle) })
    } finally { if (!$second.HasExited) { $second.Kill() } }

    $theme.SetFocus()
    Assert-Focus 'DarkTheme'
    [void](Wait-Until { (Get-ShellBackground) -eq 'fff5f6fa' })
    Send-Key ' '
    [void](Wait-Until { (Get-ShellBackground) -eq 'ff111318' })
    Assert-Focus 'DarkTheme'
    Send-Key ' '
    [void](Wait-Until { (Get-ShellBackground) -eq 'fff5f6fa' })
    'PASS UX-T29 M0: keyboard changes light/dark/light window pixels in place and retains focus.'

    $theme.SetFocus()
    Send-Key ' '
    Invoke-Control 'SaveTheme'
    [void](Wait-Until { (Get-Control 'WorkspaceMessage').Current.Name -like 'Đã lưu giao diện*' })
    Select-Folder 'BackupWorkspace' 'Chọn nơi lưu bản sao' $backups
    [void](Wait-Until { (Get-Control 'WorkspaceMessage').Current.Name -like 'Đã tạo và xác minh*' })
    $backup = (Get-ChildItem -LiteralPath $backups -Directory | Select-Object -First 1).FullName
    $badBackup = Join-Path $backups 'bad'
    [void](New-Item -ItemType Directory -Path $badBackup)
    Copy-Item -LiteralPath (Join-Path $backup 'manifest.json'), (Join-Path $backup 'workspace.db') -Destination $badBackup
    Add-Content -LiteralPath (Join-Path $badBackup 'workspace.db') -Value 'tampered'
    $theme.SetFocus()
    Send-Key ' '
    Invoke-Control 'SaveTheme'
    [void](Wait-Until { (Get-Control 'WorkspaceMessage').Current.Name -like 'Đã lưu giao diện*' })
    Restore-Backup $badBackup
    [void](Wait-Until { (Get-Control 'WorkspaceMessage').Current.Name -like 'Không thể hoàn thành*' })
    if ((Get-ShellBackground) -ne 'fff5f6fa') { throw 'Invalid restore changed theme' }
    Restore-Backup $backup
    [void](Wait-Until { (Get-Control 'WorkspaceMessage').Current.Name -like 'Đã xác minh và khôi phục*' })
    [void](Wait-Until { (Get-ShellBackground) -eq 'ff111318' })
    'PASS UX-T22 and restore UI: checksum failure reported, current theme preserved, valid snapshot restores prior theme.'

    Invoke-Tray 'Thoát'
    if (!$appProcess.WaitForExit(7000) -or $appProcess.ExitCode -ne 0) { throw 'Tray Exit failed' }
    if (![T004Input]::RegisterHotKey(0, 43, 6, 0x79)) { throw 'Replacement hotkey remained unavailable after Exit' }
    [void][T004Input]::UnregisterHotKey(0, 43)
    'PASS T003 lifecycle: secondary launch restores original HWND and tray Exit returns 0 and releases global hotkey.'
    $appProcess = Start-Process $app -PassThru
    $handle = Wait-Until { $appProcess.Refresh(); if ($appProcess.MainWindowHandle -ne 0) { $appProcess.MainWindowHandle } }
    $window = [Windows.Automation.AutomationElement]::FromHandle($handle)
    [void](Wait-Until { (Get-Control 'HotkeyStatus').Current.Name -like '*Đã đăng ký Ctrl+Shift+F10*' })
    [void](Wait-Until { (Get-ShellBackground) -eq 'ff111318' })
    Invoke-Tray 'Mở cài đặt'
    Assert-Focus 'StartupEnabled'
    if (!$appProcess.CloseMainWindow()) { throw 'Cannot hide shell for idle sample' }
    [void](Wait-Until { ![T004Input]::IsWindowVisible($handle) })
    $appProcess.Refresh()
    $cpu = $appProcess.TotalProcessorTime.TotalMilliseconds
    Start-Sleep -Seconds 5
    $appProcess.Refresh()
    "Idle 5 s, shell hidden in tray: CPU delta $($appProcess.TotalProcessorTime.TotalMilliseconds - $cpu) ms, working set $($appProcess.WorkingSet64) bytes"
    Invoke-Tray 'Thoát'
    if (!$appProcess.WaitForExit(7000) -or $appProcess.ExitCode -ne 0) { throw 'Restarted app did not exit' }
    'PASS T008 persistence: restored dark theme and custom hotkey after restart, tray settings focus and clean Exit.'
    Move-Item -LiteralPath (Join-Path $workspace 'workspace.db') -Destination (Join-Path $fixture 'prior.db')
    $appProcess = Start-Process $app -PassThru
    $handle = Wait-Until { $appProcess.Refresh(); if ($appProcess.MainWindowHandle -ne 0) { $appProcess.MainWindowHandle } }
    $window = [Windows.Automation.AutomationElement]::FromHandle($handle)
    [void](Wait-Until { (Get-Control 'WorkspaceMessage').Current.Name -like 'Chế độ phục hồi*' })
    if (Test-Path (Join-Path $workspace 'workspace.db')) { throw 'Missing DB was silently recreated' }
    Restore-Backup $backup
    [void](Wait-Until { (Get-Control 'WorkspaceMessage').Current.Name -like 'Đã xác minh và khôi phục*' })
    [void](Wait-Until { (Get-ShellBackground) -eq 'ff111318' })
    Invoke-Tray 'Thoát'
    if (!$appProcess.WaitForExit(7000) -or $appProcess.ExitCode -ne 0) { throw 'Recovered app did not exit' }
    'PASS AT-15 M0 UI: recovery to missing DB with retained workspace identity restores saved settings.'
    Assert-Offline
    if ($RequireOffline) { 'PASS offline condition: no active default gateway at smoke checkpoints.' }
} finally {
    if ($appProcess -and !$appProcess.HasExited) { $appProcess.Kill(); $appProcess.WaitForExit() }
    [void][T004Input]::UnregisterHotKey(0, 42)
    if ((Get-StartupValue) -ceq ('"' + $app + '"')) {
        $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($runKey, $true)
        try { $key.DeleteValue('ProjectOS', $false) } finally { $key.Dispose() }
    }
    [Windows.Forms.Cursor]::Position = $cursor
    $env:LOCALAPPDATA = $originalLocal
    $env:DOTNET_ROOT = $originalDotnet
    if (Test-Path -LiteralPath $fixture) {
        $resolved = (Resolve-Path -LiteralPath $fixture).Path
        if ($resolved -ceq $fixture -and (Split-Path $resolved -Leaf) -match '^projectos-t008-[0-9a-f]{32}$') {
            Remove-Item -LiteralPath $resolved -Recurse -Force
        }
    }
}
