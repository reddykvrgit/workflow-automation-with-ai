namespace WorkflowAutomation.Application.Features.Instances.Queries;

using MediatR;

/// <summary>
/// Retrieves a single workflow instance by ID, including current step info.
/// </summary>
public class GetInstanceQuery : IRequest<GetInstanceResponse>
{
    public required Guid InstanceId { get; set; }
}

public class GetInstanceResponse
{
    public required Guid Id { get; set; }
    public required Guid WorkflowDefinitionId { get; set; }
    public required string WorkflowName { get; set; }
    public required Guid InitiatedByUserId { get; set; }
    public required string Status { get; set; }
    public required string? CurrentStepId { get; set; }
    public required string? NextStepId { get; set; }
    public required string DataJson { get; set; }
    public required DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public required int TaskCount { get; set; }
    public List<InstanceTaskItem> Tasks { get; set; } = new();
}

public class InstanceTaskItem
{
    public required Guid Id { get; set; }
    public required string StepId { get; set; }
    public required string TaskType { get; set; }
    public required string Name { get; set; }
    public required string Status { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string? Result { get; set; }
    public DateTime? CompletedAt { get; set; }
}
