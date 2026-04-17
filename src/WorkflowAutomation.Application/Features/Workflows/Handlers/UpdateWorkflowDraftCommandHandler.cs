namespace WorkflowAutomation.Application.Features.Workflows.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Workflows.Commands;
using WorkflowAutomation.Domain.Aggregates.Workflows;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles updating a workflow definition. Only Draft workflows can be edited.
/// </summary>
public class UpdateWorkflowDraftCommandHandler : IRequestHandler<UpdateWorkflowDraftCommand, UpdateWorkflowDraftResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public UpdateWorkflowDraftCommandHandler(
        AppDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task<UpdateWorkflowDraftResponse> Handle(UpdateWorkflowDraftCommand request, CancellationToken cancellationToken)
    {
        var workflow = await _context.WorkflowDefinitions
            .FirstOrDefaultAsync(w => w.Id == request.WorkflowId, cancellationToken)
            ?? throw new InvalidOperationException($"Workflow '{request.WorkflowId}' not found");

        if (workflow.Status != WorkflowStatus.Draft)
            throw new InvalidOperationException("Only Draft workflows can be edited");

        var userId = _currentUser.UserId;

        if (request.StepsJson != null)
        {
            workflow.UpdateSteps(
                request.StepsJson,
                request.StartStepId ?? workflow.StartStepId ?? string.Empty,
                userId);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new UpdateWorkflowDraftResponse
        {
            WorkflowId = workflow.Id,
            Name = workflow.Name,
            Status = workflow.Status.ToString(),
            UpdatedAt = workflow.UpdatedAt
        };
    }
}
