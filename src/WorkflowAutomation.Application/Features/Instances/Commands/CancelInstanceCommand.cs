namespace WorkflowAutomation.Application.Features.Instances.Commands;

using MediatR;

/// <summary>
/// Cancels a running workflow instance.
/// </summary>
public class CancelInstanceCommand : IRequest<CancelInstanceResponse>
{
    public required Guid InstanceId { get; set; }
}

public class CancelInstanceResponse
{
    public required Guid InstanceId { get; set; }
    public required string Status { get; set; }
}
