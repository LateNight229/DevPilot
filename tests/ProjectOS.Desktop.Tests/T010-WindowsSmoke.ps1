# Run from the repository root in an interactive Windows x64 session after the Release x64 build.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Windows.Forms
if (Get-Process ProjectOS.Desktop -ErrorAction SilentlyContinue) {
    throw 'Close Project OS before running the isolated smoke.'
}

$root = [Windows.Automation.AutomationElement]::RootElement
$idProperty = [Windows.Automation.AutomationElement]::AutomationIdProperty
$nameProperty = [Windows.Automation.AutomationElement]::NameProperty

function Find-Control($parent, $property, $value) {
    $parent.FindFirst('Descendants', [Windows.Automation.PropertyCondition]::new($property, $value))
}

function Wait-For([scriptblock]$condition) {
    $timer = [Diagnostics.Stopwatch]::StartNew()
    do {
        $result = & $condition
        if ($result) { return $result }
        Start-Sleep -Milliseconds 100
    } until ($timer.Elapsed.TotalSeconds -ge 12)
    throw "Timed out: $condition"
}

function Get-Control($id) {
    Wait-For { Find-Control $script:window $idProperty $id }
}

function Invoke-Element($element) {
    $element.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
}

function Invoke-Control($id) {
    $element = Get-Control $id
    $null = Wait-For { $element.Current.IsEnabled }
    Invoke-Element $element
}

function Set-Value($id, $value) {
    $element = Get-Control $id
    $null = Wait-For { $element.Current.IsEnabled }
    $element.GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).SetValue($value)
}

function Get-Value($id) {
    (Get-Control $id).GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).Current.Value
}

function Assert-Text($id, $pattern) {
    $null = Wait-For { (Get-Control $id).Current.Name -like $pattern }
}

function Select-Item($parent, $label) {
    $selectionCondition = [Windows.Automation.AndCondition]::new(
        [Windows.Automation.PropertyCondition]::new($nameProperty, $label),
        [Windows.Automation.PropertyCondition]::new([Windows.Automation.AutomationElement]::IsSelectionItemPatternAvailableProperty, $true))
    $element = Wait-For { $parent.FindFirst('Descendants', $selectionCondition) }
    $element.GetCurrentPattern([Windows.Automation.SelectionItemPattern]::Pattern).Select()
}

function Select-Option($id, $label) {
    $combo = Get-Control $id
    $expand = $combo.GetCurrentPattern([Windows.Automation.ExpandCollapsePattern]::Pattern)
    $expand.Expand()
    Select-Item $combo $label
    if ($expand.Current.ExpandCollapseState -eq 'Expanded') { $expand.Collapse() }
}

function Assert-Projects([string[]]$expected) {
    $list = Get-Control 'ProjectList'
    $itemFilter = [Windows.Automation.PropertyCondition]::new(
        [Windows.Automation.AutomationElement]::ControlTypeProperty, [Windows.Automation.ControlType]::ListItem)
    $null = Wait-For {
        $actual = @($list.FindAll('Children', $itemFilter) | ForEach-Object { $_.Current.Name })
        ($actual -join '|') -eq ($expected -join '|')
    }
}

function Confirm-Lifecycle($action, $expected) {
    Select-Option 'LifecycleAction' $action
    Invoke-Control 'ApplyLifecycle'
    $dialog = Wait-For { Find-Control $root $nameProperty 'Xác nhận thao tác' }
    Invoke-Element (Find-Control $dialog $idProperty '6')
    Assert-Text 'PortfolioMessage' 'Đã lưu*'
    Assert-Text 'ProjectLifecycle' "*$expected"
    Assert-Text 'ProjectHealth' 'Health · Unknown'
}

function Open-Route($route) {
    Set-Value 'ProjectRoute' $route
    Invoke-Control 'OpenProjectLink'
}

function Start-App {
    $script:appProcess = Start-Process $app -PassThru
    $handle = Wait-For {
        $script:appProcess.Refresh()
        if ($script:appProcess.HasExited) { throw "App exited with $($script:appProcess.ExitCode)" }
        if ($script:appProcess.MainWindowHandle -ne [IntPtr]::Zero) { $script:appProcess.MainWindowHandle }
    }
    $script:window = [Windows.Automation.AutomationElement]::FromHandle($handle)
}

function Open-Portfolio {
    Assert-Text 'WorkspaceMessage' 'Workspace local đang mở*'
    Invoke-Control 'OpenPortfolio'
    $script:window = Wait-For { Find-Control $root $nameProperty 'Dự án · Project OS' }
    $null = Wait-For { (Get-Control 'NewProject').Current.IsEnabled }
}

$originalLocal = $env:LOCALAPPDATA
$originalDotnet = $env:DOTNET_ROOT
$app = (Resolve-Path 'src/ProjectOS.Desktop/bin/x64/Release/net10.0-windows10.0.22000.0/ProjectOS.Desktop.exe').Path
$fixture = Join-Path ([IO.Path]::GetTempPath()) ("projectos-t010-" + [guid]::NewGuid().ToString('N'))
$script:appProcess = $null
try {
    $workspace = (New-Item -ItemType Directory -Path (Join-Path $fixture 'workspace') -Force).FullName
    $env:LOCALAPPDATA = Join-Path $fixture 'local'
    $env:DOTNET_ROOT = Join-Path $originalLocal 'Microsoft/dotnet'
    Start-App
    Invoke-Control 'ChooseWorkspace'
    $dialog = Wait-For { Find-Control $root $nameProperty 'Chọn thư mục workspace local' }
    $edit = Find-Control $dialog $idProperty '1152'
    $edit.GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).SetValue($workspace)
    $edit.SetFocus()
    [Windows.Forms.SendKeys]::SendWait('{ENTER}')
    $parentName = Split-Path $fixture -Leaf
    $null = Wait-For { Find-Control $dialog $nameProperty ("Up to " + [char]34 + $parentName + [char]34 + " (Alt + Up Arrow)") }
    Invoke-Element (Find-Control $dialog $idProperty '1')
    Open-Portfolio

    $routes = @{}
    foreach ($code in 'ALPHA', 'BETA', 'GAMMA') {
        Invoke-Control 'NewProject'
        Set-Value 'Code' $code
        Set-Value 'ProjectName' $code
        Set-Value 'Tags' "tag-$code"
        Set-Value 'ValueRating' '3'
        Set-Value 'ReviewDate' '2026-12-18'
        if ($code -ne 'GAMMA') { Set-Value 'GoalTitle' "Goal $code" }
        if ($code -eq 'ALPHA') { Set-Value 'PlannedHours' '3' }
        if ($code -eq 'BETA') { Set-Value 'PlannedHours' '0' }
        Invoke-Control 'SaveProject'
        Assert-Text 'PortfolioMessage' 'Đã lưu.'
        $routes[$code] = Get-Value 'ProjectRoute'
        if ($routes[$code] -notmatch '^/projects/[0-9a-f-]{36}$') { throw "Missing stable route for $code" }

        Set-Value 'ProjectName' "$code edited"
        Set-Value 'ValueRating' '5'
        if ($code -eq 'ALPHA') {
            Set-Value 'PlannedHours' '-1'
            Invoke-Control 'SaveProject'
            Assert-Text 'PortfolioMessage' '*số không âm*'
            Set-Value 'PlannedHours' '7'
        }
        Invoke-Control 'SaveProject'
        Assert-Text 'PortfolioMessage' 'Đã lưu.'
        if ((Get-Value 'ProjectName') -ne "$code edited") { throw "Edit missing for $code" }

        if ($code -ne 'GAMMA') { Confirm-Lifecycle 'Kích hoạt' 'Active' }
        if ($code -eq 'BETA') {
            Select-Option 'LifecycleAction' 'Tạm dừng'
            Set-Value 'LifecycleReason' 'Fixture review'
            Confirm-Lifecycle 'Tạm dừng' 'Paused'
            if ((Get-Value 'ReviewDate') -ne '2026-12-18') { throw 'Paused review date missing' }
        }
    }

    Assert-Text 'PlanningStatus' 'Needs Planning*Thiếu Mục tiêu*'
    Assert-Text 'NextAction' '*Unknown*Làm rõ mục tiêu*'
    Select-Option 'LifecycleFilter' 'Active'
    Assert-Projects @('ALPHA edited')
    Select-Option 'LifecycleFilter' 'Paused'
    Assert-Projects @('BETA edited')
    Select-Option 'LifecycleFilter' 'Draft'
    Assert-Projects @('GAMMA edited')
    Select-Option 'LifecycleFilter' 'Tất cả'
    Set-Value 'ProjectSearch' 'tag-BETA'
    Assert-Projects @('BETA edited')
    Set-Value 'ProjectSearch' ''
    Assert-Projects @('ALPHA edited', 'BETA edited', 'GAMMA edited')
    'PASS: create and edit three fixtures, lifecycle filters, tag search and Needs Planning.'

    $expectedLifecycle = @{ ALPHA = 'Active'; BETA = 'Paused'; GAMMA = 'Draft' }
    foreach ($code in 'ALPHA', 'BETA', 'GAMMA') {
        Open-Route $routes[$code]
        Assert-Text 'ProjectLifecycle' "*$($expectedLifecycle[$code])"
        Confirm-Lifecycle 'Lưu trữ' 'Archived'
        Select-Option 'LifecycleFilter' 'Archived'
        Assert-Projects @("$code edited")
        Open-Route $routes[$code]
        Assert-Text 'ArchivedReadOnly' '*Chỉ đọc'
        if ((Get-Control 'ProjectName').Current.IsEnabled -or
            (Find-Control $script:window $idProperty 'SaveProject')) { throw 'Archived mutation is available' }
        Confirm-Lifecycle "Khôi phục về $($expectedLifecycle[$code])" $expectedLifecycle[$code]
        Assert-Projects @()
    }

    Open-Route "/projects/$([guid]::NewGuid())"
    Assert-Text 'PortfolioMessage' 'Không tìm thấy dự án*'
    if (Find-Control $script:window $idProperty 'ProjectName') { throw 'Missing route left a stale detail' }
    'PASS: archive and restore three fixtures to their prior lifecycle, archived deep links read only, missing UUID is safe.'

    $script:appProcess.Kill()
    if (!$script:appProcess.WaitForExit(8000)) { throw 'Fixture app did not exit' }
    Start-App
    Open-Portfolio
    $hours = @{ ALPHA = '7'; BETA = '0'; GAMMA = 'Unknown' }
    foreach ($code in 'ALPHA', 'BETA', 'GAMMA') {
        Open-Route $routes[$code]
        Assert-Text 'ProjectLifecycle' "*$($expectedLifecycle[$code])"
        Assert-Text 'PlannedHoursStatus' "* $($hours[$code])"
        if ((Get-Value 'ProjectName') -ne "$code edited" -or (Get-Value 'ValueRating') -ne '5') {
            throw "Stored edit missing after restart for $code"
        }
    }
    'PASS: cold restart retains explicit weekly hours 7 and 0, Unknown, stable routes, edited names/value and restored lifecycle.'
} finally {
    if ($script:appProcess -and !$script:appProcess.HasExited) {
        $script:appProcess.Kill()
        [void]$script:appProcess.WaitForExit(8000)
    }
    $env:LOCALAPPDATA = $originalLocal
    $env:DOTNET_ROOT = $originalDotnet
    Write-Host "Synthetic smoke workspace: $fixture"
}
