using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkflowAutomation.Domain.Aggregates.Audit;

namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for AuditLog aggregate
/// </summary>
public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.Property(x => x.UserEmail)
            .HasColumnName("user_email")
            .HasMaxLength(256);

        builder.Property(x => x.Action)
            .HasColumnName("action")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.EntityType)
            .HasColumnName("entity_type")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.EntityId)
            .HasColumnName("entity_id");

        builder.Property(x => x.Changes)
            .HasColumnName("changes")
            .HasColumnType("jsonb");

        builder.Property(x => x.IpAddress)
            .HasColumnName("ip_address")
            .HasMaxLength(50);

        builder.Property(x => x.UserAgent)
            .HasColumnName("user_agent")
            .HasMaxLength(500);

        builder.Property(x => x.StatusCode)
            .HasColumnName("status_code");

        builder.Property(x => x.ErrorMessage)
            .HasColumnName("error_message")
            .HasMaxLength(1000);

        builder.Property(x => x.Severity)
            .HasColumnName("severity")
            .HasConversion<int>();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()")
            .IsRequired();

        // Indexes for efficient querying
        builder.HasIndex(x => x.TenantId)
            .HasDatabaseName("ix_audit_logs_tenant_id");

        builder.HasIndex(x => new { x.TenantId, x.CreatedAt })
            .HasDatabaseName("ix_audit_logs_tenant_created");

        builder.HasIndex(x => new { x.TenantId, x.EntityType, x.EntityId })
            .HasDatabaseName("ix_audit_logs_entity");

        builder.HasIndex(x => new { x.TenantId, x.UserId })
            .HasDatabaseName("ix_audit_logs_user");

        builder.HasIndex(x => new { x.TenantId, x.Severity })
            .HasDatabaseName("ix_audit_logs_severity");

        // RLS Policy for multi-tenancy
        builder.HasQueryFilter(x => x.TenantId == EF.Property<Guid>("TenantId"));
    }
}
