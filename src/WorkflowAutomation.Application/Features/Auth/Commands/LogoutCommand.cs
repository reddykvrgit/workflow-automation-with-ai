namespace WorkflowAutomation.Application.Features.Auth.Commands;

using MediatR;

/// <summary>
/// Logs out a user by revoking their refresh token.
/// </summary>
public class LogoutCommand : IRequest<Unit>
{
    public required Guid UserId { get; set; }
}
