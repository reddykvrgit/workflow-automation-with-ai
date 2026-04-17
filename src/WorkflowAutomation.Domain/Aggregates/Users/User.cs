namespace WorkflowAutomation.Domain.Aggregates.Users;

using Common;

/// <summary>
/// User aggregate root.
/// Represents an authenticated actor in the system within a tenant.
/// </summary>
public partial class User : TenantScopedEntity
{
    /// <summary>
    /// Email address (unique within tenant).
    /// </summary>
    public string Email { get; private set; } = null!;

    /// <summary>
    /// BCrypt-hashed password.
    /// </summary>
    public string PasswordHash { get; private set; } = null!;

    /// <summary>
    /// First name of the user.
    /// </summary>
    public string FirstName { get; private set; } = null!;

    /// <summary>
    /// Last name of the user.
    /// </summary>
    public string LastName { get; private set; } = null!;

    /// <summary>
    /// Whether this user account is active.
    /// Inactive users cannot log in.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// When the user last logged in.
    /// </summary>
    public DateTime? LastLoginAt { get; private set; }

    /// <summary>
    /// Navigation: Refresh tokens for this user.
    /// </summary>
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

    /// <summary>
    /// Number of failed login attempts (used for account lockout).
    /// </summary>
    public int FailedLoginAttempts { get; private set; }

    /// <summary>
    /// When the account lockout expires (if locked).
    /// Null if account is not locked.
    /// </summary>
    public DateTime? LockoutEndTime { get; private set; }

    private User() { }

    /// <summary>
    /// Factory: Create a new user.
    /// </summary>
    public static User Create(
        Guid tenantId,
        string email,
        string passwordHash,
        string firstName,
        string lastName)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("TenantId cannot be empty", nameof(tenantId));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("PasswordHash cannot be empty", nameof(passwordHash));
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("FirstName cannot be empty", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("LastName cannot be empty", nameof(lastName));

        return new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash,
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
            LastLoginAt = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Update user's profile (first name, last name).
    /// </summary>
    public void UpdateProfile(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("FirstName cannot be empty", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("LastName cannot be empty", nameof(lastName));

        FirstName = firstName;
        LastName = lastName;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivate this user (soft delete).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivate a deactivated user.
    /// </summary>
    public void Reactivate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Change user's password.
    /// </summary>
    public void ChangePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("PasswordHash cannot be empty", nameof(newPasswordHash));

        PasswordHash = newPasswordHash;
        // Revoke all existing refresh tokens on password change
        foreach (var token in RefreshTokens)
        {
            if (token.IsValid())
            {
                token.Revoke();
            }
        }
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Record successful login.
    /// </summary>
    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Add a refresh token for this user.
    /// </summary>
    public void AddRefreshToken(RefreshToken token)
    {
        ArgumentNullException.ThrowIfNull(token);
        if (token.UserId != Id)
            throw new InvalidOperationException("Refresh token does not belong to this user");

        RefreshTokens.Add(token);
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Revoke all refresh tokens (force logout everywhere).
    /// </summary>
    public void RevokeAllRefreshTokens()
    {
        foreach (var token in RefreshTokens)
        {
            if (!token.IsRevoked)
            {
                token.Revoke();
            }
        }
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Increment failed login attempt counter.
    /// Used to track brute force attempts.
    /// </summary>
    public void IncrementFailedLoginAttempts()
    {
        FailedLoginAttempts++;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Lock the account until a specified time.
    /// </summary>
    public void LockAccount(DateTime lockoutEndTime)
    {
        if (lockoutEndTime <= DateTime.UtcNow)
            throw new ArgumentException("Lockout end time must be in the future", nameof(lockoutEndTime));

        LockoutEndTime = lockoutEndTime;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Unlock the account and reset failed attempt counter.
    /// </summary>
    public void UnlockAccount()
    {
        FailedLoginAttempts = 0;
        LockoutEndTime = null;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reset failed login attempts after successful login.
    /// </summary>
    public void ResetFailedLoginAttempts()
    {
        FailedLoginAttempts = 0;
        LockoutEndTime = null;
        UpdatedAt = DateTime.UtcNow;
    }
}
