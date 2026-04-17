namespace WorkflowAutomation.Application.Features.Tasks.Commands;

using MediatR;

/// <summary>
/// Completes a workflow task with a result (e.g. "approved"/"rejected").
/// </summary>
public class CompleteTaskCommand : IRequest<CompleteTaskResponse>
{
    public required Guid TaskId { get; set; }
    public required string Result { get; set; }
    public string? FormData { get; set; }
}

public class CompleteTaskResponse
{
    public required Guid TaskId { get; set; }
    public required string Status { get; set; }
    public required string? Result { get; set; }
}
