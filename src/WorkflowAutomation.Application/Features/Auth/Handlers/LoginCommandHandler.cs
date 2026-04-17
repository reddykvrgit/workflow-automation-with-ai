namespace WorkflowAutomation.Application.Features.Auth.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Auth.Commands;
using WorkflowAutomation.Domain.Aggregates.Tenants;
using WorkflowAutomation.Domain.Aggregates.Users;
using WorkflowAutomation.Domain.Enums;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;
using WorkflowAutomation.Infrastructure.Security;

/// <summary>
/// Handles user login by validating credentials, generating JWT access token and refresh token.
/// Updates user's last login timestamp. Associates refresh token with user for rotation tracking.
/// Includes brute force protection via account lockout after failed attempts.
/// </summary>
public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITenantContext _tenantContext;
    private readonly IAccountLockoutService _lockoutService;

    public LoginCommandHandler(
        AppDbContext context,
        ITokenService tokenService,
        IPasswordHasher passwordHasher,
        ITenantContext tenantContext,
        IAccountLockoutService lockoutService)
    {
        _context = context;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _tenantContext = tenantContext;
        _lockoutService = lockoutService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // 1. Resolve tenant by slug to validate it exists and is active
        var tenant = await _context.Set<Tenant>()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Slug == request.TenantSlug, cancellationToken)
            ?? throw new InvalidOperationException($"Tenant '{request.TenantSlug}' not found");

        if (tenant.Status is not (TenantStatus.Trial or TenantStatus.Active))
            throw new InvalidOperationException($"Tenant is {tenant.Status} and cannot accept logins");

        // 2. Query user by email (tenant-scoped by global filter via TenantContext)
        // Note: In a real implementation, we would inject ITenantContext into DbContext scope here
        // For now, we'll query all users and filter by tenant manually
        var user = await _context.Set<User>()
            .FirstOrDefaultAsync(u => u.TenantId == tenant.Id && u.Email == request.Email, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid email or password");

        // 3. Check if account is locked due to failed login attempts
        if (await _lockoutService.IsAccountLockedAsync(user.Id, cancellationToken))
            throw new UnauthorizedAccessException("Account is temporarily locked. Try again later.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("User account is inactive");

        // 4. Verify password
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            // Record failed attempt and potentially lock account
            await _lockoutService.RecordFailedAttemptAsync(user.Id, cancellationToken);
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // 5. Login successful - reset failed attempts
        await _lockoutService.ResetFailedAttemptsAsync(user.Id, cancellationToken);

        // 6. Generate JWT access token (signed, includes claims)
        var accessToken = _tokenService.GenerateAccessToken(
            userId: user.Id,
            tenantId: tenant.Id,
            tenantSlug: tenant.Slug,
            tenantPlan: (int)tenant.Plan
        );

        // 7. Generate refresh token (returns raw token and hash)
        var refreshTokenResult = _tokenService.GenerateRefreshToken();
        
        // 8. Create RefreshToken entity (stores hashed token for revocation tracking)
        var refreshTokenEntity = RefreshToken.Create(
            userId: user.Id,
            tokenHash: refreshTokenResult.Hash,
            expiresAt: refreshTokenResult.ExpiresAt
        );

        _context.Set<RefreshToken>().Add(refreshTokenEntity);

        // 9. Update user's last login timestamp
        user.RecordLogin();
        _context.Set<User>().Update(user);

        // 10. Save changes (interceptors will auto-inject TenantId)
        await _context.SaveChangesAsync(cancellationToken);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenResult.Token,
            RefreshTokenExpiresAt = refreshTokenResult.ExpiresAt
        };
    }
}
