@echo off
setlocal
cd /d "%~dp0"

set "ADMIN_PORT=5098"
for /l %%P in (5098,1,5108) do (
  netstat -ano | findstr /R /C:":%%P .*LISTENING" >nul
  if errorlevel 1 (
    set "ADMIN_PORT=%%P"
    goto :admin_port_selected
  )
)
:admin_port_selected

echo Starting Maza API in a new PowerShell window...
start "Maza API" powershell -NoExit -Command "Set-Location '%~dp0'; .\start-backend.cmd"

echo Starting frontend in a new PowerShell window...
start "Maza Frontend" powershell -NoExit -Command "Set-Location '%~dp0'; .\start-frontend.cmd"

echo Starting admin in a new PowerShell window...
start "Maza Admin" powershell -NoExit -Command "$env:ADMIN_PORT='%ADMIN_PORT%'; Set-Location '%~dp0'; .\start-admin.cmd"

echo.
echo Waiting for services to come online...
powershell -NoProfile -Command ^
  "$checks = @(@{ Name = 'Backend'; Port = 5253 }, @{ Name = 'Frontend'; Port = 5173 }, @{ Name = 'Admin'; Port = %ADMIN_PORT% });" ^
  "foreach ($check in $checks) {" ^
  "  $ready = $false;" ^
  "  foreach ($attempt in 1..20) {" ^
  "    try {" ^
  "      if ((Test-NetConnection -ComputerName localhost -Port $check.Port -WarningAction SilentlyContinue).TcpTestSucceeded) {" ^
  "        $ready = $true; break;" ^
  "      }" ^
  "    } catch {}" ^
  "    Start-Sleep -Milliseconds 750;" ^
  "  }" ^
  "  if ($ready) {" ^
  "    Write-Host ('[OK]   {0} on port {1}' -f $check.Name, $check.Port)" ^
  "  } else {" ^
  "    Write-Host ('[FAIL] {0} on port {1}' -f $check.Name, $check.Port)" ^
  "  }" ^
  "}"

echo.
echo Backend health: http://localhost:5253/health
echo Frontend:       http://localhost:5173
echo Admin:          http://localhost:%ADMIN_PORT%
