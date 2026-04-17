namespace WorkflowAutomation.Infrastructure.MultiTenancy;

using Domain.Enums;

/// <summary>
/// Provides tenant context for the current request/operation.
/// Injected as a scoped service into the DI container.
/// </summary>
public interface ITenantContext
{
    /// <summary>
    /// The ID of the current tenant (from JWT claim or header).
    /// </summary>
    Guid TenantId { get; }

    /// <summary>
    /// The URL slug of the tenant (e.g., "acmecorp").
    /// </summary>
    string Slug { get; }

    /// <summary>
    /// The subscription plan of the tenant.
    /// </summary>
    SubscriptionPlan Plan { get; }

    /// <summary>
    /// True if a tenant is currently scoped to this context.
    /// False for background jobs or platform admin operations.
    /// </summary>
    bool IsInitialized { get; }
}
