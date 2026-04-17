namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

using Domain.Aggregates.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class WorkflowInstanceConfiguration : IEntityTypeConfiguration<WorkflowInstance>
{
    public void Configure(EntityTypeBuilder<WorkflowInstance> builder)
    {
        builder.ToTable("workflow_instances", "app");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.TenantId).IsRequired();
        builder.Property(w => w.WorkflowDefinitionId).IsRequired();
        builder.Property(w => w.WorkflowName).IsRequired().HasMaxLength(255);
        builder.Property(w => w.InitiatedByUserId).IsRequired();
        builder.Property(w => w.Status).IsRequired();
        builder.Property(w => w.CurrentStepId).HasMaxLength(100);
        builder.Property(w => w.NextStepId).HasMaxLength(100);
        builder.Property(w => w.DataJson).IsRequired().HasColumnType("jsonb");
        builder.Property(w => w.TaskCount).IsRequired().HasDefaultValue(0);
        builder.Property(w => w.CreatedAt).IsRequired();
        builder.Property(w => w.UpdatedAt).IsRequired();

        builder.HasIndex(w => new { w.TenantId, w.Status }).HasDatabaseName("ix_workflow_instance_tenant_status");
        builder.HasIndex(w => new { w.TenantId, w.WorkflowDefinitionId }).HasDatabaseName("ix_workflow_instance_tenant_def");
        builder.HasIndex(w => w.InitiatedByUserId).HasDatabaseName("ix_workflow_instance_initiated_by");
        builder.HasIndex(w => w.CreatedAt).HasDatabaseName("ix_workflow_instance_created_at");
    }
}

public class WorkflowTaskConfiguration : IEntityTypeConfiguration<WorkflowTask>
{
    public void Configure(EntityTypeBuilder<WorkflowTask> builder)
    {
        builder.ToTable("workflow_tasks", "app");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.TenantId).IsRequired();
        builder.Property(w => w.WorkflowInstanceId).IsRequired();
        builder.Property(w => w.StepId).IsRequired().HasMaxLength(100);
        builder.Property(w => w.TaskType).IsRequired().HasMaxLength(50);
        builder.Property(w => w.Name).IsRequired().HasMaxLength(255);
        builder.Property(w => w.Description).HasMaxLength(2000);
        builder.Property(w => w.Status).IsRequired();
        builder.Property(w => w.Result).HasMaxLength(500);
        builder.Property(w => w.CreatedAt).IsRequired();
        builder.Property(w => w.UpdatedAt).IsRequired();

        builder.HasIndex(w => new { w.TenantId, w.Status }).HasDatabaseName("ix_workflow_task_tenant_status");
        builder.HasIndex(w => w.WorkflowInstanceId).HasDatabaseName("ix_workflow_task_instance");
        builder.HasIndex(w => w.AssignedToUserId).HasDatabaseName("ix_workflow_task_assigned_to");
        builder.HasIndex(w => w.CreatedAt).HasDatabaseName("ix_workflow_task_created_at");
    }
}
