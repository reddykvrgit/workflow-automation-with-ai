using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WorkflowAutomation.Domain.Aggregates.Audit;
using WorkflowAutomation.Infrastructure.Audit;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;

namespace WorkflowAutomation.Infrastructure.Persistence.Interceptors;

/// <summary>
/// EF Core SaveChanges interceptor that automatically captures audit log entries
/// for entity changes (Created/Updated/Deleted). Computes hash chains for integrity.
/// Skips auditing AuditLog entities to prevent infinite loops.
/// </summary>
public class AuditInterceptor : SaveChangesInterceptor
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false
    };

    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;
    private readonly AuditHashService _hashService;

    public AuditInterceptor(
        ITenantContext tenantContext,
        ICurrentUser currentUser,
        AuditHashService hashService)
    {
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        _hashService = hashService ?? throw new ArgumentNullException(nameof(hashService));
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
        {
            CreateAuditEntries(eventData.Context);
        }

        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            CreateAuditEntries(eventData.Context);
        }

        return new ValueTask<InterceptionResult<int>>(result);
    }

    private void CreateAuditEntries(DbContext context)
    {
        if (!_tenantContext.IsInitialized)
            return;

        var entries = context.ChangeTracker.Entries()
            .Where(e => e.Entity is not AuditLog &&
                        e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        if (entries.Count == 0)
            return;

        // Get the last audit log hash for chaining
        string? previousHash = null;
        if (context is AppDbContext appDbContext)
        {
            var lastAudit = appDbContext.AuditLogs
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => a.PreviousHash)
                .FirstOrDefault();
            previousHash = lastAudit;
        }

        foreach (var entry in entries)
        {
            var entityType = entry.Entity.GetType().Name;
            var entityId = GetEntityId(entry);
            var action = entry.State switch
            {
                EntityState.Added => "Created",
                EntityState.Modified => "Updated",
                EntityState.Deleted => "Deleted",
                _ => "Unknown"
            };

            AuditLog auditLog;

            if (entry.State == EntityState.Modified)
            {
                var changesJson = CaptureModifiedProperties(entry);
                auditLog = AuditLog.CreateDataModification(
                    _tenantContext.TenantId,
                    _currentUser.IsAuthenticated ? _currentUser.UserId : Guid.Empty,
                    _currentUser.IsAuthenticated ? _currentUser.Email : "system",
                    action,
                    entityType,
                    entityId,
                    changesJson);
            }
            else
            {
                auditLog = AuditLog.Create(
                    _tenantContext.TenantId,
                    _currentUser.IsAuthenticated ? _currentUser.UserId : null,
                    _currentUser.IsAuthenticated ? _currentUser.Email : "system",
                    action,
                    entityType,
                    entityId);
            }

            // Compute and set hash chain
            var hash = _hashService.ComputeHash(auditLog, previousHash);
            auditLog.SetPreviousHash(hash);
            previousHash = hash;

            context.Set<AuditLog>().Add(auditLog);
        }
    }

    private static Guid GetEntityId(EntityEntry entry)
    {
        var idProperty = entry.Properties
            .FirstOrDefault(p => p.Metadata.Name == "Id");

        if (idProperty?.CurrentValue is Guid guidId)
            return guidId;

        return Guid.Empty;
    }

    private static string CaptureModifiedProperties(EntityEntry entry)
    {
        var changes = new Dictionary<string, object?>();

        foreach (var property in entry.Properties)
        {
            if (!property.IsModified)
                continue;

            changes[property.Metadata.Name] = new
            {
                Before = property.OriginalValue,
                After = property.CurrentValue
            };
        }

        return JsonSerializer.Serialize(changes, JsonOptions);
    }
}
