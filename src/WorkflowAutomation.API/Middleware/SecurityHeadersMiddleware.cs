namespace WorkflowAutomation.API.Middleware;

/// <summary>
/// Security headers middleware implementing OWASP security headers.
/// Protects against XSS, clickjacking, MIME sniffing, and other attacks.
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Prevent clickjacking attacks
        context.Response.Headers["X-Frame-Options"] = "DENY";

        // Prevent MIME type sniffing
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";

        // Enable XSS protection in older browsers
        context.Response.Headers["X-XSS-Protection"] = "1; mode=block";

        // Strict-Transport-Security: Enforce HTTPS for 1 year (including subdomains)
        context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains; preload";

        // Prevent information disclosure
        context.Response.Headers["Server"] = ""; // Remove server header

        // Referrer policy: Only send referrer on same-origin requests
        context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

        // Permissions policy: Disable unnecessary browser features
        context.Response.Headers["Permissions-Policy"] = 
            "geolocation=(), microphone=(), camera=(), payment=(), usb=()";

        // Content Security Policy: Strict default, allow only API responses
        // Adjust this based on your actual frontend requirements
        context.Response.Headers["Content-Security-Policy"] =
            "default-src 'none'; " +
            "script-src 'self'; " +
            "style-src 'self'; " +
            "img-src 'self'; " +
            "font-src 'self'; " +
            "connect-src 'self'; " +
            "form-action 'self'; " +
            "frame-ancestors 'none'; " +
            "base-uri 'self'; " +
            "upgrade-insecure-requests";

        // Cross-Origin Resource Policy: Prevent cross-origin resource leaks
        context.Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";

        // Cross-Origin Opener Policy: Isolate global scope
        context.Response.Headers["Cross-Origin-Opener-Policy"] = "same-origin";

        // Cross-Origin Embedder Policy
        context.Response.Headers["Cross-Origin-Embedder-Policy"] = "require-corp";

        await _next(context);
    }
}

/// <summary>
/// Extension methods for security headers middleware
/// </summary>
public static class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<SecurityHeadersMiddleware>();
    }
}
