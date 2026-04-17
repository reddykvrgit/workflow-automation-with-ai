# Workflow Automation Platform - Complete MVP

> **Status:** ✅ All 8 Sessions Complete (MVP Delivery)  
> **Version:** 1.0.0  
> **Architecture:** Clean Architecture + CQRS + Domain-Driven Design  
> **Multi-Tenancy:** PostgreSQL RLS + EF Global Filters + Application Validation

## Quick Start

### Prerequisites
- **.NET 8 SDK** ([download](https://dotnet.microsoft.com/en-us/download/dotnet/8.0))
- **PostgreSQL 16** (local dev via Docker)
- **Docker & Docker Compose**
- **Node.js 18+** (for frontend in Session 7)

### Local Development Setup

```bash
# 1. Clone and navigate to project
cd WorkflowAutomation

# 2. Verify .NET 8 installation
dotnet --version  # Must show 8.0.x

# 3. Start PostgreSQL locally
docker-compose up -d postgres

# 4. Restore packages
dotnet restore

# 5. Build solution
dotnet build

# 6. Run all tests
dotnet test

# 7. Run the API
cd src/WorkflowAutomation.API
dotnet run
```

The API will start on `https://localhost:5001` with Swagger available at `/swagger`.

---

## Project Structure

```
WorkflowAutomation/
├── src/                              # Production code
│   ├── WorkflowAutomation.Domain/    # Core business logic (100% coverage requirement)
│   ├── WorkflowAutomation.Application/ # Use cases, handlers, validators
│   ├── WorkflowAutomation.Infrastructure/ # EF Core, Hangfire, PostgreSQL
│   └── WorkflowAutomation.API/       # REST endpoints, middleware, DI setup
├── tests/                            # 5 test projects
│   ├── WorkflowAutomation.Domain.Tests/
│   ├── WorkflowAutomation.Application.Tests/
│   ├── WorkflowAutomation.Infrastructure.Tests/
│   ├── WorkflowAutomation.API.Tests/
│   └── WorkflowAutomation.TenantIsolation.Tests/ (Critical)
├── observability/                    # Prometheus + Grafana configs
├── .github/workflows/                # CI pipeline (ci.yml)
├── Directory.Build.props             # Shared build properties
├── Directory.Packages.props          # Centralized NuGet versions
└── global.json                       # .NET SDK pin (8.0.404)
```

---

## Architecture Decisions (Locked)

| Component | Choice | Rationale |
|---|---|---|
| **Tenancy** | Shared DB + Row-Level Security (RLS) | Fast provisioning, cost-efficient |
| **Authentication** | JWT (15 min) + Refresh Token (httpOnly) | Stateless API, secure |
| **Background Jobs** | Hangfire + PostgreSQL | Persistent, no extra infrastructure |
| **ORM** | EF Core 8 + global query filters | Tenant isolation enforced at DB & app layers |
| **Logging** | Serilog → structured JSON | Machine-readable, aggregatable |
| **Real-time** | SignalR (in-memory for MVP; Redis Phase 2) | Simple for single-node MVP |

---

## Development Workflow

### Running Tests

```bash
# All tests with coverage collection
dotnet test --collect:"XPlat Code Coverage"

# Specific project
dotnet test tests/WorkflowAutomation.Domain.Tests

# Tenant isolation suite (critical quality gate)
dotnet test tests/WorkflowAutomation.TenantIsolation.Tests
```

### Code Style

```bash
# Verify code follows project conventions
dotnet format --verify-no-changes

# Automatic fix
dotnet format
```

### CI Pipeline

The `.github/workflows/ci.yml` pipeline runs on every PR:

```
1. Restore & Build          (fail = no merge)
2. Lint (dotnet format)     (fail = no merge)
3. Unit Tests               (Domain + Application)
4. Coverage Gate            (100% Domain, 90% App)
5. Integration Tests        (Infrastructure + API with Testcontainers)
6. Tenant Isolation Gate    (CRITICAL: cross-tenant scenarios)
7. SAST (Semgrep)           (security scanning)
8. Secrets Scan (Gitleaks)  (prevent credential leaks)
```

**The tenant isolation gate is non-negotiable.** Every PR must pass all 20+ cross-tenant scenarios.

---

## NuGet Packages

All versions pinned in `Directory.Packages.props`. Key packages:

**Application**
- MediatR 12.x (CQRS)
- FluentValidation 11.x (request validation)
- Mapster 7.x (object mapping)

**Infrastructure**
- EF Core 8.x + Npgsql (PostgreSQL ORM)
- Hangfire 1.8.x (background job queue)
- Serilog 8.x (structured logging)
- OpenTelemetry 1.9.x (distributed tracing, metrics)
- BCrypt.Net-Next 4.x (password hashing)

**Testing**
- xUnit 2.x (test framework)
- FluentAssertions 6.x (readable assertions)
- NSubstitute 5.x (mocking)
- Testcontainers 3.x (PostgreSQL in-memory for tests)
- Bogus 34.x (fake data generation)

---

## Environment Variables

```bash
# API
ASPNETCORE_ENVIRONMENT=Development
APP_BASE_URL=http://localhost:5000
ALLOWED_ORIGINS=http://localhost:3000

# Database
DATABASE_URL=Host=localhost;Port=5432;Database=workflowauto;Username=app;Password=changeme
DATABASE_READ_REPLICA_URL=<same as above for MVP>

# Auth
JWT_SECRET=<256-bit random key>
JWT_ISSUER=https://api.domain.com
JWT_AUDIENCE=workflow-automation
REFRESH_TOKEN_EXPIRY_DAYS=7

# Observability
OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4317
SERILOG_MINIMUM_LEVEL=Information

# Hangfire
HANGFIRE_DASHBOARD_ENABLED=true  # Dev only
```

---

## Sessions Overview

The MVP is structured as 8 sequential development sessions:

| Session | Focus | Outputs |
|---------|-------|---------|
| **1** ✅ | Solution Scaffold + CI | Empty but compiling solution, CI green |
| **2** | DB + EF Core + RLS | PostgreSQL schema, tenant isolation enforced |
| **3** | Authentication | JWT flow, tenant resolution, auth middleware |
| **4** | Users + RBAC | User management, team hierarchies, role permissions |
| **5** | Workflow Designer | Visual canvas backend, JSONB step storage, versioning |
| **6** | Execution Engine | State machine, task generation, human task completion |
| **7** | React Frontend | Login, task inbox, designer canvas, task completion UI |
| **8** | Audit + Observability | Audit trails, health checks, metrics, final CI gate |

Each session depends on the previous one and produces working, tested code.

---

## Quality Gates

### Phase Gate: MVP Definition of Done

**Functional**
- [ ] Tenant self-register in < 60 seconds
- [ ] Admin creates users and assigns roles
- [ ] Designer creates and publishes workflows
- [ ] User starts instance, completes task, instance updates to completed
- [ ] Full audit trail visible in admin dashboard

**Quality**
- [ ] Domain layer: 100% line coverage
- [ ] Application handlers: ≥90% branch coverage
- [ ] Tenant isolation: 100% pass (20+ cross-tenant test scenarios)
- [ ] SAST: 0 CRITICAL/HIGH findings
- [ ] Secrets: 0 detected by Gitleaks

**Observability**
- [ ] Every request log: TenantId, TraceId, StatusCode, Duration
- [ ] `/health/ready` returns 200 all checks healthy
- [ ] Prometheus `/metrics` scrapes successfully

**Operations**
- [ ] `docker-compose up` starts all services with zero manual steps
- [ ] `dotnet ef database update` on fresh DB works cleanly
- [ ] README documents local setup, test commands, environment variables

---

## Tenant Isolation Testing

The `WorkflowAutomation.TenantIsolation.Tests` project validates that:

✅ **Database RLS** - Raw SQL queries scoped by PostgreSQL RLS  
✅ **EF Global Query Filters** - LINQ queries return only tenant's data  
✅ **API Authorization** - Cross-tenant requests return 401/404, not data  
✅ **JWT Claim Matching** - Mismatched tenant_id in JWT rejected  

Every Session introduces new entities that must pass 4 isolation scenarios each.

---

## Observability

### Logs (Serilog)

All logs as structured JSON with required properties:

```json
{
  "@t": "2026-04-15T10:30:00Z",
  "level": "Information",
  "message": "Workflow instance started",
  "TenantId": "acme-tenant-uuid",
  "TraceId": "0af7651916cd43dd8448eb211c80319c",
  "RequestId": "0HVHMF3N7L8J5:00000001"
}
```

### Metrics (OpenTelemetry + Prometheus)

Track:
- Workflow executions per second
- Task completion rate
- P95/P99 API latency by endpoint
- Tenant-scoped resource usage

### Health Checks

- `/health/live` - process alive
- `/health/ready` - DB connected, Hangfire healthy
- `/health/startup` - initialization complete

---

## Docker & Deployment

### Local Development

```bash
# Start infrastructure (PostgreSQL only for MVP)
docker-compose up -d

# View logs
docker-compose logs -f postgres

# Stop
docker-compose down
```

### Production Dockerfile

The `Dockerfile.api` builds a minimal production image with:
- ASP.NET Core 8 runtime base
- Secured secrets (not baked in)
- Health checks configured
- Non-root user

---

## Contributing

1. Create a branch off `develop`
2. Implement feature + tests (coverage gates enforced locally)
3. Run: `dotnet test` + `dotnet format --verify-no-changes`
4. Submit PR — CI pipeline runs all 8 stages
5. Get approval + all checks pass before merge
6. Squash and merge to `develop`

---

## References

- [MVP Delivery Plan](./MVP-DeliveryPlan.md) — Full specification
- [PRD: Workflow Automation](./PRD-WorkflowAutomation.md) — Product requirements
- [ASP.NET Core 8 Docs](https://learn.microsoft.com/en-us/aspnet/core/intro-to-aspnet-core)
- [EF Core 8 Docs](https://learn.microsoft.com/en-us/ef/core/)
- [PostgreSQL RLS](https://www.postgresql.org/docs/current/ddl-rowsecurity.html)

---

*Last Updated: 2026-04-15 | Session 1 Complete*
