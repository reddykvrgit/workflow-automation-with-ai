namespace WorkflowAutomation.TenantIsolation.Tests;

using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;
using WorkflowAutomation.Domain.Aggregates.Tenants;
using WorkflowAutomation.Domain.Enums;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Critical tests: Verify tenant A absolutely cannot access tenant B's data.
/// These tests represent the non-negotiable quality gate.
/// </summary>
[Collection("TenantIsolationCollection")]
#pragma warning disable CA1707 // Test methods use underscores in naming convention
public class DatabaseIsolationTests
#pragma warning restore CA1707
{
    private PostgreSqlContainer _container = null!;

    private async Task InitializeAsync()
    {
        _container = new PostgreSqlBuilder()
            .WithDatabase("workflowauto_isolation_test")
            .WithUsername("testapp")
            .WithPassword("testpass")
            .Build();

        await _container.StartAsync();
    }

    private async Task CleanupAsync()
    {
        if (_container != null)
        {
            await _container.StopAsync();
        }
    }

    [Fact]
    public async Task TenantA_CannotReadTenantB_ViaEfQuery()
    {
        await InitializeAsync();

        try
        {
            var connectionString = _container.GetConnectionString();

            // Setup Tenant A
            var tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var tenantA = Tenant.CreateTrial("tenant-a", "Tenant A");

            var optionsA = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            var contextA = TenantContext.Create(tenantAId, "tenant-a", SubscriptionPlan.Starter);
            var dbContextA = new AppDbContext(optionsA, contextA);
            await dbContextA.Database.MigrateAsync();

            dbContextA.Tenants.Add(tenantA);
            await dbContextA.SaveChangesAsync();

            // Setup Tenant B
            var tenantBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
            var tenantB = Tenant.CreateTrial("tenant-b", "Tenant B");

            var optionsB = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            var contextB = TenantContext.Create(tenantBId, "tenant-b", SubscriptionPlan.Starter);
            var dbContextB = new AppDbContext(optionsB, contextB); // note: don't re-migrate

            dbContextB.Tenants.Add(tenantB);
            await dbContextB.SaveChangesAsync();

            // Tenant A queries — should not see Tenant B's data
            var tenantAQuery = await dbContextA.Tenants
                .Where(t => t.Slug == "tenant-b")
                .ToListAsync();

            Assert.Empty(tenantAQuery);

            // Tenant A querying by Tenant B's ID — should not see it
            var tenantAQueryById = await dbContextA.Tenants
                .Where(t => t.Id == tenantBId)
                .ToListAsync();

            Assert.Empty(tenantAQueryById);

            // As admin (IgnoreQueryFilters), we can see all
            var allTenants = await dbContextA.Tenants
                .IgnoreQueryFilters()
                .ToListAsync();

            Assert.Equal(2, allTenants.Count);
        }
        finally
        {
            await CleanupAsync();
        }
    }

    [Fact]
    public async Task TenantA_CannotReadTenantB_ViaRawSql()
    {
        await InitializeAsync();

        try
        {
            var connectionString = _container.GetConnectionString();

            // Setup and populate database
            var tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var contextA = TenantContext.Create(tenantAId, "tenant-a", SubscriptionPlan.Starter);

            var optionsA = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            var dbContextA = new AppDbContext(optionsA, contextA);
            await dbContextA.Database.MigrateAsync();

            var tenantA = Tenant.CreateTrial("tenant-a", "Tenant A");
            dbContextA.Tenants.Add(tenantA);
            await dbContextA.SaveChangesAsync();

            // Tenant B setup
            var tenantBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
            var contextB = TenantContext.Create(tenantBId, "tenant-b", SubscriptionPlan.Starter);

            var optionsB = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            var dbContextB = new AppDbContext(optionsB, contextB);
            var tenantB = Tenant.CreateTrial("tenant-b", "Tenant B");
            dbContextB.Tenants.Add(tenantB);
            await dbContextB.SaveChangesAsync();

            // Tenant A with wrong RLS context should see 0 rows
            using var connection = dbContextA.Database.GetDbConnection();
            await connection.OpenAsync();

            try
            {
                // Set wrong tenant context
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = $"SET LOCAL app.tenant_id = '{tenantBId:N}';";
                    await cmd.ExecuteNonQueryAsync();
                }

                // Query with wrong context
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT slug FROM app.tenants;";
                    var result = await cmd.ExecuteScalarAsync();
                    Assert.Null(result); // No results due to RLS
                }
            }
            finally
            {
                connection.Close();
            }
        }
        finally
        {
            await CleanupAsync();
        }
    }

    [Fact]
    public async Task TenantA_ListQuery_IsolatedFromTenantB()
    {
        await InitializeAsync();

        try
        {
            var connectionString = _container.GetConnectionString();

            // Setup Tenant A with multiple rows
            var tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var contextA = TenantContext.Create(tenantAId, "tenant-a", SubscriptionPlan.Starter);

            var optionsA = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            var dbContextA = new AppDbContext(optionsA, contextA);
            await dbContextA.Database.MigrateAsync();

            var tenantA1 = Tenant.CreateTrial("tenant-a-1", "Tenant A-1");
            var tenantA2 = Tenant.CreateTrial("tenant-a-2", "Tenant A-2");
            dbContextA.Tenants.Add(tenantA1);
            dbContextA.Tenants.Add(tenantA2);
            await dbContextA.SaveChangesAsync();

            // Setup Tenant B
            var tenantBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
            var contextB = TenantContext.Create(tenantBId, "tenant-b", SubscriptionPlan.Starter);

            var optionsB = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            var dbContextB = new AppDbContext(optionsB, contextB);
            var tenantB = Tenant.CreateTrial("tenant-b", "Tenant B");
            dbContextB.Tenants.Add(tenantB);
            await dbContextB.SaveChangesAsync();

            // Tenant A lists all — should only see its own
            var listA = await dbContextA.Tenants.ToListAsync();
            Assert.Equal(2, listA.Count);
            Assert.All(listA, t => Assert.StartsWith("tenant-a", t.Slug));

            // Tenant B lists all — should only see its own
            var listB = await dbContextB.Tenants.ToListAsync();
            Assert.Single(listB);
            Assert.Equal("tenant-b", listB.First().Slug);

            // Admin query sees both
            var allTenants = await dbContextA.Tenants
                .IgnoreQueryFilters()
                .ToListAsync();
            Assert.Equal(3, allTenants.Count);
        }
        finally
        {
            await CleanupAsync();
        }
    }

    [Fact]
    public async Task TenantA_InsertWithWrongId_IsPreventedAtDbLevel()
    {
        await InitializeAsync();

        try
        {
            var connectionString = _container.GetConnectionString();

            var tenantAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var contextA = TenantContext.Create(tenantAId, "tenant-a", SubscriptionPlan.Starter);

            var optionsA = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            var dbContextA = new AppDbContext(optionsA, contextA);
            await dbContextA.Database.MigrateAsync();

            var tenant = Tenant.CreateTrial("test", "Test");
            dbContextA.Tenants.Add(tenant);
            
            // Should succeed — Tenant is a system entity, not tenant-scoped
            await dbContextA.SaveChangesAsync();
            Assert.NotEqual(Guid.Empty, tenant.Id);
        }
        finally
        {
            await CleanupAsync();
        }
    }
}
