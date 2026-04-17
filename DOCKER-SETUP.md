# Docker Setup (Alternative to Manual Setup)

If you prefer not to install PostgreSQL locally, you can use Docker to run everything in containers!

## Prerequisites

### Install Docker Desktop

Download from: https://www.docker.com/products/docker-desktop

**Windows Installation**:
1. Download Docker Desktop for Windows
2. Run installer
3. Enable WSL 2 (Windows Subsystem for Linux)
4. Restart computer
5. Verify: `docker --version`

---

## Start PostgreSQL in Docker (≈2 minutes)

### Option 1: Using docker-compose (Recommended)

Navigate to project root:
```powershell
cd c:\SampleApps\WorkflowAutomation

# Start services (PostgreSQL + pgAdmin)
docker-compose up -d

# Check containers running
docker-compose ps

# Should show:
# PostgreSQL      5432/tcp
# pgAdmin         0.0.0.0:5050->80/tcp
```

### Option 2: Manual docker run

```powershell
# Start PostgreSQL container
docker run -d `
  --name workflow-postgres `
  -e POSTGRES_PASSWORD=postgres `
  -p 5432:5432 `
  postgres:15-alpine

# Verify running
docker ps

# Check logs
docker logs workflow-postgres
```

---

## Create Database (≈1 minute)

```powershell
# Connect to PostgreSQL in container
docker exec -it workflow-postgres psql -U postgres

# Create database
CREATE DATABASE workflow_automation_dev;
\q
```

Or use pgAdmin GUI:
1. Open browser: `http://localhost:5050`
2. Login: admin@admin.com / admin
3. Create server pointing to localhost:5432
4. Create database `workflow_automation_dev`

---

## Configure Connection String

Update `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=workflow_automation_dev;Username=postgres;Password=postgres;Timeout=30"
  }
}
```

---

## Continue with Normal Setup

From here, follow the normal setup:

```powershell
# Install dependencies
dotnet restore

# Apply migrations
cd src/WorkflowAutomation.Infrastructure
dotnet ef database update

# Build & run
cd ../..
dotnet build
cd src/WorkflowAutomation.API
dotnet run
```

---

## Stopping Docker Services

```powershell
# Stop all containers
docker-compose down

# Or stop individual container
docker stop workflow-postgres

# Remove containers completely
docker-compose down -v  # Also removes volumes
```

---

## Docker Compose File Reference

The project includes `docker-compose.yml` and `docker-compose.override.yml`:

### What's Included:
- **PostgreSQL** database
- **pgAdmin** for database management  
- **Prometheus** for metrics
- **Grafana** for visualization

### Start everything:
```powershell
docker-compose up -d
```

### View logs:
```powershell
docker-compose logs -f postgres
docker-compose logs -f pgadmin
```

### Access Services:
- PostgreSQL: `localhost:5432`
- pgAdmin: `http://localhost:5050`
- Prometheus: `http://localhost:9090`
- Grafana: `http://localhost:3000`

---

## Useful Docker Commands

```powershell
# List all containers
docker ps -a

# View container logs
docker logs workflow-postgres

# Execute command in container
docker exec -it workflow-postgres bash

# Connect to PostgreSQL in container
docker exec -it workflow-postgres psql -U postgres -d workflow_automation_dev

# Stop container
docker stop workflow-postgres

# Start container
docker start workflow-postgres

# Remove container
docker rm workflow-postgres

# View container stats
docker stats

# Clean up unused resources
docker system prune -a
```

---

## Rebuild Docker Image

If you modify the Dockerfile:

```powershell
# Rebuild image
docker-compose build

# Rebuild and start
docker-compose up --build -d
```

---

## Environment Variables in Docker

Override settings via environment variables:

```powershell
# Create .env file in project root
cat > .env << EOF
DB_HOST=postgres
DB_PORT=5432
DB_NAME=workflow_automation_dev
DB_USER=postgres
DB_PASSWORD=postgres
EOF

# docker-compose automatically reads .env
docker-compose up -d
```

---

## Troubleshooting Docker

### Container won't start
```powershell
# Check logs
docker-compose logs postgres

# Rebuild
docker-compose down
docker-compose up --build -d
```

### Port already in use
```powershell
# Kill process using port
Get-NetTCPConnection -LocalPort 5432 | Stop-Process -Force

# Or use different port in docker-compose.override.yml
# Change: ports: - "5432:5432" to "5433:5432"
```

### Cannot connect to PostgreSQL
```powershell
# Verify container is running
docker-compose ps

# Check if PostgreSQL is accepting connections
docker exec workflow-postgres pg_isready -U postgres
```

### Out of disk space
```powershell
# Clean up unused images/containers
docker system prune -a --volumes
```

---

## Total Setup Time with Docker: ~10 minutes ⏱️

vs ~30 minutes for manual PostgreSQL installation

---

## Comparison: Docker vs Manual

| Aspect | Docker | Manual |
|--------|--------|--------|
| **Setup Time** | ~10 min | ~30 min |
| **Storage** | ~500 MB | ~1 GB |
| **Cleanup** | `docker-compose down -v` | Manual uninstall |
| **Updates** | `docker pull postgres:latest` | Manual update |
| **Isolation** | Complete isolation | OS-level dependencies |
| **Production-like** | Yes | Partially |

---

## Next Steps

After Docker PostgreSQL is running:

```powershell
# Install deps
dotnet restore

# Apply migrations
cd src/WorkflowAutomation.Infrastructure
dotnet ef database update

# Build & run
cd ../..
dotnet build
cd src/WorkflowAutomation.API
dotnet run

# Access
# https://localhost:5001/swagger
```

---

## Connection String for Docker

When using Docker:
```
Host=localhost;Port=5432;Database=workflow_automation_dev;Username=postgres;Password=postgres;Timeout=30
```

The host is `localhost` (not the container name) because `docker-compose` maps port 5432.

---

## Running App in Docker (Advanced)

Once comfortable with Docker, you can also containerize the .NET application:

Uncomment in `docker-compose.yml`:
```yaml
api:
  build:
    context: .
    dockerfile: Dockerfile.api
  ports:
    - "443:443"
  environment:
    - ASPNETCORE_ENVIRONMENT=Development
  depends_on:
    - postgres
```

Then:
```powershell
docker-compose up --build -d

# Access API
https://localhost:443/swagger

# View logs
docker-compose logs -f api
```

---

## See Also

- [LOCAL-DEVELOPMENT-SETUP.md](LOCAL-DEVELOPMENT-SETUP.md) - Manual setup
- [QUICK-START.md](QUICK-START.md) - Quick reference
- Docker docs: https://docs.docker.com/
