@echo off
title Doldam Hospital - Stop PostgreSQL Docker
color 0C

echo =====================================================================
echo       STOPPING DOLDAM HOSPITAL POSTGRESQL DOCKER CONTAINER
echo =====================================================================
echo.

docker compose down

echo.
echo [OK] Doldam PostgreSQL container stopped.
echo.
pause
