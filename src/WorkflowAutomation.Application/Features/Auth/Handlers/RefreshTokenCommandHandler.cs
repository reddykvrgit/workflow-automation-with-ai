namespace WorkflowAutomation.Application.Features.Auth.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Auth.Commands;
using WorkflowAutomation.Domain.Aggregates.Tenants;
using WorkflowAutomation.Domain.Aggregates.Users;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles refresh token rotation. Validates stored refresh token is not revoked/expired,
/// generates new JWT access token, and creates new refresh token (old one remains valid until expiry).
/// </summary>
public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly ICurrentUser _currentUser;

    public RefreshTokenCommandHandler(
        AppDbContext context,
        ITokenService tokenService,
        ICurrentUser currentUser)
    {
        _context = context;
        _tokenService = tokenService;
        _currentUser = currentUser;
    }

    public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // 1. Get current user from JWT claims
        var userId = _currentUser.UserId;
        var tenantId = _currentUser.TenantId;

        // 2. Query all non-revoked, non-expired refresh tokens for user to verify token against stored hashes
        var refreshTokens = await _context.Set<RefreshToken>()
            .AsNoTracking()
            .Where(rt =>
                rt.UserId == userId &&
                !rt.IsRevoked &&
                rt.ExpiresAt > DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        if (refreshTokens.Count == 0)
            throw new UnauthorizedAccessException("No valid refresh tokens found");

        // 3. Find matching token by comparing against stored hashes using BCrypt.Verify
        // BCrypt.Verify(plaintext, hash) returns true if plaintext matches the hash
        RefreshToken? validRefreshToken = null;
        foreach (var storedToken in refreshTokens)
        {
            if (BCrypt.Net.BCrypt.Verify(request.RefreshToken, storedToken.TokenHash))
            {
                validRefreshToken = storedToken;
                break;
            }
        }

        if (validRefreshToken == null)
            throw new UnauthorizedAccessException("Invalid or expired refresh token");

        // 4. Get user and tenant to regenerate claims
        var user = await _context.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException("User not found");

        var tenant = await _context.Set<Tenant>()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken)
            ?? throw new InvalidOperationException("Tenant not found");

        // 5. Generate new JWT access token
        var newAccessToken = _tokenService.GenerateAccessToken(
            userId: user.Id,
            tenantId: tenant.Id,
            tenantSlug: tenant.Slug,
            tenantPlan: (int)tenant.Plan
        );

        // 6. Generate new refresh token (rotation)
        var newRefreshTokenResult = _tokenService.GenerateRefreshToken();

        // 7. Create new RefreshToken entity
        var newRefreshTokenEntity = RefreshToken.Create(
            userId: user.Id,
            tokenHash: newRefreshTokenResult.Hash,
            expiresAt: newRefreshTokenResult.ExpiresAt
        );

        _context.Set<RefreshToken>().Add(newRefreshTokenEntity);

        // 8. Save (old token remains in DB but new one is active)
        await _context.SaveChangesAsync(cancellationToken);

        return new RefreshTokenResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshTokenResult.Token,
            RefreshTokenExpiresAt = newRefreshTokenResult.ExpiresAt
        };
    }
}
