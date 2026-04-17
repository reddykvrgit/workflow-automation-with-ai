namespace WorkflowAutomation.Domain.Aggregates.Workflows;

using Common;
using System.Text.Json;
using Enums;

/// <summary>
/// Workflow step definition stored as JSONB for schema flexibility.
/// Supports different step types: UserTask, ServiceTask, Gateway, etc.
/// </summary>
public class WorkflowStep
{
    public string StepId { get; set; } = null!;
    public string Type { get; set; } = null!; // "UserTask", "ServiceTask", "Gateway", etc.
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public JsonElement Metadata { get; set; }
    public List<string> NextSteps { get; set; } = new();

    // For user tasks
    public string? AssignedRole { get; set; }
    public string? ApprovalRequired { get; set; }
}

/// <summary>
/// Workflow definition aggregate root.
/// Represents a published workflow template that users can instantiate.
/// </summary>
public class WorkflowDefinition : TenantScopedEntity
{
    /// <summary>
    /// Workflow name.
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// URL-friendly slug.
    /// </summary>
    public string Slug { get; private set; } = null!;

    /// <summary>
    /// Version number (1, 2, 3...).
    /// </summary>
    public int Version { get; private set; } = 1;

    /// <summary>
    /// Workflow description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// JSONB array of workflow steps.
    /// </summary>
    public string StepsJson { get; private set; } = "[]";

    /// <summary>
    /// Workflow status: Draft, Published, Archived.
    /// </summary>
    public WorkflowStatus Status { get; private set; } = WorkflowStatus.Draft;

    /// <summary>
    /// User ID who created this workflow.
    /// </summary>
    public Guid CreatedByUserId { get; private set; }

    /// <summary>
    /// User ID who last modified this workflow.
    /// </summary>
    public Guid? LastModifiedByUserId { get; private set; }

    /// <summary>
    /// Start step ID (entry point for instances).
    /// </summary>
    public string? StartStepId { get; private set; }

    /// <summary>
    /// Whether new instances can be created from this definition.
    /// </summary>
    public bool CanCreateInstances { get; private set; }

    /// <summary>
    /// Create a new workflow definition.
    /// </summary>
    public static WorkflowDefinition Create(
        Guid tenantId,
        string name,
        string slug,
        string? description,
        Guid createdByUserId)
    {
        return new WorkflowDefinition
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            Slug = slug.ToLowerInvariant(),
            Version = 1,
            Description = description,
            StepsJson = "[]",
            Status = WorkflowStatus.Draft,
            CreatedByUserId = createdByUserId,
            LastModifiedByUserId = createdByUserId,
            CanCreateInstances = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Add or update a workflow step.
    /// </summary>
    public void UpdateSteps(string stepsJson, string startStepId, Guid modifiedByUserId)
    {
        StepsJson = stepsJson;
        StartStepId = startStepId;
        LastModifiedByUserId = modifiedByUserId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Publish workflow (make it available for instances).
    /// </summary>
    public void Publish(Guid publishedByUserId)
    {
        if (string.IsNullOrEmpty(StartStepId))
            throw new InvalidOperationException("Cannot publish workflow without a start step");

        if (Status == WorkflowStatus.Published)
            throw new InvalidOperationException("Workflow is already published");

        Status = WorkflowStatus.Published;
        CanCreateInstances = true;
        LastModifiedByUserId = publishedByUserId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Create a new version (increments version, resets to Draft).
    /// </summary>
    public WorkflowDefinition CreateNewVersion(Guid createdByUserId)
    {
        return new WorkflowDefinition
        {
            Id = Guid.NewGuid(),
            TenantId = TenantId,
            Name = Name,
            Slug = Slug,
            Version = Version + 1,
            Description = Description,
            StepsJson = StepsJson,
            Status = WorkflowStatus.Draft,
            CreatedByUserId = createdByUserId,
            LastModifiedByUserId = createdByUserId,
            StartStepId = StartStepId,
            CanCreateInstances = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Archive workflow.
    /// </summary>
    public void Archive(Guid archivedByUserId)
    {
        Status = WorkflowStatus.Archived;
        CanCreateInstances = false;
        LastModifiedByUserId = archivedByUserId;
        UpdatedAt = DateTime.UtcNow;
    }
}

/// <summary>
/// Workflow status enum.
/// </summary>
public enum WorkflowStatus
{
    Draft = 0,       // Being edited
    Published = 1,   // Available for instances
    Archived = 2     // No longer used
}
