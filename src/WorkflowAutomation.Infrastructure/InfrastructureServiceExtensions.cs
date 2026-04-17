namespace WorkflowAutomation.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Audit;
using MultiTenancy;
using Persistence;
using Persistence.Interceptors;
using Security;
using WorkflowEngine;

/// <summary>
/// Dependency injection setup for infrastructure layer.
/// Registers database, tenant context, and related services.
/// </summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // PostgreSQL connection
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection not configured");

        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseNpgsql(connectionString, npgOptions =>
            {
                npgOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            });
        });

        // Audit services
        services.AddSingleton<AuditHashService>();
        services.AddScoped<AuditInterceptor>();

        // Tenant context — scoped to HTTP request
        services.AddScoped<ITenantContext>(sp =>
        {
            // Resolve from IHttpContextAccessor if available (API context)
            var httpContextAccessor = sp.GetService<IHttpContextAccessor>();
            if (httpContextAccessor?.HttpContext != null)
            {
                // For now, return null context; Session 3 will implement JWT claim resolution
                return TenantContext.CreateNull();
            }

            // Background jobs get null context
            return TenantContext.CreateNull();
        });

        // Tenant provisioning service
        services.AddScoped<TenantProvisioningService>();

        // Security services
        services.AddScoped<IAccountLockoutService, AccountLockoutService>();

        // Workflow engine
        services.AddScoped<IWorkflowEngine, WorkflowAutomation.Infrastructure.WorkflowEngine.WorkflowEngine>();

        return services;
    }
}
