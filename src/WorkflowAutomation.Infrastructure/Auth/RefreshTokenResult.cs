namespace WorkflowAutomation.Infrastructure.Auth;

/// <summary>
/// Result of refresh token generation containing the raw token and metadata.
/// </summary>
public class RefreshTokenResult
{
    public required string Token { get; set; }
    public required string Hash { get; set; }
    public required DateTime ExpiresAt { get; set; }
}
