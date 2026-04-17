namespace WorkflowAutomation.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Domain.Aggregates.Tenants;
using Domain.Aggregates.Roles;
using Domain.Aggregates.Teams;
using Domain.Aggregates.Workflows;
using WorkflowAutomation.Domain.Aggregates.Audit;
using Domain.Common;
using Configurations;
using Interceptors;
using MultiTenancy;
using WorkflowAutomation.Domain.Aggregates.Users;

/// <summary>
/// Main DbContext for Workflow Automation application.
/// 
/// Isolation strategy:
/// 1. EF global query filters — LINQ queries only see current tenant's rows
/// 2. PostgreSQL RLS policies — raw SQL also scoped by PostgreSQL
/// 3. Interceptors — automatically set app.tenant_id for RLS, inject TenantId on INSERT
/// </summary>
public class AppDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;
    private readonly AuditInterceptor? _auditInterceptor;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserTeam> UserTeams => Set<UserTeam>();
    public DbSet<WorkflowDefinition> WorkflowDefinitions => Set<WorkflowDefinition>();
    public DbSet<WorkflowInstance> WorkflowInstances => Set<WorkflowInstance>();
    public DbSet<WorkflowTask> WorkflowTasks => Set<WorkflowTask>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        ITenantContext tenantContext,
        AuditInterceptor? auditInterceptor = null)
        : base(options)
    {
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _auditInterceptor = auditInterceptor;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        // Add interceptors for tenant isolation and auditing
        var interceptors = new List<IInterceptor>
        {
            new TenantDbConnectionInterceptor(_tenantContext),
            new TenantSaveChangesInterceptor(_tenantContext)
        };

        if (_auditInterceptor is not null)
        {
            interceptors.Add(_auditInterceptor);
        }

        optionsBuilder.AddInterceptors(interceptors.ToArray());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new TenantConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
        modelBuilder.ApplyConfiguration(new RoleConfiguration());
        modelBuilder.ApplyConfiguration(new TeamConfiguration());
        modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
        modelBuilder.ApplyConfiguration(new UserTeamConfiguration());
        modelBuilder.ApplyConfiguration(new WorkflowDefinitionConfiguration());
        modelBuilder.ApplyConfiguration(new WorkflowInstanceConfiguration());
        modelBuilder.ApplyConfiguration(new WorkflowTaskConfiguration());
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());

        // Apply global query filters for tenant isolation
        // This automatically scopes every DbSet<T> where T : ITenantScopedEntity
        ApplyTenantScopedFilters(modelBuilder);

        // Disable cascading deletes by default (safer)
        foreach (var relationship in modelBuilder.Model
            .GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }

    /// <summary>
    /// Apply global query filters to all tenant-scoped entities.
    /// Ensures EF Core queries automatically filter by TenantId.
    /// </summary>
    private void ApplyTenantScopedFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantScopedEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType);
                var property = System.Linq.Expressions.Expression.Property(parameter, "TenantId");
                var value = System.Linq.Expressions.Expression.Constant(_tenantContext.TenantId);
                var equality = System.Linq.Expressions.Expression.Equal(property, value);
                var lambda = System.Linq.Expressions.Expression.Lambda(equality, parameter);

                // Apply the filter only if tenant is initialized
                if (_tenantContext.IsInitialized)
                {
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Validate tenant-scoped entities have correct TenantId
        var invalidEntries = ChangeTracker
            .Entries<ITenantScopedEntity>()
            .Where(e => e.State != EntityState.Detached && 
                       _tenantContext.IsInitialized &&
                       e.Entity.TenantId != _tenantContext.TenantId)
            .ToList();

        if (invalidEntries.Any())
        {
            throw new InvalidOperationException(
                $"Attempted to save {invalidEntries.Count} entities with mismatched TenantId. " +
                $"CurrentTenantId: {_tenantContext.TenantId}");
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        // Validate tenant-scoped entities have correct TenantId
        var invalidEntries = ChangeTracker
            .Entries<ITenantScopedEntity>()
            .Where(e => e.State != EntityState.Detached && 
                       _tenantContext.IsInitialized &&
                       e.Entity.TenantId != _tenantContext.TenantId)
            .ToList();

        if (invalidEntries.Any())
        {
            throw new InvalidOperationException(
                $"Attempted to save {invalidEntries.Count} entities with mismatched TenantId. " +
                $"CurrentTenantId: {_tenantContext.TenantId}");
        }

        return base.SaveChanges();
    }
}
