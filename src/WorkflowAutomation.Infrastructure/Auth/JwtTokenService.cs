namespace WorkflowAutomation.Infrastructure.Auth;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// JWT token generation and validation service.
/// </summary>
public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<JwtTokenService> _logger;
    private readonly byte[] _signingKey;
    private readonly SecurityKey _securityKey;
    private readonly SigningCredentials _signingCredentials;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _accessTokenExpiryMinutes;

    public JwtTokenService(IConfiguration configuration, ILogger<JwtTokenService> logger)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        // Get JWT configuration
        _issuer = _configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer not configured");
        _audience = _configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience not configured");
        var secretKey = _configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("Jwt:SecretKey not configured");
        
        if (secretKey.Length < 32)
        {
            throw new InvalidOperationException("Jwt:SecretKey must be at least 32 characters (256 bits)");
        }

        _accessTokenExpiryMinutes = int.TryParse(_configuration["Jwt:AccessTokenExpiryMinutes"], out var expiry)
            ? expiry
            : 15;

        _signingKey = Encoding.UTF8.GetBytes(secretKey);
        _securityKey = new SymmetricSecurityKey(_signingKey);
        _signingCredentials = new SigningCredentials(_securityKey, SecurityAlgorithms.HmacSha256);
    }

    public string GenerateAccessToken(
        Guid userId,
        Guid tenantId,
        string tenantSlug,
        int tenantPlan,
        string[]? roles = null)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtClaims.TenantId, tenantId.ToString()),
            new(JwtClaims.TenantSlug, tenantSlug),
            new(JwtClaims.TenantPlan, ((SubscriptionPlan)tenantPlan).ToString())
        };

        // Add roles
        if (roles?.Length > 0)
        {
            foreach (var role in roles)
            {
                claims.Add(new(JwtClaims.Roles, role));
            }
        }

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_accessTokenExpiryMinutes),
            signingCredentials: _signingCredentials);

        var tokenHandler = new JwtSecurityTokenHandler();
        var jwt = tokenHandler.WriteToken(token);

        _logger.LogDebug("Generated access token for UserId={UserId}, TenantId={TenantId}", userId, tenantId);
        return jwt;
    }

    public RefreshTokenResult GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
        }

        var token = Convert.ToBase64String(randomNumber);
        var hash = BCrypt.Net.BCrypt.HashPassword(token, workFactor: 12);
        var expiresAt = DateTime.UtcNow.AddDays(7);

        return new RefreshTokenResult
        {
            Token = token,
            Hash = hash,
            ExpiresAt = expiresAt
        };
    }

    public Dictionary<string, string>? ValidateAndExtractClaims(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _securityKey,
                ValidateIssuer = true,
                ValidIssuer = _issuer,
                ValidateAudience = true,
                ValidAudience = _audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

            if (!(validatedToken is JwtSecurityToken jwtToken))
            {
                _logger.LogWarning("Token validation failed: not a JWT");
                return null;
            }

            var claims = new Dictionary<string, string>();
            foreach (var claim in principal.Claims)
            {
                claims[claim.Type] = claim.Value;
            }

            _logger.LogDebug("Token validated successfully for UserId={UserId}", claims.GetValueOrDefault(JwtRegisteredClaimNames.Sub));
            return claims;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Token validation failed");
            return null;
        }
    }
}
