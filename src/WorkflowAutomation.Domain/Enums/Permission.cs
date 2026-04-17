namespace WorkflowAutomation.Domain.Enums;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Fine-grained permissions system. Maps to RoleType through role policies.
/// </summary>
[Flags]
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix")]
public enum Permission : long
{
    // Workflow permissions
    WorkflowCreate = 1 << 0,
    WorkflowRead = 1 << 1,
    WorkflowUpdate = 1 << 2,
    WorkflowDelete = 1 << 3,
    WorkflowPublish = 1 << 4,

    // Task permissions
    TaskRead = 1 << 5,
    TaskComplete = 1 << 6,
    TaskAssign = 1 << 7,
    TaskApprove = 1 << 8,

    // User & Team permissions
    UserCreate = 1 << 9,
    UserRead = 1 << 10,
    UserUpdate = 1 << 11,
    UserDelete = 1 << 12,
    TeamCreate = 1 << 13,
    TeamRead = 1 << 14,
    TeamUpdate = 1 << 15,
    TeamDelete = 1 << 16,

    // Settings & Audit permissions
    SettingsRead = 1 << 17,
    SettingsUpdate = 1 << 18,
    AuditLogRead = 1 << 19
}

/// <summary>
/// Predefined permission sets for common roles.
/// </summary>
public static class PermissionSets
{
    public static readonly Permission AdminPermissions = 
        Permission.WorkflowCreate | Permission.WorkflowRead | Permission.WorkflowUpdate | 
        Permission.WorkflowDelete | Permission.WorkflowPublish |
        Permission.TaskRead | Permission.TaskComplete | Permission.TaskAssign | 
        Permission.TaskApprove |
        Permission.UserCreate | Permission.UserRead | Permission.UserUpdate | 
        Permission.UserDelete |
        Permission.TeamCreate | Permission.TeamRead | Permission.TeamUpdate | 
        Permission.TeamDelete |
        Permission.SettingsRead | Permission.SettingsUpdate | Permission.AuditLogRead;

    public static readonly Permission EditorPermissions =
        Permission.WorkflowCreate | Permission.WorkflowRead | Permission.WorkflowUpdate | 
        Permission.WorkflowPublish |
        Permission.TaskRead | Permission.TaskComplete | Permission.TaskAssign |
        Permission.UserRead | Permission.TeamRead | Permission.AuditLogRead;

    public static readonly Permission ExecutorPermissions =
        Permission.WorkflowRead | Permission.TaskRead | Permission.TaskComplete;

    public static readonly Permission ApproverPermissions =
        Permission.WorkflowRead | Permission.TaskRead | Permission.TaskApprove | 
        Permission.AuditLogRead;

    public static Permission GetPermissionsForRole(RoleType role) => role switch
    {
        RoleType.TenantAdmin => AdminPermissions,
        RoleType.WorkflowEditor => EditorPermissions,
        RoleType.TaskExecutor => ExecutorPermissions,
        RoleType.Approver => ApproverPermissions,
        _ => 0
    };
}
