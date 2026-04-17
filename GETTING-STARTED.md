# 🚀 Getting Started - Choose Your Path

## Quick Decision Tree

```
Do you have PostgreSQL already installed?
├─ YES → Start with QUICK-START.md (5 min setup)
└─ NO → Choose below:
    ├─ "I have Docker installed" → DOCKER-SETUP.md (10 min setup)
    └─ "I prefer native installation" → LOCAL-DEVELOPMENT-SETUP.md (30 min setup)
```

---

## Setup Options

### 🐳 **Option 1: Docker (Recommended for Quick Setup)**
- ⏱️ **Time**: ~10 minutes total
- 💾 **Storage**: ~500 MB
- 🎯 **Best for**: New developers, quick evaluation, no native PostgreSQL conflict
- 📖 **Guide**: [DOCKER-SETUP.md](DOCKER-SETUP.md)

**Quick start**:
```powershell
docker-compose up -d
cd src/WorkflowAutomation.Infrastructure && dotnet ef database update
cd ../.. && dotnet build && cd src/WorkflowAutomation.API && dotnet run
```

---

### 🖥️ **Option 2: Native PostgreSQL (Recommended for Development)**
- ⏱️ **Time**: ~30 minutes total
- 💾 **Storage**: ~1 GB
- 🎯 **Best for**: Intensive local development, database debugging
- 📖 **Guide**: [LOCAL-DEVELOPMENT-SETUP.md](LOCAL-DEVELOPMENT-SETUP.md)

**Quick start**:
```powershell
# Install .NET 8.0 SDK & PostgreSQL
# Create database: CREATE DATABASE workflow_automation_dev;
dotnet restore
cd src/WorkflowAutomation.Infrastructure && dotnet ef database update
cd ../.. && dotnet build && cd src/WorkflowAutomation.API && dotnet run
```

---

### ⚡ **Option 3: Quick Reference Only**
- ⏱️ **Time**: ~5 minutes if you already have everything
- 🎯 **Best for**: Experienced developers who just need reminders
- 📖 **Guide**: [QUICK-START.md](QUICK-START.md)

---

## Prerequisites by Option

### Docker Setup Requires:
- [ ] Docker Desktop installed
- [ ] ~5 GB free disk space

### Native Setup Requires:
- [ ] .NET 8.0 SDK
- [ ] PostgreSQL 14+
- [ ] ~2 GB free disk space

### Quick Start Requires:
- [ ] All of the above (Docker OR Native)
- [ ] Already installed and configured

---

## Step-by-Step by Option

### 🐳 Docker Path (Fastest)

```powershell
# Step 1: Install Docker Desktop (if not done)
# From: https://www.docker.com/products/docker-desktop

# Step 2: Start containers
cd c:\SampleApps\WorkflowAutomation
docker-compose up -d

# Step 3: Create database
docker exec -it workflow-postgres psql -U postgres -c "CREATE DATABASE workflow_automation_dev;"

# Step 4: Setup .NET
dotnet restore

# Step 5: Migrate database
cd src/WorkflowAutomation.Infrastructure
dotnet ef database update
cd ../..

# Step 6: Build
dotnet build

# Step 7: Run
cd src/WorkflowAutomation.API
dotnet run

# Step 8: Access
# https://localhost:5001/swagger
```

**Total Time**: ~10 minutes

---

### 🖥️ Native PostgreSQL Path (Most Flexible)

```powershell
# Step 1: Install .NET SDK (if not done)
# From: https://dotnet.microsoft.com/download/dotnet/8.0
dotnet --version  # Should be 8.0+

# Step 2: Install PostgreSQL (if not done)
# From: https://www.postgresql.org/download/windows/
# Default settings are fine

# Step 3: Install EF CLI
dotnet tool install --global dotnet-ef

# Step 4: Create database
psql -U postgres
CREATE DATABASE workflow_automation_dev;
\q

# Step 5: Navigate to project
cd c:\SampleApps\WorkflowAutomation

# Step 6: Install dependencies
dotnet restore

# Step 7: Migrate database
cd src/WorkflowAutomation.Infrastructure
dotnet ef database update
cd ../..

# Step 8: Build
dotnet build

# Step 9: Run
cd src/WorkflowAutomation.API
dotnet run

# Step 10: Access
# https://localhost:5001/swagger
```

**Total Time**: ~30 minutes (includes installations)

---

### ⚡ Quick Start Path (Everything Pre-installed)

```powershell
cd c:\SampleApps\WorkflowAutomation
dotnet restore
cd src/WorkflowAutomation.Infrastructure
dotnet ef database update
cd ../..
dotnet build
cd src/WorkflowAutomation.API
dotnet run
```

**Total Time**: ~5 minutes

---

## Verification Checklist

After setup, verify everything works:

### ✅ All Paths

```powershell
# 1. API running
curl -k https://localhost:5001/health/live
# Expected: {"status":"Healthy"}

# 2. Swagger accessible
# Open: https://localhost:5001/swagger
# Should see API documentation
```

---

## Common Issues & Quick Fixes

| Issue | Docker Fix | Native Fix |
|-------|------------|-----------|
| **Port 5432 in use** | `docker-compose down` + restart | `netstat -ano \| findstr :5432` + `taskkill /PID <PID> /F` |
| **dotnet not found** | Reinstall .NET SDK | Add to PATH or reinstall |
| **Cannot access DB** | `docker ps` to verify container | `psql -U postgres` to test |
| **SSL certificate error** | Docker handles it | `dotnet dev-certs https --trust` |
| **Port 5001 in use** | Restart app in container | Kill process or use different port |

See detailed guides for more solutions.

---

## Project Structure

```
WorkflowAutomation/
├── 📖 LOCAL-DEVELOPMENT-SETUP.md (this is the detailed manual guide)
├── 📖 DOCKER-SETUP.md (this is the Docker guide)
├── 📖 QUICK-START.md (this is the quick reference)
├── 📖 SECURITY-HARDENING-GUIDE.md (security implementation details)
├── 📖 IMPLEMENTATION-COMPLETE.md (what was built)
├── docker-compose.yml (containers definition)
├── docker-compose.override.yml (local overrides)
├── Dockerfile.api (API container image)
├── src/
│   ├── WorkflowAutomation.API/
│   │   ├── Program.cs (app bootstrap - fully hardened!)
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json (for local dev)
│   │   ├── appsettings.Production.json (template for prod)
│   │   ├── Controllers/
│   │   └── Middleware/
│   ├── WorkflowAutomation.Application/
│   ├── WorkflowAutomation.Domain/
│   └── WorkflowAutomation.Infrastructure/
│       └── Persistence/Migrations/
│           └── 006_AddSecurityHardeningFields.cs (NEW!)
└── tests/
```

---

## Next Steps After Setup

### 1. Test the API
```powershell
# Open in browser
https://localhost:5001/swagger

# Try endpoints:
# GET /health/live
# POST /api/v1/auth/login
```

### 2. Create Test Data
Use Swagger UI to:
- Create a tenant
- Create a user
- Test login

### 3. Run Tests
```powershell
dotnet test
```

### 4. Explore Code
- Security features: `src/WorkflowAutomation.API/Middleware/`
- Business logic: `src/WorkflowAutomation.Application/Features/`
- Data access: `src/WorkflowAutomation.Infrastructure/`

### 5. Make Changes & Debug
- Edit `.cs` files
- `dotnet build`
- `dotnet run`
- Test in Swagger UI

---

## Recommended Setup

```
For Beginners          → Docker Setup (easiest)
For Development        → Native Setup (most flexibility)
For DevOps/CI-CD       → Docker Setup (containerized)
For Database Debugging → Native Setup
```

---

## Getting Help

1. **Setup issues?** → Check relevant guide ([Docker](DOCKER-SETUP.md) / [Native](LOCAL-DEVELOPMENT-SETUP.md))
2. **Quick reference?** → [QUICK-START.md](QUICK-START.md)
3. **Build/migration issues?** → [LOCAL-DEVELOPMENT-SETUP.md - Common Issues](LOCAL-DEVELOPMENT-SETUP.md#common-issues--solutions)
4. **Security questions?** → [SECURITY-HARDENING-GUIDE.md](SECURITY-HARDENING-GUIDE.md)
5. **What was built?** → [IMPLEMENTATION-COMPLETE.md](IMPLEMENTATION-COMPLETE.md)

---

## File Reference

| File | Purpose | Time |
|------|---------|------|
| [LOCAL-DEVELOPMENT-SETUP.md](LOCAL-DEVELOPMENT-SETUP.md) | Detailed manual setup guide | 30 min |
| [DOCKER-SETUP.md](DOCKER-SETUP.md) | Docker-based setup guide | 10 min |
| [QUICK-START.md](QUICK-START.md) | Quick reference checklist | 5 min |
| [SECURITY-HARDENING-GUIDE.md](SECURITY-HARDENING-GUIDE.md) | Security implementation | Reference |
| [IMPLEMENTATION-COMPLETE.md](IMPLEMENTATION-COMPLETE.md) | What was built | Reference |

---

## I'm Ready! 

### 🐳 Start Docker: [DOCKER-SETUP.md →](DOCKER-SETUP.md)

### 🖥️ Start Native: [LOCAL-DEVELOPMENT-SETUP.md →](LOCAL-DEVELOPMENT-SETUP.md)

### ⚡ Quick Reference: [QUICK-START.md →](QUICK-START.md)

---

**Good luck! Happy coding! 🎉**
