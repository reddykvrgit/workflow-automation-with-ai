namespace WorkflowAutomation.Domain.Aggregates.Workflows;

using Common;

/// <summary>
/// Workflow instance aggregate root.
/// Represents a single execution of a workflow definition.
/// Tracks state, current task, and execution history.
/// </summary>
public class WorkflowInstance : TenantScopedEntity
{
    /// <summary>
    /// Reference to the workflow definition.
    /// </summary>
    public Guid WorkflowDefinitionId { get; private set; }

    /// <summary>
    /// Workflow name (denormalized from definition).
    /// </summary>
    public string WorkflowName { get; private set; } = null!;

    /// <summary>
    /// User who initiated this instance.
    /// </summary>
    public Guid InitiatedByUserId { get; private set; }

    /// <summary>
    /// Current state of the instance: Running, Completed, Failed, Suspended.
    /// </summary>
    public WorkflowInstanceStatus Status { get; private set; } = WorkflowInstanceStatus.Running;

    /// <summary>
    /// Current step ID being executed.
    /// </summary>
    public string? CurrentStepId { get; private set; }

    /// <summary>
    /// Instance-specific data (form submissions, variables).
    /// </summary>
    public string DataJson { get; private set; } = "{}";

    /// <summary>
    /// When execution started.
    /// </summary>
    public DateTime StartedAt { get; private set; } = DateTime.UtcNow;

    /// <summary>
    /// When execution completed (null if still running).
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Next step in the workflow (computed from definition).
    /// </summary>
    public string? NextStepId { get; private set; }

    /// <summary>
    /// Number of tasks in this instance.
    /// </summary>
    public int TaskCount { get; private set; }

    /// <summary>
    /// Create a new workflow instance.
    /// </summary>
    public static WorkflowInstance Create(
        Guid tenantId,
        Guid workflowDefinitionId,
        string workflowName,
        Guid initiatedByUserId,
        string startStepId)
    {
        return new WorkflowInstance
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            WorkflowDefinitionId = workflowDefinitionId,
            WorkflowName = workflowName,
            InitiatedByUserId = initiatedByUserId,
            Status = WorkflowInstanceStatus.Running,
            CurrentStepId = startStepId,
            NextStepId = startStepId,
            DataJson = "{}",
            TaskCount = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Transition to next step.
    /// </summary>
    public void TransitionToStep(string nextStepId, DateTime timestamp)
    {
        CurrentStepId = nextStepId;
        NextStepId = nextStepId;
        UpdatedAt = timestamp;
    }

    /// <summary>
    /// Complete the workflow instance.
    /// </summary>
    public void Complete(DateTime completedAt)
    {
        Status = WorkflowInstanceStatus.Completed;
        CompletedAt = completedAt;
        UpdatedAt = completedAt;
    }

    /// <summary>
    /// Fail the workflow instance.
    /// </summary>
    public void Fail(string reason, DateTime failedAt)
    {
        Status = WorkflowInstanceStatus.Failed;
        CompletedAt = failedAt;
        UpdatedAt = failedAt;
    }

    /// <summary>
    /// Suspend the workflow instance.
    /// </summary>
    public void Suspend(DateTime suspendedAt)
    {
        Status = WorkflowInstanceStatus.Suspended;
        UpdatedAt = suspendedAt;
    }

    /// <summary>
    /// Cancel the workflow instance.
    /// </summary>
    public void Cancel(DateTime cancelledAt)
    {
        Status = WorkflowInstanceStatus.Cancelled;
        CompletedAt = cancelledAt;
        UpdatedAt = cancelledAt;
    }

    /// <summary>
    /// Update instance data.
    /// </summary>
    public void UpdateData(string dataJson)
    {
        DataJson = dataJson;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Increment task count.
    /// </summary>
    public void AddTask()
    {
        TaskCount++;
    }
}

/// <summary>
/// Workflow instance status enum.
/// </summary>
public enum WorkflowInstanceStatus
{
    Running = 0,
    Completed = 1,
    Failed = 2,
    Suspended = 3,
    Cancelled = 4
}
