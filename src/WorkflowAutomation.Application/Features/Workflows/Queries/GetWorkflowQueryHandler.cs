namespace WorkflowAutomation.Application.Features.Workflows.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles retrieving a single workflow definition by ID.
/// </summary>
public class GetWorkflowQueryHandler : IRequestHandler<GetWorkflowQuery, GetWorkflowResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public GetWorkflowQueryHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<GetWorkflowResponse> Handle(GetWorkflowQuery request, CancellationToken cancellationToken)
    {
        var workflow = await _context.WorkflowDefinitions
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == request.WorkflowId, cancellationToken)
            ?? throw new InvalidOperationException($"Workflow '{request.WorkflowId}' not found");

        return new GetWorkflowResponse
        {
            Id = workflow.Id,
            Name = workflow.Name,
            Slug = workflow.Slug,
            Version = workflow.Version,
            Description = workflow.Description,
            StepsJson = workflow.StepsJson,
            StartStepId = workflow.StartStepId,
            Status = workflow.Status.ToString(),
            CanCreateInstances = workflow.CanCreateInstances,
            CreatedByUserId = workflow.CreatedByUserId,
            LastModifiedByUserId = workflow.LastModifiedByUserId,
            CreatedAt = workflow.CreatedAt,
            UpdatedAt = workflow.UpdatedAt
        };
    }
}
