namespace WorkflowAutomation.Application.Features.Auth.Commands;

using MediatR;

/// <summary>
/// Refreshes an expired access token using the refresh token (from httpOnly cookie).
/// Validates refresh token, generates new access token, and optionally rotates refresh token.
/// </summary>
public class RefreshTokenCommand : IRequest<RefreshTokenResponse>
{
    public required string RefreshToken { get; set; }
}

public class RefreshTokenResponse
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
    public required DateTime RefreshTokenExpiresAt { get; set; }
}
