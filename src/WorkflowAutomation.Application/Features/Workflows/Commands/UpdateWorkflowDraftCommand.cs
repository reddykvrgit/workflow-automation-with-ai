namespace WorkflowAutomation.Application.Features.Workflows.Commands;

using MediatR;

/// <summary>
/// Updates a workflow definition that is in Draft status.
/// </summary>
public class UpdateWorkflowDraftCommand : IRequest<UpdateWorkflowDraftResponse>
{
    public required Guid WorkflowId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? StepsJson { get; set; }
    public string? StartStepId { get; set; }
}

public class UpdateWorkflowDraftResponse
{
    public required Guid WorkflowId { get; set; }
    public required string Name { get; set; }
    public required string Status { get; set; }
    public required DateTime UpdatedAt { get; set; }
}
