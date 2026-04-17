namespace WorkflowAutomation.Infrastructure.Auth;

/// <summary>
/// JWT token claims and configuration constants.
/// </summary>
public static class JwtClaims
{
    public const string TenantId = "tenant_id";
    public const string TenantSlug = "tenant_slug";
    public const string TenantPlan = "tenant_plan";
    public const string Roles = "roles";
    public const string Permissions = "permissions";
}

/// <summary>
/// JWT token service for generating access and refresh tokens.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Generate a short-lived access token (JWT).
    /// </summary>
    string GenerateAccessToken(Guid userId, Guid tenantId, string tenantSlug, int tenantPlan, string[]? roles = null);

    /// <summary>
    /// Generate a refresh token value (random bytes encoded) with hash for storage and expiry.
    /// </summary>
    RefreshTokenResult GenerateRefreshToken();

    /// <summary>
    /// Validate and parse a JWT token. Returns claims if valid, null if invalid.
    /// </summary>
    Dictionary<string, string>? ValidateAndExtractClaims(string token);
}
