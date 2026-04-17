namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

using Domain.Aggregates.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("user_roles", "app");

        builder.HasKey(ur => ur.Id);

        builder.Property(ur => ur.UserId)
            .IsRequired();

        builder.Property(ur => ur.RoleId)
            .IsRequired();

        builder.Property(ur => ur.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(ur => ur.CreatedAt)
            .IsRequired();

        builder.Property(ur => ur.UpdatedAt)
            .IsRequired();

        // Unique constraint: user cannot have duplicate role
        builder.HasIndex(ur => new { ur.UserId, ur.RoleId })
            .IsUnique()
            .HasDatabaseName("uk_user_role");

        builder.HasIndex(ur => ur.RoleId)
            .HasDatabaseName("ix_user_role_role_id");

        builder.HasIndex(ur => ur.IsActive)
            .HasDatabaseName("ix_user_role_is_active");
    }
}
