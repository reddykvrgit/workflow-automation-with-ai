namespace WorkflowAutomation.Application.Features.Instances.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Instances.Commands;
using WorkflowAutomation.Domain.Aggregates.Workflows;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Cancels a running workflow instance.
/// </summary>
public class CancelInstanceCommandHandler
    : IRequestHandler<CancelInstanceCommand, CancelInstanceResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public CancelInstanceCommandHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<CancelInstanceResponse> Handle(
        CancelInstanceCommand request,
        CancellationToken cancellationToken)
    {
        var instance = await _context.WorkflowInstances
            .FirstOrDefaultAsync(i => i.Id == request.InstanceId, cancellationToken)
            ?? throw new InvalidOperationException("Workflow instance not found");

        if (instance.Status != WorkflowInstanceStatus.Running)
            throw new InvalidOperationException("Only running instances can be cancelled");

        instance.Cancel(DateTime.UtcNow);

        await _context.SaveChangesAsync(cancellationToken);

        return new CancelInstanceResponse
        {
            InstanceId = instance.Id,
            Status = instance.Status.ToString()
        };
    }
}
