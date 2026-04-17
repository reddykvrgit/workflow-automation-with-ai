namespace WorkflowAutomation.Domain.Aggregates.Users;

using Common;

/// <summary>
/// User-Team junction entity. Represents membership of a user in a team.
/// </summary>
public class UserTeam : BaseEntity
{
    /// <summary>
    /// User ID (foreign key).
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Team ID (foreign key).
    /// </summary>
    public Guid TeamId { get; set; }

    /// <summary>
    /// Role within this specific team (if different from user's global role).
    /// </summary>
    public Guid? TeamRoleId { get; set; }

    /// <summary>
    /// Whether user is still a member of this team.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When user was added to team.
    /// </summary>
    public new DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When membership was last modified.
    /// </summary>
    public new DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Create a new user-team membership.
    /// </summary>
    public static UserTeam Create(Guid userId, Guid teamId, Guid? teamRoleId = null)
    {
        return new UserTeam
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TeamId = teamId,
            TeamRoleId = teamRoleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Remove user from team.
    /// </summary>
    public void Remove()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
