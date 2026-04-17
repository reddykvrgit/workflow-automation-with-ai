namespace WorkflowAutomation.Infrastructure.MultiTenancy;

using Microsoft.EntityFrameworkCore;
using Domain.Aggregates.Tenants;
using Domain.Enums;
using Persistence;

/// <summary>
/// Service for provisioning new tenants and their initial data.
/// Called during tenant self-registration and admin tenant creation.
/// </summary>
public class TenantProvisioningService
{
    private readonly AppDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public TenantProvisioningService(AppDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    /// <summary>
    /// Create a new tenant with trial status and seed default data.
    /// </summary>
    public async Task<Tenant> ProvisionTrialTenantAsync(
        string slug,
        string name,
        int trialDaysFromNow = 14,
        CancellationToken cancellationToken = default)
    {
        // Validate slug uniqueness
        var existingTenant = await _dbContext.Tenants
            .FirstOrDefaultAsync(t => t.Slug == slug.ToLowerInvariant(), cancellationToken);

        if (existingTenant != null)
            throw new InvalidOperationException($"Tenant slug '{slug}' is already taken");

        // Create tenant in Provisioning status
        var tenant = Tenant.CreateTrial(slug, name, trialDaysFromNow);

        // Add to database
        _dbContext.Tenants.Add(tenant);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Activate trial period (transition to Trial status)
        tenant.ActivateTrialPeriod();
        await _dbContext.SaveChangesAsync(cancellationToken);

        // TODO: Seed default data for new tenant (users, roles, templates, etc.)
        // This would be implemented as the application grows

        return tenant;
    }

    /// <summary>
    /// Get tenant by slug (case-insensitive).
    /// </summary>
    public async Task<Tenant?> GetTenantBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tenants
            .FirstOrDefaultAsync(t => t.Slug == slug.ToLowerInvariant(), cancellationToken);
    }

    /// <summary>
    /// Get tenant by ID.
    /// </summary>
    public async Task<Tenant?> GetTenantByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        // Bypass tenant context filter for this query (administrative operation)
        return await _dbContext.Tenants
            .IgnoreQueryFilters() // Temporarily disable tenant isolation filter
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);
    }

    /// <summary>
    /// List all active tenants.
    /// </summary>
    public async Task<List<Tenant>> ListActiveTenantsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tenants
            .IgnoreQueryFilters()
            .Where(t => t.Status == TenantStatus.Active || t.Status == TenantStatus.Trial)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
