namespace WorkflowAutomation.Domain.Aggregates.Workflows;

using Common;

/// <summary>
/// Task entity representing a user task, system task, or approval task in a workflow instance.
/// </summary>
public class WorkflowTask : TenantScopedEntity
{
    /// <summary>
    /// Workflow instance this task belongs to.
    /// </summary>
    public Guid WorkflowInstanceId { get; set; }

    /// <summary>
    /// Step ID in the workflow definition.
    /// </summary>
    public string StepId { get; set; } = null!;

    /// <summary>
    /// Task type: UserTask, ServiceTask, ApprovalTask.
    /// </summary>
    public string TaskType { get; set; } = null!;

    /// <summary>
    /// Task name/title.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Task description/instructions.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// User assigned to this task (null for group tasks).
    /// </summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>
    /// Role filter for group assignments.
    /// </summary>
    public Guid? AssignedToRoleId { get; set; }

    /// <summary>
    /// Task status: Pending, InProgress, Completed, Skipped.
    /// </summary>
    public WorkflowTaskStatus Status { get; private set; } = WorkflowTaskStatus.Pending;

    /// <summary>
    /// User who completed this task.
    /// </summary>
    public Guid? CompletedByUserId { get; private set; }

    /// <summary>
    /// When the task was completed.
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Task result/decision (e.g., "Approved", "Rejected").
    /// </summary>
    public string? Result { get; private set; }

    /// <summary>
    /// When task was created.
    /// </summary>
    public new DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When task was last updated.
    /// </summary>
    public new DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Due date for task completion.
    /// </summary>
    public DateTime? DueAt { get; set; }

    /// <summary>
    /// Create a new workflow task.
    /// </summary>
    public static WorkflowTask Create(
        Guid tenantId,
        Guid workflowInstanceId,
        string stepId,
        string taskType,
        string name,
        string? description = null,
        Guid? assignedToUserId = null,
        Guid? assignedToRoleId = null,
        DateTime? dueAt = null)
    {
        return new WorkflowTask
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            WorkflowInstanceId = workflowInstanceId,
            StepId = stepId,
            TaskType = taskType,
            Name = name,
            Description = description,
            AssignedToUserId = assignedToUserId,
            AssignedToRoleId = assignedToRoleId,
            Status = WorkflowTaskStatus.Pending,
            DueAt = dueAt,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Mark task as in progress.
    /// </summary>
    public void MarkInProgress(Guid userId)
    {
        Status = WorkflowTaskStatus.InProgress;
        AssignedToUserId = userId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Complete the task.
    /// </summary>
    public void Complete(Guid completedByUserId, string? result = null)
    {
        Status = WorkflowTaskStatus.Completed;
        CompletedByUserId = completedByUserId;
        Result = result;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Skip the task.
    /// </summary>
    public void Skip()
    {
        Status = WorkflowTaskStatus.Skipped;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Workflow task status enum.
/// </summary>
public enum WorkflowTaskStatus
{
    Pending = 0,      // Waiting to be started
    InProgress = 1,   // Currently being worked on
    Completed = 2,    // Task finished
    Skipped = 3       // Task skipped/bypassed
}
