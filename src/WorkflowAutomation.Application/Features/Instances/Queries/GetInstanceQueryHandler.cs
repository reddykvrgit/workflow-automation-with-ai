namespace WorkflowAutomation.Application.Features.Instances.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles retrieval of a single workflow instance with its tasks.
/// </summary>
public class GetInstanceQueryHandler : IRequestHandler<GetInstanceQuery, GetInstanceResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public GetInstanceQueryHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<GetInstanceResponse> Handle(
        GetInstanceQuery request,
        CancellationToken cancellationToken)
    {
        var instance = await _context.WorkflowInstances
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == request.InstanceId, cancellationToken)
            ?? throw new InvalidOperationException("Workflow instance not found");

        var tasks = await _context.WorkflowTasks
            .AsNoTracking()
            .Where(t => t.WorkflowInstanceId == instance.Id)
            .OrderBy(t => t.CreatedAt)
            .Select(t => new InstanceTaskItem
            {
                Id = t.Id,
                StepId = t.StepId,
                TaskType = t.TaskType,
                Name = t.Name,
                Status = t.Status.ToString(),
                AssignedToUserId = t.AssignedToUserId,
                Result = t.Result,
                CompletedAt = t.CompletedAt
            })
            .ToListAsync(cancellationToken);

        return new GetInstanceResponse
        {
            Id = instance.Id,
            WorkflowDefinitionId = instance.WorkflowDefinitionId,
            WorkflowName = instance.WorkflowName,
            InitiatedByUserId = instance.InitiatedByUserId,
            Status = instance.Status.ToString(),
            CurrentStepId = instance.CurrentStepId,
            NextStepId = instance.NextStepId,
            DataJson = instance.DataJson,
            StartedAt = instance.StartedAt,
            CompletedAt = instance.CompletedAt,
            TaskCount = instance.TaskCount,
            Tasks = tasks
        };
    }
}
