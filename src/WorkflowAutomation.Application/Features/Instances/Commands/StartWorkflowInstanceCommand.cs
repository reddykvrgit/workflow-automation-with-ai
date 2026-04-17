namespace WorkflowAutomation.Application.Features.Instances.Commands;

using MediatR;

/// <summary>
/// Starts a new workflow instance from a published workflow definition.
/// </summary>
public class StartWorkflowInstanceCommand : IRequest<StartWorkflowInstanceResponse>
{
    public required Guid WorkflowDefinitionId { get; set; }
    public string? DataJson { get; set; }
}

public class StartWorkflowInstanceResponse
{
    public required Guid InstanceId { get; set; }
    public required string WorkflowName { get; set; }
    public required string Status { get; set; }
    public required string? CurrentStepId { get; set; }
}
