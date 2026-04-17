namespace WorkflowAutomation.Domain.Enums;

/// <summary>
/// Status of a tenant in the system lifecycle.
/// </summary>
public enum TenantStatus
{
    Provisioning = 1,
    Trial = 2,
    Active = 3,
    Suspended = 4,
    Deprovisioned = 5
}
