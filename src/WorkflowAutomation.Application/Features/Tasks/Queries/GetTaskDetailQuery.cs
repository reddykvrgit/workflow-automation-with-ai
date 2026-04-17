namespace WorkflowAutomation.Application.Features.Tasks.Queries;

using MediatR;

/// <summary>
/// Retrieves detailed information about a single workflow task.
/// </summary>
public class GetTaskDetailQuery : IRequest<GetTaskDetailResponse>
{
    public required Guid TaskId { get; set; }
}

public class GetTaskDetailResponse
{
    public required Guid Id { get; set; }
    public required Guid WorkflowInstanceId { get; set; }
    public required string StepId { get; set; }
    public required string TaskType { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public Guid? AssignedToRoleId { get; set; }
    public required string Status { get; set; }
    public Guid? CompletedByUserId { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Result { get; set; }
    public DateTime? DueAt { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
}
