namespace WorkflowAutomation.Application.Features.Tasks.Commands;

using MediatR;

/// <summary>
/// Reassigns a workflow task to a different user.
/// </summary>
public class ReassignTaskCommand : IRequest<ReassignTaskResponse>
{
    public required Guid TaskId { get; set; }
    public required Guid NewAssigneeUserId { get; set; }
}

public class ReassignTaskResponse
{
    public required Guid TaskId { get; set; }
    public required Guid AssignedToUserId { get; set; }
}
