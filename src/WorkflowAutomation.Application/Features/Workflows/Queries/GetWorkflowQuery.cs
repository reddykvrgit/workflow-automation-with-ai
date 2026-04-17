namespace WorkflowAutomation.Application.Features.Workflows.Queries;

using MediatR;

/// <summary>
/// Retrieves a single workflow definition by ID, including steps JSON.
/// </summary>
public class GetWorkflowQuery : IRequest<GetWorkflowResponse>
{
    public required Guid WorkflowId { get; set; }
}

public class GetWorkflowResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public required int Version { get; set; }
    public string? Description { get; set; }
    public required string StepsJson { get; set; }
    public string? StartStepId { get; set; }
    public required string Status { get; set; }
    public required bool CanCreateInstances { get; set; }
    public required Guid CreatedByUserId { get; set; }
    public Guid? LastModifiedByUserId { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
}
