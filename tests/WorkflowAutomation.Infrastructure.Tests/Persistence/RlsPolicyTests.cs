namespace WorkflowAutomation.Infrastructure.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;
using WorkflowAutomation.Domain.Aggregates.Tenants;
using WorkflowAutomation.Domain.Enums;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Tests for PostgreSQL Row-Level Security (RLS) policies.
/// Verifies that raw SQL queries are also tenant-scoped.
/// </summary>
[Collection("DatabaseCollection")]
#pragma warning disable CA1707 // Test methods use underscores in naming convention
public class RlsPolicyTests
#pragma warning restore CA1707
{
    private readonly PostgreSqlContainer _container;

    public RlsPolicyTests()
    {
        _container = new PostgreSqlBuilder()
            .WithDatabase("workflowauto_test")
            .WithUsername("testapp")
            .WithPassword("testpass")
            .Build();
    }

    [Fact]
    public async Task RawSqlQuery_WithWrongTenantId_ReturnsEmptyResult()
    {
        await _container.StartAsync();

        var connectionString = _container.GetConnectionString();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        var tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var tenantAContext = TenantContext.Create(tenantAId, "tenant-a", SubscriptionPlan.Starter);

        var dbContext = new AppDbContext(options, tenantAContext);
        await dbContext.Database.MigrateAsync();

        // Insert a tenant
        var tenant = Tenant.CreateTrial("tenant-a", "Tenant A");
        dbContext.Tenants.Add(tenant);
        await dbContext.SaveChangesAsync();

        // Try to read with wrong tenant_id via raw SQL
        var tenantBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var wrongTenantIdSet = $"SET app.tenant_id = '{tenantBId:N}';";
        
        using var connection = dbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        try
        {
            // Set wrong tenant context
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = wrongTenantIdSet;
                await cmd.ExecuteNonQueryAsync();
            }

            // Query should return empty due to RLS
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) as cnt FROM app.tenants;";
                var result = await cmd.ExecuteScalarAsync();
                Assert.Equal(0L, (long?)result ?? 0L);
            }
        }
        finally
        {
            connection.Close();
        }

        await _container.StopAsync();
    }

    [Fact]
    public async Task RawSqlQuery_WithCorrectTenantId_ReturnsRows()
    {
        await _container.StartAsync();

        var connectionString = _container.GetConnectionString();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        var tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var tenantAContext = TenantContext.Create(tenantAId, "tenant-a", SubscriptionPlan.Starter);

        var dbContext = new AppDbContext(options, tenantAContext);
        await dbContext.Database.MigrateAsync();

        // Insert a tenant
        var tenant = Tenant.CreateTrial("tenant-a", "Tenant A");
        dbContext.Tenants.Add(tenant);
        await dbContext.SaveChangesAsync();

        // Query with correct tenant_id via raw SQL should succeed
        using var connection = dbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        try
        {
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = $"SET LOCAL app.tenant_id = '{tenantAId:N}';";
                await cmd.ExecuteNonQueryAsync();
            }

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) as cnt FROM app.tenants;";
                var result = await cmd.ExecuteScalarAsync();
                Assert.Equal(1L, (long?)result ?? 0L);
            }
        }
        finally
        {
            connection.Close();
        }

        await _container.StopAsync();
    }
}
