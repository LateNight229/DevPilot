[CmdletBinding()]
param([switch]$Scheduler)

$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '../..')
$sdk = Join-Path $env:LOCALAPPDATA 'DevPilot/sdk10'
if (Test-Path "$sdk/dotnet.exe") {
    $env:DOTNET_ROOT = $sdk
    $env:Path = "$sdk;$env:Path"
}
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$root = Join-Path $env:TEMP ("DP14-" + [guid]::NewGuid().ToString("N"))
$web = Join-Path $root 'web'
$restore = Join-Path $root 'restore'

function Invoke-Checked {
    param([string]$Program, [string[]]$Arguments)
    & $Program @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Program exit $LASTEXITCODE" }
}

New-Item -ItemType Directory -Path $root | Out-Null
Write-Host "Fixture $root"
Invoke-Checked dotnet @('build','src/DevPilot.Web','-c','Release','-p:Platform=x64','-p:RestoreLockedMode=true','-o',$web)
Copy-Item src/DevPilot.Web/wwwroot $web -Recurse
Copy-Item $web $restore -Recurse
Invoke-Checked dotnet @('test','ProjectOS.sln','-c','Release','-p:Platform=x64','-p:RestoreLockedMode=true')
$migration = Invoke-Checked dotnet @("$web/DevPilot.Web.dll",'--migrate-fixture')
$inventory = $migration[0] | ConvertFrom-Json
Write-Host "Backup $($inventory.output) and migration $($migration[1])"
Invoke-Checked python @("$PSScriptRoot/migration.py",$inventory.output,$migration[1])
$lifecycle = Join-Path $root 'lifecycle'
Copy-Item $web $lifecycle -Recurse
Invoke-Checked node @("$PSScriptRoot/lifecycle.cjs",$lifecycle)
Invoke-Checked node @("$PSScriptRoot/portfolio.cjs",$web)
Invoke-Checked node @("$PSScriptRoot/formats.cjs",$web)
Invoke-Checked node @("$PSScriptRoot/metrics.cjs",$web)
Invoke-Checked python @("$PSScriptRoot/backup.py",$web,$restore)
Invoke-Checked node @("$PSScriptRoot/security.cjs",$restore)
if ($Scheduler) { Invoke-Checked python @("$PSScriptRoot/scheduler.py",$restore) }
