namespace WorkflowAutomation.Domain.Aggregates.Users;

using Common;

/// <summary>
/// User-Role junction entity. Represents the assignment of a role to a user.
/// </summary>
public class UserRole : BaseEntity
{
    /// <summary>
    /// User ID (foreign key).
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Role ID (foreign key).
    /// </summary>
    public Guid RoleId { get; set; }

    /// <summary>
    /// Whether this assignment is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When the role was assigned (for audit purposes).
    /// </summary>
    public new DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the assignment was last modified.
    /// </summary>
    public new DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Create a new user-role assignment.
    /// </summary>
    public static UserRole Create(Guid userId, Guid roleId)
    {
        return new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Deactivate the role assignment.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivate the role assignment.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
