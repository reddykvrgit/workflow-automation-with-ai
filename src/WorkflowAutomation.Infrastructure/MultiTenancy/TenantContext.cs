namespace WorkflowAutomation.Infrastructure.MultiTenancy;

using Domain.Enums;

/// <summary>
/// Implementation of ITenantContext for the current HTTP request.
/// Resolved from JWT claims or headers.
/// </summary>
public class TenantContext : ITenantContext
{
    public Guid TenantId { get; private set; }
    public string Slug { get; private set; } = null!;
    public SubscriptionPlan Plan { get; private set; }
    public bool IsInitialized { get; private set; }

    /// <summary>
    /// Private constructor for factory methods.
    /// </summary>
    private TenantContext() { }

    /// <summary>
    /// Factory: Create a scoped tenant context for the current request.
    /// </summary>
    public static TenantContext Create(Guid tenantId, string slug, SubscriptionPlan plan)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("TenantId cannot be empty", nameof(tenantId));
        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException("Slug cannot be empty", nameof(slug));

        return new TenantContext
        {
            TenantId = tenantId,
            Slug = slug,
            Plan = plan,
            IsInitialized = true
        };
    }

    /// <summary>
    /// Factory: Create an uninitialized/null context for background jobs.
    /// </summary>
    public static TenantContext CreateNull()
    {
        return new TenantContext
        {
            TenantId = Guid.Empty,
            Slug = "system",
            Plan = SubscriptionPlan.Enterprise,
            IsInitialized = false
        };
    }
}
