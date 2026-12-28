@echo off
setlocal
cd /d "%~dp0"
if exist "%LOCALAPPDATA%\DevPilot\sdk10\dotnet.exe" (
    set "DOTNET_ROOT=%LOCALAPPDATA%\DevPilot\sdk10"
    set "PATH=%LOCALAPPDATA%\DevPilot\sdk10;%PATH%"
)
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"
set "DP_BUILD=%LOCALAPPDATA%\DevPilot\DP14-build"
dotnet build src\DevPilot.Web -c Release -p:Platform=x64 -p:RestoreLockedMode=true -o "%DP_BUILD%"
if errorlevel 1 goto failed
xcopy "src\DevPilot.Web\wwwroot" "%DP_BUILD%\wwwroot\" /E /I /Y /Q
if errorlevel 1 goto failed
cd /d "%DP_BUILD%"
set "DP_OPEN=--open"
if /i "%~1"=="--serve" set "DP_OPEN="
if /i "%~1"=="--smoke-fixture" set "DP_OPEN=--smoke-fixture"
dotnet DevPilot.Web.dll %DP_OPEN%
if errorlevel 1 goto failed
exit /b 0
:failed
echo DevPilot failed. Check SDK 10.0.404, locked packages, workspace lock and port 51842.
if /i not "%~1"=="--smoke-fixture" pause
exit /b 1
