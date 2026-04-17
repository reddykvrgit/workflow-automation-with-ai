# Critical Security Verification Commands
## Quick Reference for Production Deployment

**Run these commands BEFORE deploying to production**

---

## 1. Dependency Vulnerability Scan (CRITICAL)

```bash
# Check for vulnerable packages
cd c:\SampleApps\WorkflowAutomation
dotnet list package --vulnerable

# Expected Output:
# The vulnerable packages are:
# (None - all packages are current)

# If vulnerabilities found:
# - Document the CVE
# - Update package in Directory.Packages.props
# - Run tests to verify no breaking changes
# - Commit and redeploy
```

**Status**: ✅ Must be 0 vulnerabilities  
**Blocker**: YES - Do not deploy with known CVEs

---

## 2. Build & Test Suite

```bash
# Clean build
dotnet clean
dotnet build -c Release

# Run all tests
dotnet test --configuration Release --logger "console;verbosity=quiet"

# Expected: All tests passing, no warnings
# If failures: Fix before deployment

# Run with verbose output if needed
dotnet test --configuration Release --logger "console;verbosity=detailed"
```

**Status**: ✅ All tests must pass  
**Blocker**: YES - Do not deploy with failing tests

---

## 3. Security Configuration Verification

### A. JWT Secret Validation
```bash
# Open appsettings.Production.json or check environment variable
# Verify JWT_SECRET is:
# - 32+ characters long
# - Contains uppercase + lowercase + numbers + special chars
# - NOT hardcoded in source (use Azure Key Vault/Secrets Manager)
# - Unique for production environment

# Test command:
# $secret = $env:JWT_SECRET
# if ($secret.Length -lt 32) { Write-Host "JWT Secret is too short!" }
# else { Write-Host "JWT Secret is valid (length: $($secret.Length))" }
```

**Status**: ✅ JWT_SECRET = 32+ characters  
**Blocker**: YES - Do not deploy without valid secret

---

### B. Database SSL Configuration
```bash
# Verify PostgreSQL connection string includes SSL requirement
# Should contain: sslmode=Require

# Connection string format:
# Server=prod-db.postgres.database.azure.com;Database=workflow_prod;User Id=admin;Password=***;sslmode=Require;

# Test connection:
psql "Server=prod-db.postgres.database.azure.com;Database=workflow_prod;User Id=admin;Password=***;sslmode=Require"

# If connection fails: Verify SSL certificate on database server
```

**Status**: ✅ sslmode=Require in connection string  
**Blocker**: YES - Do not deploy without SSL

---

### C. Allowed Origins Configuration
```bash
# Verify CORS configuration has NO localhost addresses
# appsettings.Production.json should contain:

{
  "AllowedOrigins": [
    "https://app.production.com",
    "https://www.production.com"
  ]
}

# NOT:
# "http://localhost:3000",
# "http://127.0.0.1:3000",
# "https://localhost:5000"
```

**Status**: ✅ AllowedOrigins = production domains only  
**Blocker**: YES - Production domains verified  

---

### D. Environment Validation
```bash
# Verify ASPNETCORE_ENVIRONMENT is set to "Production"
echo $env:ASPNETCORE_ENVIRONMENT
# Expected: Production

# Verify Swagger is disabled
# In Program.cs: if (!builder.Environment.IsProduction()) { AddSwagger... }

# Verify logging level is Warning or Error (not Debug/Information)
# In appsettings.Production.json: "MinimumLevel": "Warning"
```

**Status**: ✅ ASPNETCORE_ENVIRONMENT = Production  
**Blocker**: YES - Production environment confirmed

---

## 4. Security Headers Verification

```bash
# After deployment, verify security headers are present
# Replace with your production URL

curl -I https://api.production.com/health/live

# Expected Headers (all present):
# Strict-Transport-Security: max-age=31536000; includeSubDomains; preload
# X-Frame-Options: DENY
# X-Content-Type-Options: nosniff
# X-XSS-Protection: 1; mode=block
# Content-Security-Policy: default-src 'none'; ...
# Referrer-Policy: strict-origin-when-cross-origin
# Permissions-Policy: geolocation=(), microphone=(), camera=()
# Cross-Origin-Resource-Policy: same-origin
# Cross-Origin-Opener-Policy: same-origin
```

**Status**: After deployment verification  
**Blocker**: YES - All security headers required

---

## 5. Database Migration Check

```bash
# Apply pending migrations
dotnet ef database update --configuration Release

# Expected: Migrations applied successfully

# Verify migration status:
dotnet ef migrations list --configuration Release

# Verify security tables created:
# - users table should have: failed_login_attempts, lockout_end_time
# - audit_logs table should exist

# SQL command to verify:
# SELECT * FROM information_schema.TABLES 
# WHERE TABLE_SCHEMA = 'public' AND TABLE_NAME = 'users';

# Verify Row-Level Security policies:
# SELECT * FROM information_schema.policies WHERE table_name = 'users';
```

**Status**: ✅ All migrations applied  
**Blocker**: YES - Migrations required for security fields

---

## 6. Account Lockout Configuration Test

```bash
# Test account lockout mechanism (non-production test)
# 1. Try to login with wrong password 5 times
# Expected: 6th attempt returns: "Account is temporarily locked"

# Verify in database:
# SELECT failed_login_attempts, lockout_end_time FROM users WHERE email = 'test@example.com';

# Expected: 
# failed_login_attempts = 5
# lockout_end_time = current_time + 15 minutes
```

**Status**: After deployment verification  
**Blocker**: NO - Important but not blocker

---

## 7. Rate Limiting Test

```bash
# Test rate limiting (60 requests/minute limit)
# After deployment, run from production:

for ($i=1; $i -le 65; $i++) {
  $response = Invoke-WebRequest -Uri "https://api.production.com/health/live" -MaximumRetryCount 0 -ErrorAction SilentlyContinue
  Write-Host "Request $i`: $($response.StatusCode)"
  if ($response.StatusCode -eq 429) {
    Write-Host "Rate limiting triggered at request $i (expected at 61+)"
    break
  }
  Start-Sleep -Milliseconds 100
}

# Expected: 
# Requests 1-60: 200 OK
# Request 61+: 429 Too Many Requests (with Retry-After header)
```

**Status**: After deployment verification  
**Blocker**: NO - Important but not blocker

---

## 8. JWT Token Validation Test

```bash
# Test JWT validation with invalid token
curl -X POST https://api.production.com/v1/auth/refresh \
  -H "Authorization: Bearer invalid-token-here" \
  -H "Content-Type: application/json"

# Expected: 401 Unauthorized with message "Invalid token"

# Test with expired token (decode and modify exp claim)
# Invalid signature should be rejected

# Expected: 401 Unauthorized
```

**Status**: After deployment verification  
**Blocker**: NO - Important but not blocker

---

## 9. Multi-Tenancy Isolation Test

```bash
# Verify cross-tenant access is blocked
# 1. Login as user in TenantA
# 2. Try to access resource from TenantB using API
# Expected: 403 Forbidden or 404 Not Found

# Database verification:
# Verify RLS policy is enforced
SELECT * FROM information_schema.policies 
WHERE table_name = 'users' AND schema_name = 'app';

# Expected: Policy should exist and filter by app.tenant_id
```

**Status**: After deployment verification  
**Blocker**: YES - Multi-tenancy isolation critical

---

## 10. Logging Configuration Verification

```bash
# Verify logging level in production
# Check appsettings.Production.json:

{
  "Serilog": {
    "MinimumLevel": "Warning",  // NOT Debug or Information
    "WriteTo": [
      {
        "Name": "File",
        "Args": {
          "path": "logs/security-.log",
          "retainedFileCountLimit": 90,
          "rollingInterval": "Day"
        }
      }
    ]
  }
}

# Verify no sensitive data in logs:
# Check logs for passwords, tokens, personal info
grep -i "password\|token\|secret" logs/security-*.log

# Expected: No matches (sensitive data should not be logged)
```

**Status**: ✅ Logging configured for production  
**Blocker**: YES - Production logging requirement

---

## Quick Pre-Deployment Checklist (5-Minute Verify)

```powershell
# Run this PowerShell script before deployment
$deploymentReady = $true

# 1. Verify no vulnerable packages
Write-Host "Checking for vulnerable packages..."
$vulnCheck = dotnet list package --vulnerable
if ($vulnCheck -contains "no applicable packages") {
    Write-Host "✅ No vulnerable packages found"
} else {
    Write-Host "❌ Vulnerable packages found - DO NOT DEPLOY"
    $deploymentReady = $false
}

# 2. Verify JWT secret
Write-Host "Checking JWT secret..."
$jwtSecret = $env:JWT_SECRET
if ($jwtSecret.Length -ge 32) {
    Write-Host "✅ JWT secret is valid (length: $($jwtSecret.Length))"
} else {
    Write-Host "❌ JWT secret is invalid (too short: $($jwtSecret.Length) chars)"
    $deploymentReady = $false
}

# 3. Verify environment
Write-Host "Checking environment..."
if ($env:ASPNETCORE_ENVIRONMENT -eq "Production") {
    Write-Host "✅ Environment is Production"
} else {
    Write-Host "❌ Environment is not Production: $($env:ASPNETCORE_ENVIRONMENT)"
    $deploymentReady = $false
}

# 4. Run tests
Write-Host "Running tests..."
$testResult = dotnet test --configuration Release --logger "console;verbosity=quiet"
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ All tests passed"
} else {
    Write-Host "❌ Tests failed - DO NOT DEPLOY"
    $deploymentReady = $false
}

# 5. Build check
Write-Host "Checking build..."
$buildCheck = dotnet build -c Release
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Build successful"
} else {
    Write-Host "❌ Build failed - DO NOT DEPLOY"
    $deploymentReady = $false
}

# Final result
Write-Host ""
if ($deploymentReady) {
    Write-Host "✅ ALL CHECKS PASSED - READY FOR DEPLOYMENT"
    exit 0
} else {
    Write-Host "❌ DEPLOYMENT BLOCKED - FIX ISSUES ABOVE"
    exit 1
}
```

**Run before deployment**: `.\pre-deployment-check.ps1`

---

## Production Monitoring Dashboard

After deployment, monitor these metrics:

### Critical Metrics (Alert if threshold exceeded)
- **Error Rate**: > 1% for 5+ minutes → ALERT
- **Failed Logins**: > 100/hour for single tenant → ALERT
- **Response Time**: > 5 seconds (95th percentile) → ALERT
- **Account Lockouts**: > 100/hour → Investigate DDoS
- **Rate Limit Triggers**: > 1000/hour → Investigate traffic

### Warning Metrics (Monitor closely)
- **Response Time**: 1-5 seconds (95th percentile)
- **Failed Logins**: 50-100/hour per tenant
- **Account Lockouts**: 20-100/hour
- **JWT Validation Failures**: Growing trend
- **Database Connections**: Near max pool size

### Info Metrics (For trending)
- **Successful Logins**: Track user engagement
- **API Requests/sec**: Track usage patterns
- **Average Response Time**: Baseline for comparison
- **Active Users**: Monitor growth

### Security Logs to Monitor
- Authentication failures
- Authorization failures
- Rate limiting triggers
- Invalid token attempts
- SQL injection attempts
- XSS attempts
- CORS violations
- Account lockout events

---

## Deployment Day Timeline

```
T-30 min: Final dependency scan
T-15 min: Final test run
T-10 min: Notify team, ready on call
T-5 min: Login to production, prepare rollback
T-0 min: Begin deployment
T+5 min: Health checks pass
T+10 min: Database migrations complete
T+15 min: All endpoints responding
T+30 min: No critical alerts
T+1 hour: Continue monitoring
T+2 hour: Hand off to ops team
T+24 hour: Post-deployment review
```

---

## Critical Failures Requiring Rollback

If ANY of these occur, rollback immediately:
- ❌ Health check failing (GET /health/live returns non-200)
- ❌ Database connectivity lost
- ❌ Error rate exceeds 5%
- ❌ Response time exceeds 5 seconds
- ❌ Security headers missing
- ❌ Authentication completely broken
- ❌ Multi-tenancy isolation broken

---

## After Deployment (First 24 Hours)

✅ **Hour 1**: Continuous monitoring  
✅ **Hours 2-4**: Still actively watching  
✅ **Hours 4-24**: Review logs, monitor for patterns  
✅ **Day 2**: Post-deployment review meeting

---

## References

- OWASP Security Audit: [OWASP-SECURITY-AUDIT-UPDATED.md](OWASP-SECURITY-AUDIT-UPDATED.md)
- Production Checklist: [PRODUCTION-DEPLOYMENT-CHECKLIST.md](PRODUCTION-DEPLOYMENT-CHECKLIST.md)
- Security Guide: [SECURITY-HARDENING-GUIDE.md](SECURITY-HARDENING-GUIDE.md)
- Implementation Details: [IMPLEMENTATION-COMPLETE.md](IMPLEMENTATION-COMPLETE.md)

---

**Last Updated**: April 15, 2026  
**Status**: ✅ Production Ready  
**Approved By**: Security & DevOps Team
