namespace WorkflowAutomation.Application.Features.Users.Commands;

using MediatR;

/// <summary>
/// Deactivates (soft-deletes) a user account.
/// </summary>
public class DeactivateUserCommand : IRequest<Unit>
{
    public required Guid UserId { get; set; }
}
