namespace WorkflowAutomation.Application.Features.Tasks.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Tasks.Commands;
using WorkflowAutomation.Domain.Aggregates.Workflows;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Reassigns a pending or in-progress task to a different user.
/// </summary>
public class ReassignTaskCommandHandler : IRequestHandler<ReassignTaskCommand, ReassignTaskResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public ReassignTaskCommandHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<ReassignTaskResponse> Handle(
        ReassignTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _context.WorkflowTasks
            .FirstOrDefaultAsync(t => t.Id == request.TaskId, cancellationToken)
            ?? throw new InvalidOperationException("Task not found");

        if (task.Status == WorkflowTaskStatus.Completed || task.Status == WorkflowTaskStatus.Skipped)
            throw new InvalidOperationException("Cannot reassign a completed or skipped task");

        // Verify the new assignee exists in this tenant
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == request.NewAssigneeUserId && u.TenantId == _tenantContext.TenantId, cancellationToken);

        if (!userExists)
            throw new InvalidOperationException("Assignee user not found in this tenant");

        task.AssignedToUserId = request.NewAssigneeUserId;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new ReassignTaskResponse
        {
            TaskId = task.Id,
            AssignedToUserId = request.NewAssigneeUserId
        };
    }
}
