namespace WorkflowAutomation.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Aggregates.Users;

/// <summary>
/// EF Core configuration for the RefreshToken entity.
/// </summary>
public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens", schema: "app");

        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Id)
            .ValueGeneratedNever();

        builder.Property(rt => rt.UserId)
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(rt => rt.TokenHash)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(rt => rt.ExpiresAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(rt => rt.IsRevoked)
            .HasDefaultValue(false);

        builder.Property(rt => rt.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(rt => rt.UpdatedAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        // Indexes
        builder.HasIndex(rt => rt.UserId)
            .HasDatabaseName("ix_refresh_token_user_id");

        builder.HasIndex(rt => rt.ExpiresAt)
            .HasDatabaseName("ix_refresh_token_expires_at");

        builder.HasIndex(rt => rt.IsRevoked)
            .HasDatabaseName("ix_refresh_token_is_revoked");
    }
}
