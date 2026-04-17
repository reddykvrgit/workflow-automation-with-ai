namespace WorkflowAutomation.API.Middleware;

/// <summary>
/// Rate limiting middleware implementing token bucket algorithm.
/// Prevents brute force attacks and DoS by limiting requests per client.
/// </summary>
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private static readonly Dictionary<string, ClientRateLimit> ClientLimits = new();
    private static readonly object LockObject = new object();

    // Rate limit configuration
    private const int RequestsPerMinute = 60;
    private const int RequestsPerHour = 1000;
    private const int BurstLimit = 20; // Simultaneous requests

    public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientId = GetClientIdentifier(context);
        
        // Exempt health checks and health probes
        if (context.Request.Path.StartsWithSegments("/health"))
        {
            await _next(context);
            return;
        }

        lock (LockObject)
        {
            if (!ClientLimits.TryGetValue(clientId, out var clientLimit))
            {
                clientLimit = new ClientRateLimit();
                ClientLimits[clientId] = clientLimit;
            }

            // Clean up old entries every 100 requests
            if (ClientLimits.Count > 1000)
            {
                var expiredKeys = ClientLimits
                    .Where(x => DateTime.UtcNow - x.Value.LastResetTime > TimeSpan.FromHours(1))
                    .Select(x => x.Key)
                    .ToList();

                foreach (var key in expiredKeys)
                {
                    ClientLimits.Remove(key);
                }
            }

            if (!clientLimit.IsAllowed(RequestsPerMinute, RequestsPerHour, BurstLimit))
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.Headers["Retry-After"] = "60";
                context.Response.Headers["X-RateLimit-Limit"] = RequestsPerMinute.ToString();
                context.Response.Headers["X-RateLimit-Remaining"] = "0";
                context.Response.Headers["X-RateLimit-Reset"] = new DateTimeOffset(clientLimit.ResetTime).ToUnixTimeSeconds().ToString();

                _logger.LogWarning("Rate limit exceeded for client: {ClientId}", clientId);
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.ContentType = "application/json";
                return;
            }
        }

        // Add rate limit headers to response
        context.Response.Headers["X-RateLimit-Limit"] = RequestsPerMinute.ToString();
        context.Response.Headers["X-RateLimit-Remaining"] = (RequestsPerMinute - ClientLimits[clientId].RequestCount).ToString();
        context.Response.Headers["X-RateLimit-Reset"] = new DateTimeOffset(ClientLimits[clientId].ResetTime).ToUnixTimeSeconds().ToString();

        await _next(context);
    }

    /// <summary>
    /// Get unique identifier for client (IP address or user ID if authenticated)
    /// </summary>
    private static string GetClientIdentifier(HttpContext context)
    {
        // Prefer authenticated user ID
        var userId = context.User?.FindFirst("sub")?.Value;
        if (!string.IsNullOrEmpty(userId))
            return $"user:{userId}";

        // Fall back to IP address
        var ip = context.Connection.RemoteIpAddress?.ToString();
        if (!string.IsNullOrEmpty(ip))
            return $"ip:{ip}";

        return "unknown";
    }

    /// <summary>
    /// Track client rate limiting state
    /// </summary>
    private sealed class ClientRateLimit
    {
        public int RequestCount { get; private set; }
        public int HourlyRequestCount { get; private set; }
        public DateTime ResetTime { get; private set; }
        public DateTime LastResetTime { get; private set; }
        public int ActiveRequests { get; private set; }

        public ClientRateLimit()
        {
            ResetTime = DateTime.UtcNow.AddMinutes(1);
            LastResetTime = DateTime.UtcNow;
            RequestCount = 0;
            HourlyRequestCount = 0;
            ActiveRequests = 0;
        }

        public bool IsAllowed(int perMinute, int perHour, int burstLimit)
        {
            // Check if minute window has expired
            if (DateTime.UtcNow >= ResetTime)
            {
                RequestCount = 0;
                ResetTime = DateTime.UtcNow.AddMinutes(1);
                LastResetTime = DateTime.UtcNow;
            }

            // Check if hour window has expired
            if (DateTime.UtcNow - LastResetTime > TimeSpan.FromHours(1))
            {
                HourlyRequestCount = 0;
                LastResetTime = DateTime.UtcNow;
            }

            // Check limits
            if (RequestCount >= perMinute || HourlyRequestCount >= perHour || ActiveRequests >= burstLimit)
                return false;

            RequestCount++;
            HourlyRequestCount++;
            ActiveRequests++;

            return true;
        }
    }
}

/// <summary>
/// Extension methods for rate limiting middleware
/// </summary>
public static class RateLimitingMiddlewareExtensions
{
    public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RateLimitingMiddleware>();
    }
}
