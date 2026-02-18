@echo off
REM ============================================
REM  Cozy Comfort - Windows Run Script
REM  Run this from the project root folder:
REM    run.bat
REM ============================================

setlocal enabledelayedexpansion
cd /d "%~dp0"

echo.
echo ===================================================
echo       Cozy Comfort - Project Runner (Windows)
echo ===================================================
echo.

REM ----------------------------
REM 1. Check .NET SDK
REM ----------------------------
echo [1/5] Checking .NET SDK...
where dotnet >nul 2>nul
if %ERRORLEVEL% neq 0 (
    echo ERROR: .NET SDK not found!
    echo Download it from: https://dotnet.microsoft.com/download
    exit /b 1
)
for /f "tokens=*" %%i in ('dotnet --version') do set DOTNET_VER=%%i
echo   .NET SDK %DOTNET_VER% found

REM ----------------------------
REM 2. Restore packages
REM ----------------------------
echo.
echo [2/5] Restoring NuGet packages...
dotnet restore CozyService\CozyService.csproj --verbosity quiet
if %ERRORLEVEL% neq 0 (
    echo ERROR: Failed to restore CozyService packages.
    exit /b 1
)
dotnet restore CozyApp\CozyComfortApp.csproj --verbosity quiet
if %ERRORLEVEL% neq 0 (
    echo ERROR: Failed to restore CozyApp packages.
    exit /b 1
)
echo   Packages restored

REM ----------------------------
REM 3. Build both projects
REM ----------------------------
echo.
echo [3/5] Building projects...
dotnet build CozyService\CozyService.csproj --verbosity quiet --no-restore
if %ERRORLEVEL% neq 0 (
    echo ERROR: CozyService build failed.
    exit /b 1
)
dotnet build CozyApp\CozyComfortApp.csproj --verbosity quiet --no-restore
if %ERRORLEVEL% neq 0 (
    echo ERROR: CozyApp build failed.
    exit /b 1
)
echo   Build successful

REM ----------------------------
REM 4. Kill any existing instances on ports 5145 and 5095
REM ----------------------------
echo.
echo [4/5] Cleaning up old processes...
for /f "tokens=5" %%a in ('netstat -aon ^| findstr ":5145" ^| findstr "LISTENING"') do (
    taskkill /F /PID %%a >nul 2>nul
)
for /f "tokens=5" %%a in ('netstat -aon ^| findstr ":5095" ^| findstr "LISTENING"') do (
    taskkill /F /PID %%a >nul 2>nul
)
timeout /t 1 /nobreak >nul
echo   Ports 5145 ^& 5095 cleared

REM ----------------------------
REM 5. Start both services
REM ----------------------------
echo.
echo [5/5] Starting services...

REM Start CozyService (API) in background
echo   Starting CozyService API...
start "CozyService" /B cmd /c "cd /d "%~dp0CozyService" && dotnet run --launch-profile http > %TEMP%\cozyservice.log 2>&1"

REM Wait for API to be ready
echo   Waiting for API...
set ATTEMPTS=0
:wait_api
set /a ATTEMPTS+=1
if %ATTEMPTS% gtr 30 (
    echo   ERROR: CozyService failed to start. Check %TEMP%\cozyservice.log
    exit /b 1
)
timeout /t 1 /nobreak >nul
curl -s -o nul http://localhost:5145/swagger/index.html >nul 2>nul
if %ERRORLEVEL% neq 0 goto wait_api
echo   CozyService API is running

REM Start CozyApp (Web) in background
echo   Starting CozyApp Web...
start "CozyApp" /B cmd /c "cd /d "%~dp0CozyApp" && dotnet run --launch-profile http > %TEMP%\cozyapp.log 2>&1"

REM Wait for Web App to be ready
echo   Waiting for Web App...
set ATTEMPTS=0
:wait_web
set /a ATTEMPTS+=1
if %ATTEMPTS% gtr 30 (
    echo   ERROR: CozyApp failed to start. Check %TEMP%\cozyapp.log
    exit /b 1
)
timeout /t 1 /nobreak >nul
curl -s -o nul http://localhost:5095 >nul 2>nul
if %ERRORLEVEL% neq 0 goto wait_web
echo   CozyApp Web is running

REM ----------------------------
REM Summary
REM ----------------------------
echo.
echo ===================================================
echo   All services are running!
echo ===================================================
echo.
echo   Web App:        http://localhost:5095
echo   API Swagger:    http://localhost:5145/swagger
echo.
echo   -- Login Credentials --
echo.
echo   Seller Login:   http://localhost:5095/Account/Login
echo     Email:    seller@cozy.com
echo     Password: Seller@2026
echo.
echo   Distributor Login: http://localhost:5095/Account/DistributorLogin
echo     Aura:     auralogistichub@cozy.com     / Aura@2026
echo     Nexus:    nexussupplychain@cozy.com    / Nexus@2026
echo     Velocity: velocitydistribution@cozy.com / Velocity@2026
echo.
echo   To stop: run stop.bat
echo.

REM Keep window open
pause
