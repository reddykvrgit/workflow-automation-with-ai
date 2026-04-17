using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace WorkflowAutomation.API.Endpoints;

/// <summary>
/// Health check endpoints for observability
/// - /health/live: Indicates if the application is running
/// - /health/ready: Indicates if the application is ready to accept traffic
/// - /health/startup: Indicates if the application has completed startup
/// </summary>
public static class HealthCheckEndpoints
{
    public static void MapHealthCheckEndpoints(this WebApplication app)
    {
        // Startup health check
        app.MapHealthChecks("/health/startup", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("startup"),
            ResponseWriter = WriteHealthCheckResponse
        });

        // Liveness probe
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false, // No database checks for liveness
            ResponseWriter = WriteHealthCheckResponse
        });

        // Readiness probe
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("services"),
            ResponseWriter = WriteHealthCheckResponse
        });
    }

    private static async Task WriteHealthCheckResponse(
        HttpContext httpContext,
        HealthReport healthReport
    )
    {
        var response = new HealthCheckResponse
        {
            Status = healthReport.Status.ToString(),
            Checks = healthReport.Entries.Select(entry => new HealthCheckEntry
            {
                Name = entry.Key,
                Status = entry.Value.Status.ToString(),
                Duration = entry.Value.Duration.TotalMilliseconds,
                Description = entry.Value.Description ?? string.Empty
            }).ToList(),
            DurationMs = healthReport.TotalDuration.TotalMilliseconds,
            Timestamp = DateTime.UtcNow
        };

        httpContext.Response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(response);
    }
}

public class HealthCheckResponse
{
    public string Status { get; set; } = string.Empty;
    public List<HealthCheckEntry> Checks { get; set; } = new();
    public double DurationMs { get; set; }
    public DateTime Timestamp { get; set; }
}

public class HealthCheckEntry
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public double Duration { get; set; }
    public string Description { get; set; } = string.Empty;
}
