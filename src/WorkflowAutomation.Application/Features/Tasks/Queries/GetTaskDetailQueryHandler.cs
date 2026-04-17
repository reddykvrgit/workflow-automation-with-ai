namespace WorkflowAutomation.Application.Features.Tasks.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles retrieval of a single task with full details.
/// </summary>
public class GetTaskDetailQueryHandler : IRequestHandler<GetTaskDetailQuery, GetTaskDetailResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public GetTaskDetailQueryHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<GetTaskDetailResponse> Handle(
        GetTaskDetailQuery request,
        CancellationToken cancellationToken)
    {
        var task = await _context.WorkflowTasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TaskId, cancellationToken)
            ?? throw new InvalidOperationException("Task not found");

        return new GetTaskDetailResponse
        {
            Id = task.Id,
            WorkflowInstanceId = task.WorkflowInstanceId,
            StepId = task.StepId,
            TaskType = task.TaskType,
            Name = task.Name,
            Description = task.Description,
            AssignedToUserId = task.AssignedToUserId,
            AssignedToRoleId = task.AssignedToRoleId,
            Status = task.Status.ToString(),
            CompletedByUserId = task.CompletedByUserId,
            CompletedAt = task.CompletedAt,
            Result = task.Result,
            DueAt = task.DueAt,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}
