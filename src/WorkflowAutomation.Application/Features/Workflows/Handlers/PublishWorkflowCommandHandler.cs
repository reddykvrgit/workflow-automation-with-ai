namespace WorkflowAutomation.Application.Features.Workflows.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Workflows.Commands;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles publishing a workflow definition (Draft -> Published).
/// </summary>
public class PublishWorkflowCommandHandler : IRequestHandler<PublishWorkflowCommand, PublishWorkflowResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public PublishWorkflowCommandHandler(
        AppDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task<PublishWorkflowResponse> Handle(PublishWorkflowCommand request, CancellationToken cancellationToken)
    {
        var workflow = await _context.WorkflowDefinitions
            .FirstOrDefaultAsync(w => w.Id == request.WorkflowId, cancellationToken)
            ?? throw new InvalidOperationException($"Workflow '{request.WorkflowId}' not found");

        workflow.Publish(_currentUser.UserId);

        await _context.SaveChangesAsync(cancellationToken);

        return new PublishWorkflowResponse
        {
            WorkflowId = workflow.Id,
            Status = workflow.Status.ToString(),
            PublishedAt = workflow.UpdatedAt
        };
    }
}
