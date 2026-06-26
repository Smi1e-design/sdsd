@echo off
setlocal
cd /d "%~dp0"
dotnet run --project .\src\Backend\API\Maza.API.csproj -p:RestoreIgnoreFailedSources=true -p:NuGetAudit=false
