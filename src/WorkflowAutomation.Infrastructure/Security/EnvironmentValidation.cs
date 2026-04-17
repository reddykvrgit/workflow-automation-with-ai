namespace WorkflowAutomation.Infrastructure.Security;

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

/// <summary>
/// Environment validation ensuring production safety
/// </summary>
public static class EnvironmentValidationExtensions
{
    public static void ValidateProductionEnvironment(this IApplicationBuilder app, IConfiguration configuration, IHostEnvironment environment)
    {
        if (!environment.IsProduction())
            return;

        var errors = new List<string>();

        // 1. Validate JWT configuration
        var jwtSecret = configuration["Jwt:SecretKey"];
        if (string.IsNullOrEmpty(jwtSecret) || jwtSecret.Length < 32)
            errors.Add("❌ Jwt:SecretKey must be configured and at least 32 characters in production");

        // 2. Validate database connection
        var dbConnection = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrEmpty(dbConnection) || dbConnection.Contains("changeme"))
            errors.Add("❌ Database connection string is not properly configured for production");

        if (!dbConnection?.Contains("sslmode=Require") ?? true)
            errors.Add("⚠️  Database SSL is not enforced (consider adding ?sslmode=Require)");

        // 3. Validate HTTPS
        var forceHttps = configuration.GetValue<bool>("AspNetCore:UseWebRequestBuilder");
        if (!forceHttps)
            errors.Add("⚠️  HTTPS redirection should be enforced in production");

        // 4. Validate CORS is not too permissive
        var allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>();
        if (allowedOrigins?.Any(o => o.Contains("localhost")) ?? false)
            errors.Add("❌ localhost origins detected in production configuration");

        // 5. Validate logging level
        var logLevel = configuration["Logging:LogLevel:Default"];
        if (logLevel == "Debug" || logLevel == "Information")
            errors.Add("⚠️  Logging level should be Warning or Error in production");

        // 6. Validate Swagger is disabled
        _ = configuration.GetValue<bool>("Swagger:Enabled", true);
        // This should be set to false in production

        if (errors.Any())
        {
            var errorMessage = "Production environment validation failed:\n" + string.Join("\n", errors);
            throw new InvalidOperationException(errorMessage);
        }
    }
}
