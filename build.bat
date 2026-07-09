@echo off
echo Building Kagoj...
powershell -ExecutionPolicy Bypass -File "%~dp0build.ps1"
pause
