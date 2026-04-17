namespace WorkflowAutomation.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowAutomation.Application.Features.Auth.Commands;
using WorkflowAutomation.Infrastructure.Auth;

/// <summary>
/// Authentication controller for user login, logout, and token refresh.
/// </summary>
[ApiController]
[Route("v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AuthController> _logger;
    private readonly ICurrentUser _currentUser;

    // Cookie settings
    private const string RefreshTokenCookieName = "refresh_token";
    private const int RefreshTokenCookieExpiryDays = 7;

    public AuthController(IMediator mediator, ILogger<AuthController> logger, ICurrentUser currentUser)
    {
        _mediator = mediator;
        _logger = logger;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Login endpoint.
    /// POST /v1/auth/login
    /// Body: { email: string, password: string, tenantSlug: string }
    /// Response: { accessToken: string, refreshTokenExpiresAt: datetime }
    /// Sets httpOnly secure refresh token cookie.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var command = new LoginCommand
            {
                Email = request.Email,
                Password = request.Password,
                TenantSlug = request.TenantSlug
            };

            var result = await _mediator.Send(command, cancellationToken);

            // Set refresh token in httpOnly secure cookie
            Response.Cookies.Append(
                RefreshTokenCookieName,
                result.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = result.RefreshTokenExpiresAt
                });

            _logger.LogInformation("User logged in successfully");

            return Ok(new LoginResponse
            {
                AccessToken = result.AccessToken,
                RefreshTokenExpiresAt = result.RefreshTokenExpiresAt
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Login failed: {Message}", ex.Message);
            return Unauthorized(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Login failed: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login error");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Refresh token endpoint.
    /// POST /v1/auth/refresh
    /// Requires valid JWT access token in Authorization header
    /// Uses refresh token from httpOnly cookie
    /// Response: { accessToken: string, refreshTokenExpiresAt: datetime }
    /// </summary>
    [HttpPost("refresh")]
    [Authorize] // Requires valid JWT
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        try
        {
            // 1. Get refresh token from cookie
            if (!Request.Cookies.TryGetValue(RefreshTokenCookieName, out var refreshToken) || string.IsNullOrEmpty(refreshToken))
            {
                _logger.LogWarning("Refresh token not found in cookies");
                return Unauthorized(new { error = "Refresh token not found" });
            }

            // 2. Send refresh command (requires JWT context from [Authorize])
            var command = new RefreshTokenCommand
            {
                RefreshToken = refreshToken
            };

            var result = await _mediator.Send(command, cancellationToken);

            // 3. Update refresh token in cookie (new token after rotation)
            Response.Cookies.Append(
                RefreshTokenCookieName,
                result.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = result.RefreshTokenExpiresAt
                });

            _logger.LogInformation("Token refreshed successfully");

            return Ok(new RefreshTokenResponse
            {
                AccessToken = result.AccessToken,
                RefreshTokenExpiresAt = result.RefreshTokenExpiresAt
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Refresh failed: {Message}", ex.Message);
            return Unauthorized(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Refresh error");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Logout endpoint.
    /// POST /v1/auth/logout
    /// Requires valid JWT access token in Authorization header
    /// Revokes all refresh tokens.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        try
        {
            var command = new LogoutCommand
            {
                UserId = _currentUser.UserId
            };

            await _mediator.Send(command, cancellationToken);

            // Clear refresh token cookie
            Response.Cookies.Delete(RefreshTokenCookieName);

            _logger.LogInformation("User logged out successfully");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Logout error");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Get current user info endpoint.
    /// GET /v1/auth/me
    /// Requires valid JWT access token in Authorization header
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetCurrentUser()
    {
        try
        {
            return Ok(new CurrentUserResponse
            {
                UserId = _currentUser.UserId,
                Email = _currentUser.Email,
                TenantId = _currentUser.TenantId,
                TenantSlug = _currentUser.TenantSlug,
                TenantPlan = _currentUser.TenantPlan,
                Roles = _currentUser.Roles.ToArray()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user");
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Internal server error" });
        }
    }
}

/// <summary>
/// Request/Response DTOs for authentication endpoints.
/// </summary>

public class LoginRequest
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string TenantSlug { get; set; }
}

public class LoginResponse
{
    public required string AccessToken { get; set; }
    public required DateTime RefreshTokenExpiresAt { get; set; }
}

public class RefreshTokenResponse
{
    public required string AccessToken { get; set; }
    public required DateTime RefreshTokenExpiresAt { get; set; }
}

public class CurrentUserResponse
{
    public required Guid UserId { get; set; }
    public required string Email { get; set; }
    public required Guid TenantId { get; set; }
    public required string TenantSlug { get; set; }
    public required int TenantPlan { get; set; }
    public required string[] Roles { get; set; }
}
