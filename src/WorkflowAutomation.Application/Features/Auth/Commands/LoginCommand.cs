namespace WorkflowAutomation.Application.Features.Auth.Commands;

using MediatR;

/// <summary>
/// Authenticates a user with email and password, issuing JWT access token and refresh token.
/// </summary>
public class LoginCommand : IRequest<LoginResponse>
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string TenantSlug { get; set; }
}

public class LoginResponse
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
    public required DateTime RefreshTokenExpiresAt { get; set; }
}
