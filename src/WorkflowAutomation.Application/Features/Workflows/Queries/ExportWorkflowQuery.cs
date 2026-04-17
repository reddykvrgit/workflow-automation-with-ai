namespace WorkflowAutomation.Application.Features.Workflows.Queries;

using MediatR;

/// <summary>
/// Exports a workflow definition as a full JSON representation for import/export.
/// </summary>
public class ExportWorkflowQuery : IRequest<ExportWorkflowResponse>
{
    public required Guid WorkflowId { get; set; }
}

public class ExportWorkflowResponse
{
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public required int Version { get; set; }
    public string? Description { get; set; }
    public required string StepsJson { get; set; }
    public string? StartStepId { get; set; }
    public required string Status { get; set; }
    public required DateTime ExportedAt { get; set; }
}
