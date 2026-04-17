namespace WorkflowAutomation.Application.Features.Workflows.Commands;

using MediatR;

/// <summary>
/// Creates a new workflow definition in Draft status.
/// </summary>
public class CreateWorkflowCommand : IRequest<CreateWorkflowResponse>
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}

public class CreateWorkflowResponse
{
    public required Guid WorkflowId { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public required string Status { get; set; }
}
