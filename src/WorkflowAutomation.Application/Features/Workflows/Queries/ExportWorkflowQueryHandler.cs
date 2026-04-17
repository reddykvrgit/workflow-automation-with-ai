namespace WorkflowAutomation.Application.Features.Workflows.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles exporting a workflow definition as a full JSON representation.
/// </summary>
public class ExportWorkflowQueryHandler : IRequestHandler<ExportWorkflowQuery, ExportWorkflowResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public ExportWorkflowQueryHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<ExportWorkflowResponse> Handle(ExportWorkflowQuery request, CancellationToken cancellationToken)
    {
        var workflow = await _context.WorkflowDefinitions
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == request.WorkflowId, cancellationToken)
            ?? throw new InvalidOperationException($"Workflow '{request.WorkflowId}' not found");

        return new ExportWorkflowResponse
        {
            Name = workflow.Name,
            Slug = workflow.Slug,
            Version = workflow.Version,
            Description = workflow.Description,
            StepsJson = workflow.StepsJson,
            StartStepId = workflow.StartStepId,
            Status = workflow.Status.ToString(),
            ExportedAt = DateTime.UtcNow
        };
    }
}
