# Local Development Setup Guide

## Prerequisites

Before running the application, ensure you have these installed:

### 1. .NET SDK (8.0 or later)
Check if .NET is installed:
```powershell
dotnet --version
```

If not installed, download from: https://dotnet.microsoft.com/download

**Installation for Windows**:
```powershell
# Using Chocolatey
choco install dotnet-sdk

# Or download from Microsoft
# https://dotnet.microsoft.com/download/dotnet/8.0
```

### 2. PostgreSQL Database (14+)
Download from: https://www.postgresql.org/download/windows/

**Installation steps**:
- Download PostgreSQL installer
- Run installer (default settings OK)
- Remember the password you set for `postgres` user
- Port: 5432 (default)

**Verify PostgreSQL is running**:
```powershell
# Check if PostgreSQL service is running
Get-Service postgresql-x64-*

# Should show: Running
```

### 3. Entity Framework Core CLI
```powershell
dotnet tool install --global dotnet-ef
```

Verify installation:
```powershell
dotnet ef --version
```

---

## Step 1: Clone/Open Project

```powershell
cd c:\SampleApps\WorkflowAutomation
```

Verify structure:
```powershell
dir src/
# Should show folders:
# WorkflowAutomation.API/
# WorkflowAutomation.Application/
# WorkflowAutomation.Domain/
# WorkflowAutomation.Infrastructure/
```

---

## Step 2: Create Local Database

### Create PostgreSQL Database

Open PowerShell and connect to PostgreSQL:
```powershell
# Connect to PostgreSQL (will prompt for password)
psql -U postgres -h localhost

# In psql prompt, create database:
CREATE DATABASE workflow_automation_dev;

# Create user (optional, use postgres user for dev)
CREATE USER workflow_dev WITH PASSWORD 'dev_password_123';

# Grant privileges
GRANT ALL PRIVILEGES ON DATABASE workflow_automation_dev TO workflow_dev;

# Exit psql
\q
```

Or use pgAdmin GUI (included with PostgreSQL):
1. Open pgAdmin 4
2. Right-click "Databases" → "Create" → "Database"
3. Name: `workflow_automation_dev`
4. Save

---

## Step 3: Configure Connection String

### Update appsettings.Development.json

Open: `src/WorkflowAutomation.API/appsettings.Development.json`

Replace with local database connection:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=workflow_automation_dev;Username=postgres;Password=postgres;Timeout=30"
  },
  "Jwt": {
    "SecretKey": "your-32-character-secret-key-here!!!",
    "Issuer": "workflow-automation-api",
    "Audience": "workflow-automation-clients",
    "AccessTokenExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7
  },
  "AllowedOrigins": [
    "http://localhost:3000",
    "http://localhost:3001",
    "http://127.0.0.1:3000"
  ],
  "Swagger": {
    "Enabled": true
  }
}
```

**Connection String Format**:
```
Host=<server>;Port=5432;Database=<database>;Username=<user>;Password=<password>
```

**Example values**:
- Host: `localhost`
- Port: `5432`
- Database: `workflow_automation_dev`
- Username: `postgres`
- Password: `postgres` (or your postgres password)

---

## Step 4: Install NuGet Packages

```powershell
cd c:\SampleApps\WorkflowAutomation

# Restore all packages
dotnet restore
```

Output should show:
```
Determining projects to restore...
Restored c:\SampleApps\WorkflowAutomation\...
Restore completed in X.XXs
```

If errors occur, ensure:
- Internet connection is active
- NuGet.org is accessible
- No proxy blocking

---

## Step 5: Run Database Migrations

Navigate to Infrastructure project:
```powershell
cd src/WorkflowAutomation.Infrastructure
```

### Apply all migrations:
```powershell
# Creates database schema and tables
dotnet ef database update

# Or with verbose output
dotnet ef database update --verbose
```

Expected output:
```
Build started...
Build succeeded.
Applying migration '001_InitialTenantSchema'...
Applying migration '002_AddUsersAndAuth'...
Applying migration '003_AddUsersAndRBAC'...
Applying migration '004_AddWorkflowDefinitions'...
Applying migration '005_AddWorkflowExecution'...
Applying migration '006_AddSecurityHardeningFields'...
Done. Applying 6 migrations succeeded.
```

### Verify in PostgreSQL

```powershell
psql -U postgres -d workflow_automation_dev -h localhost

# List tables
\dt app.*

# Should show tables like:
# - tenants
# - users
# - refresh_tokens
# - roles
# - teams
# - workflows
# - audit_logs
# etc.

# Exit
\q
```

or check in pgAdmin:
1. Connect to `workflow_automation_dev` database
2. Expand "Schemas" → public → "Tables"
3. Should see `app.*` tables

---

## Step 6: Build the Solution

Navigate back to root:
```powershell
cd c:\SampleApps\WorkflowAutomation
```

Build all projects:
```powershell
# Full rebuild
dotnet build

# Or with verbose output
dotnet build --verbose

# Release build (optimized)
dotnet build -c Release
```

Expected output:
```
Build started at 2:30 PM...
WorkflowAutomation.Domain -> bin\Debug\net8.0\WorkflowAutomation.Domain.dll
WorkflowAutomation.Infrastructure -> bin\Debug\net8.0\WorkflowAutomation.Infrastructure.dll
WorkflowAutomation.Application -> bin\Debug\net8.0\WorkflowAutomation.Application.dll
WorkflowAutomation.API -> bin\Debug\net8.0\WorkflowAutomation.API.dll

Build succeeded. 0 Warning(s)
```

**If build fails**:
- Check .NET version: `dotnet --version`
- Restore packages again: `dotnet restore`
- Clean build: `dotnet clean && dotnet build`

---

## Step 7: Run the Application

### Option A: Using dotnet CLI

```powershell
cd src/WorkflowAutomation.API

# Development mode (watches for changes)
dotnet run

# Or with release configuration
dotnet run -c Release
```

Expected output:
```
info: WorkflowAutomation.API.Program[0]
      Application starting in Development environment

info: WorkflowAutomation.API.Program[0]
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
      Application started. Press Ctrl+C to exit
```

### Option B: Using Visual Studio Code

1. Open in VS Code:
   ```powershell
   code c:\SampleApps\WorkflowAutomation
   ```

2. Press `Ctrl+F5` or use Debug menu → "Start Without Debugging"

3. Select ".NET 8.0" when prompted

### Option C: Using Visual Studio

1. Open solution:
   ```powershell
   start WorkflowAutomation.sln
   ```

2. Build → Build Solution (`Ctrl+Shift+B`)

3. Debug → Start Without Debugging (`Ctrl+Alt+F5`)

---

## Step 8: Verify Application is Running

### Check API Health

Open browser or use PowerShell:

```powershell
# Health check endpoints
curl -k https://localhost:5001/health/live
curl -k https://localhost:5001/health/ready
curl -k https://localhost:5001/health/startup
```

Expected response:
```json
{
  "status": "Healthy"
}
```

### Access Swagger Documentation

Open browser:
```
https://localhost:5001/swagger/index.html
```

Should display:
- API endpoint list
- Request/response schemas
- "Try it out" functionality

**Note**: Uses self-signed certificate in dev, so ignore HTTPS warning

---

## Step 9: Seed Initial Data (Optional)

### Create Test Tenant and User

Use Swagger UI:

1. **Create Tenant** - POST `/api/v1/tenants`
   ```json
   {
     "name": "Test Company",
     "slug": "test-company",
     "plan": "Professional"
   }
   ```

2. **Create User** - POST `/api/v1/auth/register`
   ```json
   {
     "email": "admin@test-company.local",
     "password": "SecurePassword123!",
     "firstName": "Admin",
     "lastName": "User",
     "tenantSlug": "test-company"
   }
   ```

3. **Login** - POST `/api/v1/auth/login`
   ```json
   {
     "email": "admin@test-company.local",
     "password": "SecurePassword123!",
     "tenantSlug": "test-company"
   }
   ```

---

## Common Issues & Solutions

### Issue 1: "dotnet is not recognized"
**Solution**: Add .NET to PATH:
```powershell
# Restart PowerShell
# Or add to PATH:
[Environment]::SetEnvironmentVariable("Path", "$env:Path;C:\Program Files\dotnet", "User")
```

### Issue 2: "Database connection refused"
**Solution**: Verify PostgreSQL is running:
```powershell
# Check service
Get-Service postgresql-x64-* | Start-Service

# Or test connection
psql -U postgres -h localhost -c "SELECT 1"
```

### Issue 3: "Migration failed"
**Solution**: Check for issues:
```powershell
# See migration status
dotnet ef migrations list

# Check for pending migrations
dotnet ef migrations pending

# Revert last migration if needed
dotnet ef database update <previous-migration-name>
```

### Issue 4: "Port 5001 already in use"
**Solution**: Kill process using port:
```powershell
# Find process using port 5001
netstat -ano | findstr :5001

# Kill process (replace PID)
taskkill /PID <PID> /F

# Or use different port
dotnet run --urls https://localhost:5002
```

### Issue 5: "HTTPS certificate error"
**Solution**: Trust development certificate:
```powershell
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

---

## Development Workflow

### 1. Make Code Changes
Edit `.cs` files as needed

### 2. Rebuild (if not auto-rebuilding)
```powershell
dotnet build
```

### 3. If Database Schema Changed
Create and apply migration:
```powershell
cd src/WorkflowAutomation.Infrastructure

# Create migration
dotnet ef migrations add YourMigrationName

# Apply migration
dotnet ef database update
```

### 4. Restart Application
`Ctrl+C` in terminal, then:
```powershell
dotnet run
```

### 5. Test with Swagger
Navigate to: `https://localhost:5001/swagger`

---

## Debugging

### Enable Debug Logging

Update `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  }
}
```

### Debug in VS Code

Create `.vscode/launch.json`:
```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": ".NET Core Launch",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build",
      "program": "${workspaceFolder}/src/WorkflowAutomation.API/bin/Debug/net8.0/WorkflowAutomation.API.dll",
      "args": [],
      "cwd": "${workspaceFolder}/src/WorkflowAutomation.API",
      "stopAtEntry": false,
      "serverReadyAction": {
        "pattern": "\\bNow listening on:\\s+(https?://\\S+)",
        "uriFormat": "{0}",
        "action": "openExternally"
      }
    }
  ]
}
```

---

## Quick Start Summary

```powershell
# 1. Install .NET 8.0 SDK
# 2. Install PostgreSQL
# 3. dotnet tool install --global dotnet-ef

# 4. Create database
psql -U postgres
CREATE DATABASE workflow_automation_dev;
\q

# 5. Update connection string in appsettings.Development.json
# 6. dotnet restore
# 7. cd src/WorkflowAutomation.Infrastructure && dotnet ef database update
# 8. cd ../.. && dotnet build
# 9. cd src/WorkflowAutomation.API && dotnet run
# 10. Open https://localhost:5001/swagger
```

---

## Project Structure

```
WorkflowAutomation/
├── src/
│   ├── WorkflowAutomation.API/           ← Web API entry point
│   │   ├── Controllers/
│   │   ├── Middleware/                  ← Security middleware
│   │   ├── Program.cs                   ← App bootstrap
│   │   └── appsettings.*.json           ← Configuration
│   ├── WorkflowAutomation.Application/   ← Business logic
│   │   ├── Features/                    ← Use cases
│   │   └── Validation/
│   ├── WorkflowAutomation.Domain/        ← Domain models
│   │   └── Aggregates/                  ← entities
│   └── WorkflowAutomation.Infrastructure/ ← Data access
│       ├── Persistence/                 ← EF Core + migrations
│       ├── Security/                    ← Security services
│       └── Auth/                        ← Authentication
├── tests/
│   ├── WorkflowAutomation.API.Tests/
│   ├── WorkflowAutomation.Application.Tests/
│   ├── WorkflowAutomation.Domain.Tests/
│   └── WorkflowAutomation.Infrastructure.Tests/
└── docker-compose.yml                   ← Container orchestration
```

---

## Next Steps

Once running locally:

1. **Run Tests**:
   ```powershell
   dotnet test
   ```

2. **Create Initial Data** via Swagger

3. **Explore API** endpoints in Swagger UI

4. **Read Documentation**:
   - [SECURITY-HARDENING-GUIDE.md](../SECURITY-HARDENING-GUIDE.md)
   - [IMPLEMENTATION-COMPLETE.md](../IMPLEMENTATION-COMPLETE.md)
   - [PRD-WorkflowAutomation.md](../PRD-WorkflowAutomation.md)

---

## Support

If you encounter issues:

1. Check error messages in terminal
2. Review logs: `src/WorkflowAutomation.API/logs/`
3. Check database: `pgAdmin` or `psql`
4. Verify ports: `netstat -ano | findstr :5001`
5. Review this guide for common issues
