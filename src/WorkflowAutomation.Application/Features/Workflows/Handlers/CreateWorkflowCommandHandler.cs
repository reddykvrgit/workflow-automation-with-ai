namespace WorkflowAutomation.Application.Features.Workflows.Handlers;

using MediatR;
using WorkflowAutomation.Application.Features.Workflows.Commands;
using WorkflowAutomation.Domain.Aggregates.Workflows;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles creating a new workflow definition in Draft status.
/// </summary>
public class CreateWorkflowCommandHandler : IRequestHandler<CreateWorkflowCommand, CreateWorkflowResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public CreateWorkflowCommandHandler(
        AppDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task<CreateWorkflowResponse> Handle(CreateWorkflowCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;
        var userId = _currentUser.UserId;

        // Generate a URL-friendly slug from the name
        var slug = request.Name
            .ToLowerInvariant()
            .Replace(" ", "-", StringComparison.Ordinal)
            .Replace("_", "-", StringComparison.Ordinal);

        var workflow = WorkflowDefinition.Create(
            tenantId,
            request.Name,
            slug,
            request.Description,
            userId);

        _context.WorkflowDefinitions.Add(workflow);
        await _context.SaveChangesAsync(cancellationToken);

        return new CreateWorkflowResponse
        {
            WorkflowId = workflow.Id,
            Name = workflow.Name,
            Slug = workflow.Slug,
            Status = workflow.Status.ToString()
        };
    }
}
