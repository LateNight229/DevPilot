@echo off
setlocal
cd /d "%~dp0"
if exist "%LOCALAPPDATA%\DevPilot\sdk10\dotnet.exe" (
    set "DOTNET_ROOT=%LOCALAPPDATA%\DevPilot\sdk10"
    set "PATH=%LOCALAPPDATA%\DevPilot\sdk10;%PATH%"
)
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"
dotnet run --project src\DevPilot.Web -c Release -p:Platform=x64 --no-launch-profile -- --open
if errorlevel 1 (
    echo DevPilot DP01 failed. Check SDK 10.0.404 and port 51841.
    pause
    exit /b 1
)
