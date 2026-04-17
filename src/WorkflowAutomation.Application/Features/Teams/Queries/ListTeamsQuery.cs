namespace WorkflowAutomation.Application.Features.Teams.Queries;

using MediatR;

/// <summary>
/// Lists all teams within the current tenant.
/// </summary>
public class ListTeamsQuery : IRequest<ListTeamsResponse>
{
}

public class ListTeamsResponse
{
    public required List<ListTeamsItem> Items { get; set; }
}

public class ListTeamsItem
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public string? Description { get; set; }
    public Guid? ParentTeamId { get; set; }
    public Guid? TeamLeadId { get; set; }
    public required int MemberCount { get; set; }
    public required bool IsActive { get; set; }
}
