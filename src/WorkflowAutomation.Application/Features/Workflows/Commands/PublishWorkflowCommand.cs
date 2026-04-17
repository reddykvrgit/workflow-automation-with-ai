namespace WorkflowAutomation.Application.Features.Workflows.Commands;

using MediatR;

/// <summary>
/// Publishes a workflow definition, transitioning it from Draft to Published.
/// </summary>
public class PublishWorkflowCommand : IRequest<PublishWorkflowResponse>
{
    public required Guid WorkflowId { get; set; }
}

public class PublishWorkflowResponse
{
    public required Guid WorkflowId { get; set; }
    public required string Status { get; set; }
    public required DateTime PublishedAt { get; set; }
}
