@echo off
setlocal
cd /d "%~dp0"
if exist "%LOCALAPPDATA%\DevPilot\sdk10\dotnet.exe" (
    set "DOTNET_ROOT=%LOCALAPPDATA%\DevPilot\sdk10"
    set "PATH=%LOCALAPPDATA%\DevPilot\sdk10;%PATH%"
)
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"
set "DP_BUILD=%LOCALAPPDATA%\DevPilot\DP05-build"
dotnet build src\DevPilot.Web -c Release -p:Platform=x64 -o "%DP_BUILD%"
if errorlevel 1 goto failed
xcopy "src\DevPilot.Web\wwwroot" "%DP_BUILD%\wwwroot\" /E /I /Y /Q
if errorlevel 1 goto failed
cd /d "%DP_BUILD%"
set "DP_OPEN=--open"
if "%~1"=="--serve" set "DP_OPEN="
dotnet DevPilot.Web.dll %DP_OPEN%
if errorlevel 1 goto failed
exit /b 0
:failed
echo DevPilot failed. Check SDK 10.0.404 and port 51842.
pause
exit /b 1
