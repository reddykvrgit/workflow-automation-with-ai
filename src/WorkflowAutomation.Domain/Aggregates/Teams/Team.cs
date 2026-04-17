namespace WorkflowAutomation.Domain.Aggregates.Teams;

using Common;

/// <summary>
/// Team aggregate root. Represents a group of users within a tenant.
/// Enables hierarchical organization and team-level settings.
/// </summary>
public class Team : TenantScopedEntity
{
    /// <summary>
    /// Team name.
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// URL-friendly slug for the team.
    /// </summary>
    public string Slug { get; private set; } = null!;

    /// <summary>
    /// Team description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Parent team for hierarchical organization, null if root team.
    /// </summary>
    public Guid? ParentTeamId { get; private set; }

    /// <summary>
    /// Team lead's user ID (optional).
    /// </summary>
    public Guid? TeamLeadId { get; private set; }

    /// <summary>
    /// Number of members in team.
    /// </summary>
    public int MemberCount { get; private set; }

    /// <summary>
    /// Whether team is active.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Create a new team.
    /// </summary>
    public static Team Create(
        Guid tenantId,
        string name,
        string slug,
        string? description = null,
        Guid? parentTeamId = null,
        Guid? teamLeadId = null)
    {
        return new Team
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            Slug = slug.ToLowerInvariant(),
            Description = description,
            ParentTeamId = parentTeamId,
            TeamLeadId = teamLeadId,
            MemberCount = 0,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Update team details.
    /// </summary>
    public void Update(string name, string slug, string? description = null, Guid? teamLeadId = null)
    {
        Name = name;
        Slug = slug.ToLowerInvariant();
        Description = description;
        TeamLeadId = teamLeadId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Assign team lead.
    /// </summary>
    public void AssignTeamLead(Guid userId)
    {
        TeamLeadId = userId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Add member to team.
    /// </summary>
    public void AddMember()
    {
        MemberCount++;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Remove member from team.
    /// </summary>
    public void RemoveMember()
    {
        if (MemberCount > 0)
        {
            MemberCount--;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Deactivate team.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivate team.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
