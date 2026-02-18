@echo off
REM ============================================
REM  Cozy Comfort - Windows Stop Script
REM ============================================

echo.
echo Stopping Cozy Comfort services...

REM Kill processes listening on port 5145 (CozyService API)
for /f "tokens=5" %%a in ('netstat -aon ^| findstr ":5145" ^| findstr "LISTENING"') do (
    taskkill /F /PID %%a >nul 2>nul
    echo   CozyService (PID %%a) stopped
)

REM Kill processes listening on port 5095 (CozyApp Web)
for /f "tokens=5" %%a in ('netstat -aon ^| findstr ":5095" ^| findstr "LISTENING"') do (
    taskkill /F /PID %%a >nul 2>nul
    echo   CozyApp (PID %%a) stopped
)

echo   All services stopped
echo.
pause
