namespace WorkflowAutomation.Application.Features.Tasks.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Tasks.Commands;
using WorkflowAutomation.Domain.Aggregates.Workflows;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;
using WorkflowAutomation.Infrastructure.WorkflowEngine;

/// <summary>
/// Marks a task complete, then calls WorkflowEngine to advance the workflow instance.
/// </summary>
public class CompleteTaskCommandHandler : IRequestHandler<CompleteTaskCommand, CompleteTaskResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly IWorkflowEngine _workflowEngine;
    private readonly ICurrentUser _currentUser;

    public CompleteTaskCommandHandler(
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

    public async Task<CompleteTaskResponse> Handle(
        CompleteTaskCommand request,
        CancellationToken cancellationToken)
    {
        var task = await _context.WorkflowTasks
            .FirstOrDefaultAsync(t => t.Id == request.TaskId, cancellationToken)
            ?? throw new InvalidOperationException("Task not found");

        if (task.Status == WorkflowTaskStatus.Completed)
            throw new InvalidOperationException("Task is already completed");

        if (task.Status == WorkflowTaskStatus.Skipped)
            throw new InvalidOperationException("Task has been skipped");

        // Complete the task
        task.Complete(_currentUser.UserId, request.Result);

        // Load the workflow instance and advance it
        var instance = await _context.WorkflowInstances
            .FirstOrDefaultAsync(i => i.Id == task.WorkflowInstanceId, cancellationToken)
            ?? throw new InvalidOperationException("Workflow instance not found");

        await _workflowEngine.CompleteStepAsync(instance, task.StepId, request.Result, cancellationToken);

        return new CompleteTaskResponse
        {
            TaskId = task.Id,
            Status = task.Status.ToString(),
            Result = task.Result
        };
    }
}
