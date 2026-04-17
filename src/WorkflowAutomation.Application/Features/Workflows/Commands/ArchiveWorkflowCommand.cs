namespace WorkflowAutomation.Application.Features.Workflows.Commands;

using MediatR;

/// <summary>
/// Archives a workflow definition, preventing new instances from being created.
/// </summary>
public class ArchiveWorkflowCommand : IRequest<ArchiveWorkflowResponse>
{
    public required Guid WorkflowId { get; set; }
}

public class ArchiveWorkflowResponse
{
    public required Guid WorkflowId { get; set; }
    public required string Status { get; set; }
    public required DateTime ArchivedAt { get; set; }
}
