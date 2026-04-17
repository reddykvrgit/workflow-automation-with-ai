namespace WorkflowAutomation.Domain.Enums;

/// <summary>
/// Predefined roles in the workflow automation system.
/// </summary>
public enum RoleType
{
    /// <summary>
    /// Full access to all features (workflows, users, settings, audit logs).
    /// </summary>
    TenantAdmin = 0,

    /// <summary>
    /// Can create and manage workflows, view tasks.
    /// </summary>
    WorkflowEditor = 1,

    /// <summary>
    /// Can only view workflows and complete assigned tasks.
    /// </summary>
    TaskExecutor = 2,

    /// <summary>
    /// Can approve tasks and view audit logs.
    /// </summary>
    Approver = 3
}
