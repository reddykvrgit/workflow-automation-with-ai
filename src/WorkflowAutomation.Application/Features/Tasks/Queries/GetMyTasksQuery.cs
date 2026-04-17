namespace WorkflowAutomation.Application.Features.Tasks.Queries;

using MediatR;

/// <summary>
/// Retrieves tasks assigned to the current user.
/// </summary>
public class GetMyTasksQuery : IRequest<GetMyTasksResponse>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class GetMyTasksResponse
{
    public required List<MyTaskItem> Items { get; set; }
    public required int TotalCount { get; set; }
    public required int PageNumber { get; set; }
    public required int PageSize { get; set; }
}

public class MyTaskItem
{
    public required Guid Id { get; set; }
    public required Guid WorkflowInstanceId { get; set; }
    public required string StepId { get; set; }
    public required string TaskType { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Status { get; set; }
    public DateTime? DueAt { get; set; }
    public required DateTime CreatedAt { get; set; }
}
