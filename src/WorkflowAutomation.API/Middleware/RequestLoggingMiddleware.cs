using System.Diagnostics;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;

namespace WorkflowAutomation.API.Middleware;

/// <summary>
/// Middleware that logs every HTTP request with structured data including
/// method, path, status code, duration, tenant ID, and user ID.
/// Skips health check endpoints to avoid log noise.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    private static readonly HashSet<string> HealthCheckPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health/startup",
        "/health/live",
        "/health/ready"
    };

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Skip health check endpoints to reduce log noise
        if (HealthCheckPaths.Contains(path))
        {
            await _next(context);
            return;
        }

        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            var tenantId = GetTenantId(context);
            var userId = GetUserId(context);

            _logger.LogInformation(
                "HTTP {Method} {Path} responded {StatusCode} in {DurationMs:0.00} ms | TenantId: {TenantId} | UserId: {UserId}",
                context.Request.Method,
                path,
                context.Response.StatusCode,
                stopwatch.Elapsed.TotalMilliseconds,
                tenantId,
                userId);
        }
    }

    private static string GetTenantId(HttpContext context)
    {
        var tenantContext = context.RequestServices.GetService<ITenantContext>();
        if (tenantContext is not null && tenantContext.IsInitialized)
        {
            return tenantContext.TenantId.ToString();
        }

        return "none";
    }

    private static string GetUserId(HttpContext context)
    {
        var currentUser = context.RequestServices.GetService<ICurrentUser>();
        if (currentUser is not null && currentUser.IsAuthenticated)
        {
            return currentUser.UserId.ToString();
        }

        return "anonymous";
    }
}
