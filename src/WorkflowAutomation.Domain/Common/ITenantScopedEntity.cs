namespace WorkflowAutomation.Domain.Common;

/// <summary>
/// Interface for entities that are scoped to a tenant.
/// </summary>
public interface ITenantScopedEntity
{
    Guid TenantId { get; }
}
