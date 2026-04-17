namespace WorkflowAutomation.API.Middleware;

using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Domain.Aggregates.Tenants;
using WorkflowAutomation.Domain.Enums;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Middleware for resolving tenant from HTTP request context.
/// Extracts tenant slug from subdomain (e.g., acmecorp.api.example.com) or X-Tenant-ID header.
/// Validates tenant exists and is not deprovisioned.
/// Injects ITenantContext into DI scope for current request.
/// </summary>
public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantResolutionMiddleware> _logger;

    public TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext, AppDbContext dbContext)
    {
        try
        {
            // 1. Extract tenant slug from request
            var tenantSlug = ExtractTenantSlug(context);

            if (string.IsNullOrEmpty(tenantSlug))
            {
                _logger.LogWarning("Failed to resolve tenant from request. Host: {Host}, Headers: {Headers}",
                    context.Request.Host, string.Join(", ", context.Request.Headers.Keys));
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Tenant slug not found");
                return;
            }

            // 2. Query tenant by slug
            var tenant = await dbContext.Set<Tenant>()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Slug == tenantSlug);

            if (tenant == null)
            {
                _logger.LogWarning("Tenant not found. Slug: {Slug}", tenantSlug);
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsync("Tenant not found");
                return;
            }

            // 3. Check tenant is not deprovisioned
            if (tenant.Status == TenantStatus.Deprovisioned)
            {
                _logger.LogWarning("Tenant is deprovisioned. Slug: {Slug}", tenantSlug);
                context.Response.StatusCode = StatusCodes.Status410Gone;
                await context.Response.WriteAsync("Tenant has been deprovisioned");
                return;
            }

            // 4. Create tenant context (this will be used for global query filters)
            var resolvedContext = TenantContext.Create(tenant.Id, tenant.Slug, tenant.Plan);

            // 5. Store in HttpContext items for access in handlers
            context.Items["TenantContext"] = resolvedContext;

            // TODO: Cross-validate JWT tenant_id matches resolved tenant (if JWT present)
            // This will be done in a separate auth middleware

            _logger.LogInformation("Tenant resolved. TenantId: {TenantId}, Slug: {Slug}", tenant.Id, tenantSlug);

            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resolving tenant");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync("Internal server error");
        }
    }

    /// <summary>
    /// Extract tenant slug from request (subdomain or header).
    /// Examples:
    /// - Subdomain: acmecorp.api.example.com → "acmecorp"
    /// - Header: X-Tenant-ID: acmecorp
    /// </summary>
    private string? ExtractTenantSlug(HttpContext context)
    {
        // 1. Try header first (X-Tenant-ID or X-Tenant-Slug)
        if (context.Request.Headers.TryGetValue("X-Tenant-ID", out var headerTenant))
            return headerTenant.ToString();

        if (context.Request.Headers.TryGetValue("X-Tenant-Slug", out var headerSlug))
            return headerSlug.ToString();

        // 2. Try subdomain extraction
        var host = context.Request.Host.Host;
        
        // Skip if it's localhost or IP address
        if (host == "localhost" || host.Contains("."))
        {
            var parts = host.Split('.');
            
            // Standard: subdomain.api.domain.com or subdomain.example.com
            if (parts.Length >= 2 && parts[0] != "api")
            {
                return parts[0]; // First part is tenant slug
            }
            
            // Alternative: api is second part - subdomain.api.domain.com
            if (parts.Length > 2 && parts[1] == "api")
            {
                return parts[0]; // First part is tenant slug
            }
        }

        return null;
    }
}
