namespace WorkflowAutomation.Domain.Common;

/// <summary>
/// Base entity for all tenant-scoped entities with built-in TenantId.
/// </summary>
public abstract class TenantScopedEntity : BaseEntity, ITenantScopedEntity
{
    public Guid TenantId { get; protected set; }

    protected TenantScopedEntity() { }

    protected TenantScopedEntity(Guid tenantId)
    {
        TenantId = tenantId;
    }
}
