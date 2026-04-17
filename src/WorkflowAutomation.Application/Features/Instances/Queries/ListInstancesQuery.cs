namespace WorkflowAutomation.Application.Features.Instances.Queries;

using MediatR;
using WorkflowAutomation.Domain.Aggregates.Workflows;

/// <summary>
/// Lists workflow instances with pagination and optional status filter.
/// </summary>
public class ListInstancesQuery : IRequest<ListInstancesResponse>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public WorkflowInstanceStatus? Status { get; set; }
}

public class ListInstancesResponse
{
    public required List<ListInstancesItem> Items { get; set; }
    public required int TotalCount { get; set; }
    public required int PageNumber { get; set; }
    public required int PageSize { get; set; }
}

public class ListInstancesItem
{
    public required Guid Id { get; set; }
    public required Guid WorkflowDefinitionId { get; set; }
    public required string WorkflowName { get; set; }
    public required Guid InitiatedByUserId { get; set; }
    public required string Status { get; set; }
    public required string? CurrentStepId { get; set; }
    public required DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
