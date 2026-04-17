namespace WorkflowAutomation.Infrastructure.Auth;

using Microsoft.AspNetCore.Http;

/// <summary>
/// Information about the currently authenticated user.
/// Resolved from JWT claims extracted by middleware.
/// </summary>
public interface ICurrentUser
{
    /// <summary>
    /// User ID from JWT 'sub' claim.
    /// </summary>
    Guid UserId { get; }

    /// <summary>
    /// User email (not stored in JWT, retrieved from database).
    /// </summary>
    string Email { get; }

    /// <summary>
    /// Tenant ID from JWT 'tenant_id' claim.
    /// </summary>
    Guid TenantId { get; }

    /// <summary>
    /// Tenant slug from JWT.
    /// </summary>
    string TenantSlug { get; }

    /// <summary>
    /// Tenant plan from JWT.
    /// </summary>
    int TenantPlan { get; }

    /// <summary>
    /// User's roles.
    /// </summary>
    IEnumerable<string> Roles { get; }

    /// <summary>
    /// Whether a user is authenticated.
    /// </summary>
    bool IsAuthenticated { get; }
}

/// <summary>
/// Implementation of ICurrentUser from IHttpContextAccessor.
/// </summary>
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private Guid? _userId;
    private string? _email;
    private Guid? _tenantId;
    private string? _tenantSlug;
    private int? _tenantPlan;
    private List<string>? _roles;

    public Guid UserId => _userId ??= ExtractUserIdFromContext();
    public string Email => _email ??= ExtractEmailFromContext();
    public Guid TenantId => _tenantId ??= ExtractTenantIdFromContext();
    public string TenantSlug => _tenantSlug ??= ExtractTenantSlugFromContext();
    public int TenantPlan => _tenantPlan ??= ExtractTenantPlanFromContext();
    public IEnumerable<string> Roles => _roles ??= ExtractRolesFromContext();
    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
    }

    private Guid ExtractUserIdFromContext()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null)
            return Guid.Empty;

        var claim = user.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        if (claim != null && Guid.TryParse(claim.Value, out var userId))
        {
            return userId;
        }

        return Guid.Empty;
    }

    private string ExtractEmailFromContext()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null)
            return string.Empty;

        // Email is not stored in JWT, would need to be retrieved from database
        // For now, return empty - caller should fetch from database if needed
        return string.Empty;
    }

    private Guid ExtractTenantIdFromContext()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null)
            return Guid.Empty;

        var claim = user.FindFirst(JwtClaims.TenantId);
        if (claim != null && Guid.TryParse(claim.Value, out var tenantId))
        {
            return tenantId;
        }

        return Guid.Empty;
    }

    private string ExtractTenantSlugFromContext()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null)
            return string.Empty;

        var claim = user.FindFirst(JwtClaims.TenantSlug);
        return claim?.Value ?? string.Empty;
    }

    private int ExtractTenantPlanFromContext()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null)
            return 0;

        var claim = user.FindFirst(JwtClaims.TenantPlan);
        if (claim != null && Enum.TryParse<Domain.Enums.SubscriptionPlan>(claim.Value, out var plan))
        {
            return (int)plan;
        }

        return 0;
    }

    private List<string> ExtractRolesFromContext()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null)
            return new List<string>();

        var roles = user.FindAll(System.Security.Claims.ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        return roles;
    }
}

