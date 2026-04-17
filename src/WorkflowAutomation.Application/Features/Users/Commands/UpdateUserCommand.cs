namespace WorkflowAutomation.Application.Features.Users.Commands;

using MediatR;

/// <summary>
/// Updates a user's profile (first name, last name).
/// </summary>
public class UpdateUserCommand : IRequest<UpdateUserResponse>
{
    public required Guid UserId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}

public class UpdateUserResponse
{
    public required Guid UserId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}
