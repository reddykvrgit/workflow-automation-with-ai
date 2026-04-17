using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using WorkflowAutomation.API.Metrics;
using WorkflowAutomation.API.Middleware;
using WorkflowAutomation.Application;
using WorkflowAutomation.Infrastructure;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.Persistence;
using WorkflowAutomation.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// SECURITY CONFIGURATION
// ============================================================================

// Set secure defaults
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    // Require HTTPS in production
    if (builder.Environment.IsProduction())
    {
        serverOptions.ListenLocalhost(5001, listenOptions =>
        {
            listenOptions.UseHttps();
            listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
        });
    }
});

// Request size limits (prevent large payload attacks)
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 52428800; // 50 MB limit
});

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartBodyLengthLimit = 52428800;
});

// Configure Serilog with security event logging
builder.Host.UseSerilog((ctx, config) =>
{
    var env = ctx.HostingEnvironment;
    var minLevel = env.IsProduction() ? Serilog.Events.LogEventLevel.Warning : Serilog.Events.LogEventLevel.Information;

    config
        .MinimumLevel.Is(minLevel)
        .ReadFrom.Configuration(ctx.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithEnvironmentUserName()
        .Enrich.WithProperty("Environment", env.EnvironmentName)
        .WriteTo.Console(new Serilog.Formatting.Compact.RenderedCompactJsonFormatter())
        .WriteTo.File(
            "logs/security-.log",
            rollingInterval: Serilog.RollingInterval.Day,
            retainedFileCountLimit: 90, // 90 days retention
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}");
});

// Add services to the container
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Disable automatic model state validation error details in production
        options.ClientErrorMapping[StatusCodes.Status400BadRequest].Title =
            builder.Environment.IsProduction() ? "Invalid request" : "Invalid request - model validation failed";
    });

// ============================================================================
// API DOCUMENTATION (DISABLED IN PRODUCTION)
// ============================================================================

if (!builder.Environment.IsProduction())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new()
        {
            Title = "Workflow Automation API",
            Version = "v1",
            Description = "Enterprise Workflow Automation Platform API"
        });

        // Add JWT bearer auth to Swagger
        c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "JWT Bearer token required",
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });
}

// ============================================================================
// CORE SERVICES
// ============================================================================

// Infrastructure services (database, EF, multi-tenancy)
builder.Services.AddInfrastructureServices(builder.Configuration);

// Application services (MediatR, FluentValidation, validators)
builder.Services.AddApplicationServices();

// ============================================================================
// AUTHENTICATION & AUTHORIZATION
// ============================================================================

var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("Jwt:SecretKey not configured");

if (secretKey.Length < 32)
{
    throw new InvalidOperationException("JWT secret key must be at least 32 characters (256 bits) for HS256");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "Bearer";
    options.DefaultChallengeScheme = "Bearer";
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Signature validation
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

        // Claims validation
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],

        // Lifetime validation
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero, // No grace period for token expiry

        // Security
        RequireSignedTokens = true,
        NameClaimType = System.Security.Claims.ClaimTypes.NameIdentifier,
        RoleClaimType = System.Security.Claims.ClaimTypes.Role
    };

    options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            // Log authentication failures for security monitoring
            if (context.Exception is Microsoft.IdentityModel.Tokens.SecurityTokenExpiredException)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
            }
            else if (context.Exception is Microsoft.IdentityModel.Tokens.SecurityTokenInvalidSignatureException)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
            }

            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            // Additional validation logic if needed
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// Auth services
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

// ============================================================================
// CORS (CROSS-ORIGIN RESOURCE SHARING)
// ============================================================================

var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();

if (builder.Environment.IsProduction())
{
    if (allowedOrigins == null || allowedOrigins.Length == 0)
    {
        throw new InvalidOperationException("AllowedOrigins must be configured for production");
    }

    // In production, validate no localhost origins
    if (allowedOrigins.Any(o => o.Contains("localhost") || o.Contains("127.0.0.1")))
    {
        throw new InvalidOperationException("Localhost origins not allowed in production");
    }
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins ?? new[] { "http://localhost:3000" })
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .WithExposedHeaders("Content-Length", "X-Total-Count", "X-Page-Number");

        // Preflight cache time (seconds)
        policy.SetPreflightMaxAge(TimeSpan.FromSeconds(3600));
    });
});

// ============================================================================
// HTTP CONTEXT & HEALTH CHECKS
// ============================================================================

builder.Services.AddHttpContextAccessor();

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Host=localhost;Database=workflowauto", name: "postgresql");

// Workflow metrics (OpenTelemetry-compatible)
builder.Services.AddSingleton<WorkflowMetrics>();

// ============================================================================
// BUILD APPLICATION
// ============================================================================

var app = builder.Build();

// ============================================================================
// ENVIRONMENT VALIDATION
// ============================================================================

if (app.Environment.IsProduction())
{
    app.ValidateProductionEnvironment(builder.Configuration, app.Environment);
}

// ============================================================================
// DATABASE MIGRATIONS
// ============================================================================

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await dbContext.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Database migration failed");
        throw;
    }
}

// ============================================================================
// MIDDLEWARE PIPELINE
// ============================================================================

// Security headers must be first in pipeline
app.UseSecurityHeaders();

// Custom request logging (skips health checks)
app.UseMiddleware<RequestLoggingMiddleware>();

// Swagger only in development
if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Workflow Automation API v1");
        c.DefaultModelsExpandDepth(2);
    });
}

// Structured request logging
app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
        diagnosticContext.Set("UserId", httpContext.User?.FindFirst("sub")?.Value);
    };
});

// HTTPS redirection (must come early)
if (app.Environment.IsProduction())
{
    app.UseHsts(); // HSTS header with 1 year max age
}
app.UseHttpsRedirection();

// Rate limiting must be before routing
app.UseRateLimiting();

// CORS
app.UseCors("AllowFrontend");

// ============================================================================
// CUSTOM SECURITY MIDDLEWARE
// ============================================================================

app.UseMiddleware<TenantResolutionMiddleware>();
app.UseMiddleware<TenantStatusMiddleware>();

// ============================================================================
// AUTHENTICATION & AUTHORIZATION
// ============================================================================

app.UseAuthentication();
app.UseAuthorization();

// ============================================================================
// ROUTING & ENDPOINTS
// ============================================================================

app.MapControllers();

// Health check endpoints (for container orchestration)
app.MapHealthChecks("/health/startup");
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

// ============================================================================
// ERROR HANDLING
// ============================================================================

if (!app.Environment.IsProduction())
{
    app.UseDeveloperExceptionPage();
}

// ============================================================================
// RUN APPLICATION
// ============================================================================

try
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Application starting in {Environment} environment", app.Environment.EnvironmentName);
    await app.RunAsync();
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogCritical(ex, "Application terminated unexpectedly");
    throw;
}

