namespace WorkflowAutomation.Application.Features.Roles.Queries;

using MediatR;
using WorkflowAutomation.Domain.Enums;

/// <summary>
/// Lists all roles within the current tenant.
/// </summary>
public class ListRolesQuery : IRequest<ListRolesResponse>
{
}

public class ListRolesResponse
{
    public required List<ListRolesItem> Items { get; set; }
}

public class ListRolesItem
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required RoleType RoleType { get; set; }
    public string? Description { get; set; }
    public required bool IsBuiltIn { get; set; }
    public required bool IsActive { get; set; }
    public required int UserCount { get; set; }
}
