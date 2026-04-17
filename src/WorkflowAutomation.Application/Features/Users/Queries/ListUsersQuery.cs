namespace WorkflowAutomation.Application.Features.Users.Queries;

using MediatR;

/// <summary>
/// Lists users within the current tenant with pagination.
/// </summary>
public class ListUsersQuery : IRequest<ListUsersResponse>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class ListUsersResponse
{
    public required List<ListUsersItem> Items { get; set; }
    public required int TotalCount { get; set; }
    public required int PageNumber { get; set; }
    public required int PageSize { get; set; }
}

public class ListUsersItem
{
    public required Guid Id { get; set; }
    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required bool IsActive { get; set; }
    public required DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
