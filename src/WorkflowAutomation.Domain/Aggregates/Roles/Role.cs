namespace WorkflowAutomation.Domain.Aggregates.Roles;

using Common;
using Enums;

/// <summary>
/// Role aggregate root. Defines a role within a tenant with specific permissions.
/// </summary>
public class Role : TenantScopedEntity
{
    /// <summary>
    /// Role name (e.g., "Admin", "Editor", "Viewer").
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Role type for quick identification.
    /// </summary>
    public RoleType RoleType { get; private set; }

    /// <summary>
    /// Description of the role and its purpose.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Bitmask of permissions granted by this role.
    /// </summary>
    public Permission Permissions { get; private set; }

    /// <summary>
    /// Whether this role is built-in (cannot be deleted).
    /// </summary>
    public bool IsBuiltIn { get; private set; }

    /// <summary>
    /// Whether this role is currently active/usable.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Number of users assigned to this role.
    /// </summary>
    public int UserCount { get; private set; }

    /// <summary>
    /// Create a custom role.
    /// </summary>
    public static Role CreateCustom(
        Guid tenantId,
        string name,
        string? description,
        Permission permissions)
    {
        return new Role
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            RoleType = RoleType.TaskExecutor, // Default; can be overridden
            Description = description,
            Permissions = permissions,
            IsBuiltIn = false,
            IsActive = true,
            UserCount = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Create a built-in role from predefined type.
    /// </summary>
    public static Role CreateBuiltIn(Guid tenantId, RoleType roleType)
    {
        var name = roleType switch
        {
            RoleType.TenantAdmin => "Tenant Administrator",
            RoleType.WorkflowEditor => "Workflow Editor",
            RoleType.TaskExecutor => "Task Executor",
            RoleType.Approver => "Approver",
            _ => "Unknown"
        };

        var description = roleType switch
        {
            RoleType.TenantAdmin => "Full system access",
            RoleType.WorkflowEditor => "Create and manage workflows",
            RoleType.TaskExecutor => "Complete assigned tasks",
            RoleType.Approver => "Approve pending tasks",
            _ => null
        };

        return new Role
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            RoleType = roleType,
            Description = description,
            Permissions = PermissionSets.GetPermissionsForRole(roleType),
            IsBuiltIn = true,
            IsActive = true,
            UserCount = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Update role permissions.
    /// </summary>
    public void UpdatePermissions(Permission permissions)
    {
        if (IsBuiltIn)
            throw new InvalidOperationException("Cannot modify built-in roles");

        Permissions = permissions;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivate role (users keep role but permissions effectively 0).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivate role.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Increment user count when member assigned this role.
    /// </summary>
    public void AddUser()
    {
        UserCount++;
    }

    /// <summary>
    /// Decrement user count when member unassigned this role.
    /// </summary>
    public void RemoveUser()
    {
        if (UserCount > 0)
            UserCount--;
    }

    /// <summary>
    /// Check if role has specific permission.
    /// </summary>
    public bool HasPermission(Permission permission)
    {
        return (Permissions & permission) == permission;
    }
}
