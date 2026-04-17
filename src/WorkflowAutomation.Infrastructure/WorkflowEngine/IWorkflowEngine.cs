namespace WorkflowAutomation.Infrastructure.WorkflowEngine;

using WorkflowAutomation.Domain.Aggregates.Workflows;

/// <summary>
/// Core workflow engine interface for managing workflow execution.
/// </summary>
public interface IWorkflowEngine
{
    /// <summary>
    /// Start a new workflow instance from a published definition.
    /// Creates the instance, activates the first step, and creates the first task.
    /// </summary>
    Task<WorkflowInstance> StartWorkflowAsync(
        WorkflowDefinition definition,
        Guid initiatedByUserId,
        string? dataJson,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Complete a step in the workflow and advance to the next step(s).
    /// Marks the current step done, evaluates the next steps, and activates them.
    /// </summary>
    Task CompleteStepAsync(
        WorkflowInstance instance,
        string stepId,
        string? result,
        CancellationToken cancellationToken = default);
}
