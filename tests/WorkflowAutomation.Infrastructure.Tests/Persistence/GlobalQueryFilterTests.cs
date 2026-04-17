namespace WorkflowAutomation.Infrastructure.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;
using WorkflowAutomation.Domain.Aggregates.Tenants;
using WorkflowAutomation.Domain.Enums;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Tests for EF Core global query filters ensuring tenant isolation at ORM layer.
/// </summary>
[Collection("DatabaseCollection")]
#pragma warning disable CA1707,CA1001 // Test methods use underscores; async disposal handled by xUnit fixture
public class GlobalQueryFilterTests
#pragma warning restore CA1707,CA1001
{
    private readonly PostgreSqlContainer _container;
    private AppDbContext? _dbContext;
    private ITenantContext? _tenantContext;

    public GlobalQueryFilterTests()
    {
        _container = new PostgreSqlBuilder()
            .WithDatabase("workflowauto_test")
            .WithUsername("testapp")
            .WithPassword("testpass")
            .Build();
    }

    [Fact]
    public async Task InitializeDatabaseAsync()
    {
        await _container.StartAsync();

        var connectionString = _container.GetConnectionString();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        _tenantContext = TenantContext.Create(
            tenantId: Guid.Parse("11111111-1111-1111-1111-111111111111"),
            slug: "acmecorp",
            plan: SubscriptionPlan.Business);

        _dbContext = new AppDbContext(options, _tenantContext);

        // Apply migrations
        await _dbContext.Database.MigrateAsync();
    }

    [Fact]
#pragma warning disable CA1707 // Remove underscores from type or member names
    public async Task Query_WithGlobalFilter_ReturnsOnlyCurrentTenantRows()
#pragma warning restore CA1707
    {
        await InitializeDatabaseAsync();

        // Create two tenants
        var tenant1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var tenant2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");

        var tenant1 = Tenant.CreateTrial("acmecorp", "ACME Corp");
        var tenant2 = Tenant.CreateTrial("globexcorp", "Globex Corp");

        _dbContext!.Tenants.Add(tenant1);
        _dbContext.Tenants.Add(tenant2);
        await _dbContext.SaveChangesAsync();

        // Query with Tenant1 context — should only see Tenant1
        var filteredResults = await _dbContext.Tenants.ToListAsync();
        Assert.Single(filteredResults);
        Assert.Equal(tenant1.Id, filteredResults.First().Id);

        // Query without filter (admin)
        var allResults = await _dbContext.Tenants
            .IgnoreQueryFilters()
            .ToListAsync();
        Assert.Equal(2, allResults.Count);

        await _container.StopAsync();
    }

    [Fact]
#pragma warning disable CA1707 // Remove underscores from type or member names
    public async Task Query_WithMismatchedTenantId_ReturnsEmpty()
#pragma warning restore CA1707
    {
        await InitializeDatabaseAsync();

        // Tenant A context
        var tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var tenantAContext = TenantContext.Create(tenantAId, "tenant-a", SubscriptionPlan.Starter);

        var optionsA = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options;

        var dbContextA = new AppDbContext(optionsA, tenantAContext);
        await dbContextA.Database.MigrateAsync();

        var tenantA = Tenant.CreateTrial("tenant-a", "Tenant A");
        dbContextA.Tenants.Add(tenantA);
        await dbContextA.SaveChangesAsync();

        // Tenant B context
        var tenantBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var tenantBContext = TenantContext.Create(tenantBId, "tenant-b", SubscriptionPlan.Starter);

        var optionsB = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options;

        var dbContextB = new AppDbContext(optionsB, tenantBContext);

        // Tenant B should not see Tenant A's data
        var resultsForTenantB = await dbContextB.Tenants.ToListAsync();
        Assert.Empty(resultsForTenantB);

        await _container.StopAsync();
    }
}
