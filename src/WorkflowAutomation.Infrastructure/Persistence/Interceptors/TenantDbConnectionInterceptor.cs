namespace WorkflowAutomation.Infrastructure.Persistence.Interceptors;

using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MultiTenancy;

/// <summary>
/// Configures PostgreSQL Row-Level Security (RLS) for every database connection.
/// Sets the app.tenant_id session variable that RLS policies will check.
/// 
/// This ensures even raw SQL queries are scoped to the current tenant.
/// </summary>
public class TenantDbConnectionInterceptor : DbConnectionInterceptor
{
    private readonly ITenantContext _tenantContext;
    private const string TenantIdVariable = "app.tenant_id";

    public TenantDbConnectionInterceptor(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    /// <summary>
    /// After opening a connection, set the PostgreSQL session variable for RLS.
    /// </summary>
    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        if (_tenantContext.IsInitialized)
        {
            await SetTenantIdAsync(connection, _tenantContext.TenantId, cancellationToken);
        }

        await base.ConnectionOpenedAsync(connection, eventData, cancellationToken);
    }

    /// <summary>
    /// For sync connections (rare in ASP.NET Core), also set the tenant ID.
    /// </summary>
    public override void ConnectionOpened(
        DbConnection connection,
        ConnectionEndEventData eventData)
    {
        if (_tenantContext.IsInitialized)
        {
            SetTenantId(connection, _tenantContext.TenantId);
        }

        base.ConnectionOpened(connection, eventData);
    }

    private async Task SetTenantIdAsync(DbConnection connection, Guid tenantId, CancellationToken cancellationToken)
    {
        try
        {
            var command = connection.CreateCommand();
            command.CommandText = $"SET LOCAL app.tenant_id = '{tenantId:N}'";
            await command.ExecuteNonQueryAsync(cancellationToken);
            command.Dispose();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to set tenant context for RLS. TenantId: {tenantId}", ex);
        }
    }

    private void SetTenantId(DbConnection connection, Guid tenantId)
    {
        try
        {
            var command = connection.CreateCommand();
            command.CommandText = $"SET LOCAL app.tenant_id = '{tenantId:N}'";
            command.ExecuteNonQuery();
            command.Dispose();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to set tenant context for RLS. TenantId: {tenantId}", ex);
        }
    }
}
