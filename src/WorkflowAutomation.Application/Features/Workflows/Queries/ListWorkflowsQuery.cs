namespace WorkflowAutomation.Application.Features.Workflows.Queries;

using MediatR;
using WorkflowAutomation.Domain.Aggregates.Workflows;

/// <summary>
/// Lists workflow definitions within the current tenant with pagination and optional status filter.
/// </summary>
public class ListWorkflowsQuery : IRequest<ListWorkflowsResponse>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public WorkflowStatus? Status { get; set; }
}

public class ListWorkflowsResponse
{
    public required List<ListWorkflowsItem> Items { get; set; }
    public required int TotalCount { get; set; }
    public required int PageNumber { get; set; }
    public required int PageSize { get; set; }
}

public class ListWorkflowsItem
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public required int Version { get; set; }
    public string? Description { get; set; }
    public required string Status { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
}
