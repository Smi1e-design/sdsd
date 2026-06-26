@echo off
setlocal
cd /d "%~dp0"

if not defined ADMIN_PORT set "ADMIN_PORT=5098"
set "DESIRED_ADMIN_PORT=%ADMIN_PORT%"

for /l %%P in (%DESIRED_ADMIN_PORT%,1,5108) do (
  netstat -ano | findstr /R /C:":%%P .*LISTENING" >nul
  if errorlevel 1 (
    set "ADMIN_PORT=%%P"
    goto :port_selected
  )
)

:port_selected
echo Starting admin on http://localhost:%ADMIN_PORT%...
dotnet run --no-launch-profile --project .\src\Admin\Maza.Admin.csproj --urls "http://localhost:%ADMIN_PORT%" -p:RestoreIgnoreFailedSources=true -p:NuGetAudit=false
