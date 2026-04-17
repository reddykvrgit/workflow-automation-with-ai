namespace WorkflowAutomation.Infrastructure.Auth;

/// <summary>
/// Password hashing service.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Hash a plaintext password using BCrypt.
    /// </summary>
    string HashPassword(string plainPassword);

    /// <summary>
    /// Verify a plaintext password against a hash.
    /// </summary>
    bool VerifyPassword(string plainPassword, string hash);
}
