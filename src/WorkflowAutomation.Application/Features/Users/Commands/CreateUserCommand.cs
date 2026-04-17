namespace WorkflowAutomation.Application.Features.Users.Commands;

using MediatR;
using WorkflowAutomation.Domain.Enums;

/// <summary>
/// Creates a new user within the current tenant, assigns them a role.
/// </summary>
public class CreateUserCommand : IRequest<CreateUserResponse>
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required RoleType RoleType { get; set; }
}

public class CreateUserResponse
{
    public required Guid UserId { get; set; }
    public required string Email { get; set; }
}
