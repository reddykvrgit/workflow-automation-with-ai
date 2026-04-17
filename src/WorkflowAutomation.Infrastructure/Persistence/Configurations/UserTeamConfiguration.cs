namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

using Domain.Aggregates.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserTeamConfiguration : IEntityTypeConfiguration<UserTeam>
{
    public void Configure(EntityTypeBuilder<UserTeam> builder)
    {
        builder.ToTable("user_teams", "app");

        builder.HasKey(ut => ut.Id);

        builder.Property(ut => ut.UserId)
            .IsRequired();

        builder.Property(ut => ut.TeamId)
            .IsRequired();

        builder.Property(ut => ut.TeamRoleId);

        builder.Property(ut => ut.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(ut => ut.CreatedAt)
            .IsRequired();

        builder.Property(ut => ut.UpdatedAt)
            .IsRequired();

        // Unique constraint: user cannot be in same team twice
        builder.HasIndex(ut => new { ut.UserId, ut.TeamId })
            .IsUnique()
            .HasDatabaseName("uk_user_team");

        builder.HasIndex(ut => ut.TeamId)
            .HasDatabaseName("ix_user_team_team_id");

        builder.HasIndex(ut => ut.IsActive)
            .HasDatabaseName("ix_user_team_is_active");
    }
}
