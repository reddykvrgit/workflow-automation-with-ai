namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

using Domain.Aggregates.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles", "app");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.RoleType)
            .IsRequired()
            .HasColumnType("integer");

        builder.Property(r => r.Description)
            .HasMaxLength(500);

        builder.Property(r => r.Permissions)
            .IsRequired()
            .HasColumnType("bigint");

        builder.Property(r => r.IsBuiltIn)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(r => r.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(r => r.UserCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.TenantId)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt)
            .IsRequired();

        // Indexes
        builder.HasIndex(r => new { r.TenantId, r.Name })
            .IsUnique()
            .HasDatabaseName("uk_role_tenant_name");

        builder.HasIndex(r => r.IsActive)
            .HasDatabaseName("ix_role_is_active");

        builder.HasIndex(r => r.CreatedAt)
            .HasDatabaseName("ix_role_created_at");

        // RLS policy will be added in migration
    }
}
