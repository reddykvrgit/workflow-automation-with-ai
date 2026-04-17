# Quick Setup Checklist

Copy and paste these commands in order to get up and running quickly!

## Prerequisites Check (≈5 minutes)

```powershell
# 1. Check .NET SDK installed
dotnet --version

# If not installed, download from:
# https://dotnet.microsoft.com/download/dotnet/8.0

# 2. Check PostgreSQL running
Get-Service postgresql-x64-* | Select-Object Status

# If not installed:
# https://www.postgresql.org/download/windows/

# 3. Install EF CLI
dotnet tool install --global dotnet-ef
```

---

## Database Setup (≈3 minutes)

```powershell
# Connect to PostgreSQL
psql -U postgres -h localhost

# Paste these SQL commands:
CREATE DATABASE workflow_automation_dev;
\q
```

---

## Project Setup (≈5 minutes)

```powershell
# Navigate to project
cd c:\SampleApps\WorkflowAutomation

# Install dependencies
dotnet restore

# Apply migrations
cd src/WorkflowAutomation.Infrastructure
dotnet ef database update

# Return to root
cd ..\..
```

---

## Build & Run (≈3 minutes)

```powershell
# Build solution
dotnet build

# Run API
cd src/WorkflowAutomation.API
dotnet run

# Should print:
# Now listening on: https://localhost:5001
# Now listening on: http://localhost:5000
```

---

## Access Application (≈1 minute)

Open in browser:
```
https://localhost:5001/swagger
```

---

## Total Time: ~17 minutes ⏱️

---

## If You Hit Issues

### "dotnet not found"
```powershell
# Reinstall or add to PATH
# https://dotnet.microsoft.com/download/dotnet/8.0
```

### "Cannot access PostgreSQL"
```powershell
# Confirm service running
Get-Service postgresql-x64-* | Start-Service

# Test connection
psql -U postgres -h localhost -c "SELECT 1"
```

### "Migration failed"
```powershell
cd src/WorkflowAutomation.Infrastructure
dotnet ef migrations list
dotnet ef database update --verbose
```

### "Port 5001 in use"
```powershell
# Kill process
netstat -ano | findstr :5001
taskkill /PID <PID> /F

# Or use different port
dotnet run --urls https://localhost:5002
```

### "HTTPS certificate error"
```powershell
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

---

## Success Indicators ✅

- [ ] `dotnet --version` returns 8.0 or higher
- [ ] `dotnet test` runs with no errors
- [ ] PostgreSQL database created
- [ ] Migrations applied successfully
- [ ] `dotnet build` succeeds
- [ ] App runs on `https://localhost:5001`
- [ ] Swagger UI loads
- [ ] Can call `/health/live` endpoint

---

## Testing Endpoints with PowerShell

```powershell
# Health endpoints
curl -k https://localhost:5001/health/live
curl -k https://localhost:5001/health/ready
curl -k https://localhost:5001/health/startup

# Should return: {"status":"Healthy"}
```

---

## Full Detailed Guide

See: [LOCAL-DEVELOPMENT-SETUP.md](LOCAL-DEVELOPMENT-SETUP.md)

---

## Connection String Reference

For **Development** (appsettings.Development.json):
```
Host=localhost;Port=5432;Database=workflow_automation_dev;Username=postgres;Password=postgres;Timeout=30
```

For **Production** (appsettings.Production.json):
```
Host=<prod-host>;Port=5432;Database=workflow_automation_prod;Username=<prod-user>;Password=<prod-password>;sslmode=Require;
```

---

## Environment Variables (Optional)

Instead of editing config files, you can set env vars:

```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=workflow_automation_dev;Username=postgres;Password=postgres;Timeout=30"
$env:Jwt__SecretKey="your-32-character-secret-key-here!!!"
$env:ASPNETCORE_ENVIRONMENT="Development"

dotnet run
```

---

## Next Commands After Running

```powershell
# Stop and restart app
# Press Ctrl+C

# Rebuild after code changes
dotnet build
dotnet run

# Run tests
dotnet test

# Create migration after model changes
cd src/WorkflowAutomation.Infrastructure
dotnet ef migrations add YourMigrationName
dotnet ef database update
```
