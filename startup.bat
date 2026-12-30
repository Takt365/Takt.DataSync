@echo off
setlocal EnableExtensions
cd /d "%~dp0"
dotnet watch --project src/Takt.Sync run
exit /b %ERRORLEVEL%
