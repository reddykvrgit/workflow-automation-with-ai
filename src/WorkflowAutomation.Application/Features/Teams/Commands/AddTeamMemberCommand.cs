namespace WorkflowAutomation.Application.Features.Teams.Commands;

using MediatR;

/// <summary>
/// Adds a user as a member to a team.
/// </summary>
public class AddTeamMemberCommand : IRequest<Unit>
{
    public required Guid TeamId { get; set; }
    public required Guid UserId { get; set; }
}
