namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Aggregates.Tenants;

/// <summary>
/// EF Core configuration for the Tenant entity.
/// Defines table name, column types, constraints, indexes.
/// </summary>
public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants", schema: "app");

        // Primary key
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .ValueGeneratedNever(); // GUID generated in domain

        // Unique constraints
        builder.HasIndex(t => t.Slug)
            .IsUnique()
            .HasDatabaseName("uk_tenant_slug");

        // Column configurations
        builder.Property(t => t.Slug)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(t => t.Name)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(t => t.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(t => t.Plan)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(t => t.DataRegion)
            .HasMaxLength(50)
            .IsRequired();

        // Settings as JSONB
        builder.Property(t => t.Settings)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(t => t.TrialExpiresAt)
            .HasColumnType("timestamp with time zone");

        builder.Property(t => t.WorkflowExecutionCount)
            .HasColumnType("bigint")
            .HasDefaultValue(0L);

        builder.Property(t => t.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(t => t.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        // Indexes for common queries
        builder.HasIndex(t => t.Status)
            .HasDatabaseName("ix_tenant_status");

        builder.HasIndex(t => t.CreatedAt)
            .HasDatabaseName("ix_tenant_created_at");
    }
}
