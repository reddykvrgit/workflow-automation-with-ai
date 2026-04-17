namespace WorkflowAutomation.Application.Features.Teams.Commands;

using MediatR;

/// <summary>
/// Creates a new team within the current tenant.
/// </summary>
public class CreateTeamCommand : IRequest<CreateTeamResponse>
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public Guid? ParentTeamId { get; set; }
    public Guid? TeamLeadId { get; set; }
}

public class CreateTeamResponse
{
    public required Guid TeamId { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
}
