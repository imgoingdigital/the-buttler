@echo off
echo ========================================
echo   Buttler Small Build (5 MB)
echo   Requires .NET 8 Runtime
echo ========================================
echo.

powershell -ExecutionPolicy Bypass -File "%~dp0build-portable-small.ps1"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Build failed!
    pause
)
