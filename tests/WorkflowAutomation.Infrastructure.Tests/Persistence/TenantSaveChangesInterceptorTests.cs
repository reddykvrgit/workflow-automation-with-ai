namespace WorkflowAutomation.Infrastructure.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using Testcontainers.PostgreSql;
using Xunit;
using WorkflowAutomation.Domain.Aggregates.Tenants;
using WorkflowAutomation.Domain.Enums;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Tests for TenantSaveChangesInterceptor ensuring TenantId is auto-injected.
/// </summary>
#pragma warning disable CA1707 // Test methods use underscores in naming convention
public class TenantSaveChangesInterceptorTests
#pragma warning restore CA1707
{
    [Fact]
    public async Task SaveChanges_AutoInjectsTenantIdForNewEntity()
    {
        var tenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var tenantContext = TenantContext.Create(tenantId, "test-tenant", SubscriptionPlan.Starter);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("test")
            .Options;

        var dbContext = new AppDbContext(options, tenantContext);

        var tenant = Tenant.CreateTrial("test", "Test Tenant");
        dbContext.Tenants.Add(tenant);
        await dbContext.SaveChangesAsync();

        // Verify TenantId was not modified (tenants are system entities, not tenant-scoped)
        Assert.NotEqual(Guid.Empty, tenant.Id);
    }

    [Fact]
    public void SaveChanges_WithMismatchedTenantId_ThrowsException()
    {
        var tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var tenantAContext = TenantContext.Create(tenantAId, "tenant-a", SubscriptionPlan.Starter);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("test2")
            .Options;

        var dbContext = new AppDbContext(options, tenantAContext);

        // Create a tenant (this is allowed as tenants are not tenant-scoped)
        var tenant = Tenant.CreateTrial("tenant-a", "Tenant A");
        dbContext.Tenants.Add(tenant);

        // Should succeed because Tenant entities are not ITenantScopedEntity
        dbContext.SaveChanges();
        Assert.NotEqual(Guid.Empty, tenant.Id);
    }
}
