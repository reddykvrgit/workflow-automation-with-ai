namespace WorkflowAutomation.Domain.Aggregates.Tenants;

using Common;
using Enums;

/// <summary>
/// Tenant aggregate root.
/// Represents an independent organization with full data isolation via PostgreSQL RLS.
/// Single responsibility: manage tenant lifecycle (provision, activate, suspend, deprovision).
/// </summary>
public class Tenant : BaseEntity
{
    /// <summary>
    /// Unique slug for subdomain resolution: {slug}.api.domain.com
    /// Must be lowercase alphanumeric + hyphens, 3-32 chars, globally unique.
    /// </summary>
    public string Slug { get; private set; } = null!;

    /// <summary>
    /// Display name of the tenant organization.
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Current lifecycle status.
    /// </summary>
    public TenantStatus Status { get; private set; }

    /// <summary>
    /// Subscription plan tier.
    /// </summary>
    public SubscriptionPlan Plan { get; private set; }

    /// <summary>
    /// Data region (for future multi-region support; MVP uses single region).
    /// </summary>
    public string DataRegion { get; private set; } = "us-east-1";

    /// <summary>
    /// Immutable configuration for this tenant.
    /// </summary>
    public TenantSettings Settings { get; private set; } = null!;

    /// <summary>
    /// When the tenant's trial period expires. Null if not on trial.
    /// </summary>
    public DateTime? TrialExpiresAt { get; private set; }

    /// <summary>
    /// Total number of workflow executions (for future quota enforcement).
    /// </summary>
    public long WorkflowExecutionCount { get; private set; }

    private Tenant() { }

    /// <summary>
    /// Factory: Create a new tenant in Provisioning status with trial period.
    /// </summary>
    public static Tenant CreateTrial(
        string slug,
        string name,
        int trialDaysFromNow = 14,
        TenantSettings? settings = null)
    {
        return new Tenant
        {
            Id = Guid.NewGuid(),
            Slug = slug.ToLowerInvariant(),
            Name = name,
            Status = TenantStatus.Provisioning,
            Plan = SubscriptionPlan.Starter,
            DataRegion = "us-east-1",
            Settings = settings ?? TenantSettings.CreateDefault(),
            TrialExpiresAt = DateTime.UtcNow.AddDays(trialDaysFromNow),
            WorkflowExecutionCount = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Transition from Provisioning to Trial.
    /// Called after tenant record is inserted and initial seed data is created.
    /// </summary>
    public void ActivateTrialPeriod()
    {
        if (Status != TenantStatus.Provisioning)
            throw new InvalidOperationException($"Cannot activate trial from status {Status}");

        Status = TenantStatus.Trial;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Transition from Trial to Active (e.g., after payment).
    /// </summary>
    public void ActivatePaidPlan(SubscriptionPlan plan)
    {
        if (Status != TenantStatus.Trial)
            throw new InvalidOperationException($"Cannot activate paid plan from status {Status}");

        Status = TenantStatus.Active;
        Plan = plan;
        TrialExpiresAt = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Suspend the tenant (e.g., non-payment, abuse).
    /// </summary>
    public void Suspend()
    {
        if (Status == TenantStatus.Deprovisioned)
            throw new InvalidOperationException("Cannot suspend a deprovisioned tenant");

        Status = TenantStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivate a suspended tenant.
    /// </summary>
    public void Reactivate()
    {
        if (Status != TenantStatus.Suspended)
            throw new InvalidOperationException($"Cannot reactivate tenant from status {Status}");

        Status = TenantStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deprovision a tenant (hard delete coming in background job).
    /// After this, no new operations are accepted.
    /// </summary>
    public void Deprovision()
    {
        Status = TenantStatus.Deprovisioned;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Increment workflow execution counter for quota tracking.
    /// </summary>
    public void IncrementExecutionCount()
    {
        WorkflowExecutionCount++;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Update settings (timezone, locale, etc).
    /// </summary>
    public void UpdateSettings(TenantSettings newSettings)
    {
        Settings = newSettings ?? throw new ArgumentNullException(nameof(newSettings));
        UpdatedAt = DateTime.UtcNow;
    }
}
