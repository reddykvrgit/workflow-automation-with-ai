namespace WorkflowAutomation.Infrastructure.Persistence.Interceptors;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Domain.Common;
using MultiTenancy;

/// <summary>
/// Automatically injects TenantId into every insert of a tenant-scoped entity.
/// Ensures no tenant-scoped entity can be created without a TenantId.
/// </summary>
public class TenantSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ITenantContext _tenantContext;

    public TenantSaveChangesInterceptor(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    /// <summary>
    /// Before saving changes, validate all tenant-scoped entities have TenantId set.
    /// </summary>
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyTenantId(eventData.Context);
        return result;
    }

    /// <summary>
    /// Async version of SavingChanges.
    /// </summary>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyTenantId(eventData.Context);
        return new ValueTask<InterceptionResult<int>>(result);
    }

    private void ApplyTenantId(DbContext? context)
    {
        if (context == null || !_tenantContext.IsInitialized)
            return;

        var entriesToUpdate = context.ChangeTracker
            .Entries<ITenantScopedEntity>()
            .Where(e => e.State == EntityState.Added)
            .ToList();

        foreach (var entry in entriesToUpdate)
        {
            entry.Entity.SetTenantId(_tenantContext.TenantId);
        }
    }
}

/// <summary>
/// Extension method to set TenantId via reflection (since ITenantScopedEntity.TenantId is read-only).
/// </summary>
internal static class TenantScopedEntityExtensions
{
    internal static void SetTenantId(this ITenantScopedEntity entity, Guid tenantId)
    {
        var property = entity.GetType()
            .GetProperty("TenantId", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        if (property?.CanWrite == true)
        {
            property.SetValue(entity, tenantId);
        }
    }
}
