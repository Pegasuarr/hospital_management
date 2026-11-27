@echo off
title Doldam Hospital - PostgreSQL & pgAdmin Docker Starter
color 0B

echo =====================================================================
echo       DOLDAM HOSPITAL MANAGEMENT SYSTEM - DOCKER POSTGRESQL & PGADMIN
echo =====================================================================
echo.

:: 1. Check if Docker is running
echo [1/3] Checking Docker daemon status...
docker info >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo Docker daemon is not responding. Attempting to start Docker Desktop...
    if exist "C:\Program Files\Docker\Docker\Docker Desktop.exe" (
        start "" "C:\Program Files\Docker\Docker\Docker Desktop.exe"
        echo Waiting for Docker Desktop engine to initialize (up to 45 seconds)...
        set /a counter=0
        :wait_loop
        timeout /t 3 /nobreak >nul
        docker info >nul 2>&1
        if %ERRORLEVEL% EQU 0 goto docker_ready
        set /a counter+=3
        if %counter% LEQ 45 (
            echo   ...still initializing Docker engine (%counter%s)...
            goto wait_loop
        )
    )
    echo.
    echo [ERROR] Docker is not running!
    echo Please make sure Docker Desktop is launched and the Linux container engine is started.
    echo Then run this script again.
    echo.
    pause
    exit /b 1
)

:docker_ready
echo [OK] Docker daemon is running.
echo.

:: 2. Launch PostgreSQL & pgAdmin Containers via docker-compose
echo [2/3] Starting Doldam PostgreSQL and pgAdmin containers via Docker Compose...
docker compose up -d

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERROR] Failed to start Docker containers. Check docker-compose.yml.
    pause
    exit /b 1
)

:: 3. Verification & Connection Information
echo.
echo [3/3] Verifying containers status...
docker ps --filter "name=doldam" --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"

echo.
echo =====================================================================
echo  [SUCCESS] Doldam Database & pgAdmin are running in Docker!
echo =====================================================================
echo  1. PGADMIN WEB CONSOLE (DIRECT ACCESS - NO LOGIN REQUIRED):
echo     URL:               http://localhost:5051
echo     Login Screen:      DISABLED (opens directly to your database)
echo     Database Password: doldam123
echo.
echo  2. POSTGRESQL DATABASE:
echo     Host:              localhost
echo     Port:              5433
echo     Database:          doldam_hospital_db
echo     Username:          postgres
echo     Password:          doldam123
echo =====================================================================
echo.
pause
