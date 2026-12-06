# Doldam Hospital Management System

A C# WinForms (.NET 8, Windows) Hospital Management System backed by PostgreSQL 16 in Docker, built with `Npgsql` and pure code-based UI (no designer files).

## Project Structure

- `DoldamHospital.csproj` — .NET 8 WinForms project referencing `Npgsql`
- `Program.cs` — Application entry point with Login / Logout loop
- `Db.cs` — PostgreSQL helper (`Query`, `Exec`, `Scalar`, `ExecTransaction`) with `DOLDAM_DB` env var support
- `UI.cs` — Theme (`#008040`) and reusable WinForms control builders
- `LoginForm.cs` — User authentication form (`pgcrypto` `crypt`)
- `MainForm.cs` — Main window with green header and left navigation sidebar
- `Pages.cs` — Home, ADD Room, ADD Doctor, ADD Patient (3 tabs), Bill, Payment, and Admin / Reports pages
- `docker-compose.yml` — PostgreSQL 16 service (`doldam_postgres`)
- `db/init.sql` — Schema, `pgcrypto` extension, and default `admin` / `admin123` seed user

## Prerequisites

- [.NET 8 SDK / Desktop Runtime](https://dotnet.microsoft.com/) (Windows)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

## How to Run

1. Start PostgreSQL in Docker:
   ```powershell
   docker compose up -d
   ```
   Wait a few seconds for PostgreSQL to initialize `db/init.sql`.

2. Run the WinForms application:
   ```powershell
   dotnet run
   ```

3. Sign in with the seeded credentials:
   - **Username:** `admin`
   - **Password:** `admin123`

## Optional Configuration

Override the default connection string using the `DOLDAM_DB` environment variable:

```powershell
$env:DOLDAM_DB="Host=localhost;Port=5434;Database=doldam_hospital;Username=doldam;Password=doldam_pass"
dotnet run
```
