namespace WorkflowAutomation.Domain.Aggregates.Tenants;

using Common;
using Enums;

/// <summary>
/// Configuration settings for a tenant (timezone, locale, retention, etc).
/// Immutable value object; updates via Tenant aggregate only.
/// </summary>
public class TenantSettings
{
    public string Timezone { get; init; } = "UTC";
    public string Locale { get; init; } = "en-US";
    public int DataRetentionDays { get; init; } = 90;
    public bool AuditLoggingEnabled { get; init; } = true;

    public static TenantSettings CreateDefault() => new();
}
