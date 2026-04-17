namespace WorkflowAutomation.Application.Features.Instances.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Instances.Commands;
using WorkflowAutomation.Domain.Aggregates.Workflows;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;
using WorkflowAutomation.Infrastructure.WorkflowEngine;

/// <summary>
/// Validates that the workflow is Published, then delegates to WorkflowEngine to start it.
/// </summary>
public class StartWorkflowInstanceCommandHandler
    : IRequestHandler<StartWorkflowInstanceCommand, StartWorkflowInstanceResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly IWorkflowEngine _workflowEngine;
    private readonly ICurrentUser _currentUser;

    public StartWorkflowInstanceCommandHandler(
        AppDbContext context,
        ITenantContext tenantContext,
        IWorkflowEngine workflowEngine,
        ICurrentUser currentUser)
    {
        _context = context;
        _tenantContext = tenantContext;
        _workflowEngine = workflowEngine;
        _currentUser = currentUser;
    }

    public async Task<StartWorkflowInstanceResponse> Handle(
        StartWorkflowInstanceCommand request,
        CancellationToken cancellationToken)
    {
        var definition = await _context.WorkflowDefinitions
            .FirstOrDefaultAsync(d => d.Id == request.WorkflowDefinitionId, cancellationToken)
            ?? throw new InvalidOperationException("Workflow definition not found");

        if (definition.Status != WorkflowStatus.Published)
            throw new InvalidOperationException("Workflow definition is not published");

        if (!definition.CanCreateInstances)
            throw new InvalidOperationException("Workflow definition does not allow creating instances");

        var instance = await _workflowEngine.StartWorkflowAsync(
            definition,
            _currentUser.UserId,
            request.DataJson,
            cancellationToken);

        return new StartWorkflowInstanceResponse
        {
            InstanceId = instance.Id,
            WorkflowName = instance.WorkflowName,
            Status = instance.Status.ToString(),
            CurrentStepId = instance.CurrentStepId
        };
    }
}
