namespace WorkflowAutomation.Infrastructure.Auth;

using BCrypt.Net;

/// <summary>
/// BCrypt-based password hashing implementation.
/// </summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    public string HashPassword(string plainPassword)
    {
        if (string.IsNullOrWhiteSpace(plainPassword))
            throw new ArgumentException("Password cannot be empty", nameof(plainPassword));

        return BCrypt.HashPassword(plainPassword, workFactor: 12);
    }

    public bool VerifyPassword(string plainPassword, string hash)
    {
        if (string.IsNullOrWhiteSpace(plainPassword))
            return false;

        if (string.IsNullOrWhiteSpace(hash))
            return false;

        try
        {
            return BCrypt.Verify(plainPassword, hash);
        }
        catch
        {
            return false;
        }
    }
}
