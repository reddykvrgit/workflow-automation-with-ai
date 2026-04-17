namespace WorkflowAutomation.Domain.Aggregates.Users;

using Common;

/// <summary>
/// Refresh token stored in database.
/// Used for rotating access tokens; includes revocation and expiry.
/// </summary>
public class RefreshToken : BaseEntity
{
    /// <summary>
    /// User who owns this refresh token.
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// Hashed token value (never store plaintext).
    /// </summary>
    public string TokenHash { get; private set; } = null!;

    /// <summary>
    /// When this refresh token expires.
    /// </summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>
    /// True if this token has been revoked (explicit logout).
    /// </summary>
    public bool IsRevoked { get; private set; }

    private RefreshToken() { }

    /// <summary>
    /// Factory: Create a new refresh token.
    /// </summary>
    public static RefreshToken Create(Guid userId, string tokenHash, DateTime expiresAt)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty", nameof(userId));
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("TokenHash cannot be empty", nameof(tokenHash));
        if (expiresAt <= DateTime.UtcNow)
            throw new ArgumentException("ExpiresAt must be in the future", nameof(expiresAt));

        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Check if token is valid (not expired and not revoked).
    /// </summary>
    public bool IsValid() => !IsRevoked && ExpiresAt > DateTime.UtcNow;

    /// <summary>
    /// Revoke this token (on logout).
    /// </summary>
    public void Revoke()
    {
        IsRevoked = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
