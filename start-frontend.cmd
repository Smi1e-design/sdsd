@echo off
setlocal
cd /d "%~dp0src\Frontend"

if /i "%1"=="-Install" (
  call npm.cmd install
  if errorlevel 1 exit /b %errorlevel%
)

call npm.cmd run dev

