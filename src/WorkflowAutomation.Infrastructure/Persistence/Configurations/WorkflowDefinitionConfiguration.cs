namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

using Domain.Aggregates.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class WorkflowDefinitionConfiguration : IEntityTypeConfiguration<WorkflowDefinition>
{
    public void Configure(EntityTypeBuilder<WorkflowDefinition> builder)
    {
        builder.ToTable("workflow_definitions", "app");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(w => w.Slug)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(w => w.Version)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(w => w.Description)
            .HasMaxLength(2000);

        builder.Property(w => w.StepsJson)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(w => w.Status)
            .IsRequired();

        builder.Property(w => w.CreatedByUserId)
            .IsRequired();

        builder.Property(w => w.LastModifiedByUserId);

        builder.Property(w => w.StartStepId)
            .HasMaxLength(100);

        builder.Property(w => w.CanCreateInstances)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(w => w.TenantId)
            .IsRequired();

        builder.Property(w => w.CreatedAt)
            .IsRequired();

        builder.Property(w => w.UpdatedAt)
            .IsRequired();

        // Indexes
        builder.HasIndex(w => new { w.TenantId, w.Slug })
            .IsUnique()
            .HasDatabaseName("uk_workflow_definition_tenant_slug");

        builder.HasIndex(w => new { w.TenantId, w.Status })
            .HasDatabaseName("ix_workflow_definition_tenant_status");

        builder.HasIndex(w => w.CanCreateInstances)
            .HasDatabaseName("ix_workflow_definition_can_create_instances");

        builder.HasIndex(w => w.CreatedAt)
            .HasDatabaseName("ix_workflow_definition_created_at");
    }
}
