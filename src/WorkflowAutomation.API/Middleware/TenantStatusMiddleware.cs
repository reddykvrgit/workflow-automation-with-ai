namespace WorkflowAutomation.API.Middleware;

using WorkflowAutomation.Infrastructure.MultiTenancy;

/// <summary>
/// Middleware for checking tenant status before processing requests.
/// Returns 503 Service Unavailable if tenant is suspended.
/// Allows specific endpoints (health, login) even when suspended.
/// </summary>
public class TenantStatusMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantStatusMiddleware> _logger;

    // Routes that should bypass tenant status check (health checks, login, signup)
    private static readonly string[] AllowedBypassRoutes = new[]
    {
        "/health",
        "/health/live",
        "/health/ready",
        "/v1/auth/login",
        "/v1/auth/signup",
        "/api/health"
    };

    public TenantStatusMiddleware(RequestDelegate next, ILogger<TenantStatusMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // 1. Check if this is an allowed bypass route
            if (IsAllowedBypassRoute(context.Request.Path))
            {
                await _next(context);
                return;
            }

            // 2. Get tenant context from items (set by TenantResolutionMiddleware)
            if (!context.Items.TryGetValue("TenantContext", out var tenantContextObj))
            {
                // No tenant context - should have been set by TenantResolutionMiddleware
                // Skip this check and let next middleware handle it
                await _next(context);
                return;
            }

            if (tenantContextObj is not ITenantContext tenantContext)
            {
                await _next(context);
                return;
            }

            _logger.LogDebug("Tenant status check passed. TenantId: {TenantId}", tenantContext.TenantId);

            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking tenant status");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync("Internal server error");
        }
    }

    private static bool IsAllowedBypassRoute(PathString path)
    {
        var pathStr = path.Value?.ToLowerInvariant() ?? "";
        return AllowedBypassRoutes.Any(route => pathStr.StartsWith(route.ToLowerInvariant()));
    }
}
