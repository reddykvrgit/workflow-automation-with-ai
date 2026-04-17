namespace WorkflowAutomation.Application.Features.Users.Queries;

using MediatR;

/// <summary>
/// Retrieves a single user by ID within the current tenant.
/// </summary>
public class GetUserQuery : IRequest<GetUserResponse>
{
    public required Guid UserId { get; set; }
}

public class GetUserResponse
{
    public required Guid Id { get; set; }
    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required bool IsActive { get; set; }
    public required DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public List<string> Roles { get; set; } = new();
}
