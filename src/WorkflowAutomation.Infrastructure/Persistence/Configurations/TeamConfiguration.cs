namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

using Domain.Aggregates.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("teams", "app");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(t => t.Slug)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.Property(t => t.ParentTeamId);

        builder.Property(t => t.TeamLeadId);

        builder.Property(t => t.MemberCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(t => t.TenantId)
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        builder.Property(t => t.UpdatedAt)
            .IsRequired();

        // Indexes
        builder.HasIndex(t => new { t.TenantId, t.Slug })
            .IsUnique()
            .HasDatabaseName("uk_team_tenant_slug");

        builder.HasIndex(t => t.ParentTeamId)
            .HasDatabaseName("ix_team_parent_id");

        builder.HasIndex(t => t.IsActive)
            .HasDatabaseName("ix_team_is_active");

        // Self-referencing foreign key for hierarchy
        builder
            .HasOne<Team>()
            .WithMany()
            .HasForeignKey(t => t.ParentTeamId)
            .OnDelete(DeleteBehavior.Restrict);

        // RLS policy will be added in migration
    }
}
