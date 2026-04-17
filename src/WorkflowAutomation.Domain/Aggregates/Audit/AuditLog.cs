using System;
using WorkflowAutomation.Domain.Common;

namespace WorkflowAutomation.Domain.Aggregates.Audit;

/// <summary>
/// Audit log aggregate tracking all significant actions in the system.
/// Provides a complete audit trail for compliance, debugging, and security.
/// </summary>
public class AuditLog : ITenantScopedEntity
{
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid? UserId { get; private set; }
    public string? UserEmail { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty; // e.g., "WorkflowDefinition", "User", "Task"
    public Guid? EntityId { get; private set; }
    public string? Changes { get; private set; } // JSON before/after values
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public int? StatusCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string? PreviousHash { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Severity levels for audit filtering
    public enum SeverityLevel
    {
        Info = 0,
        Warning = 1,
        Error = 2,
        Critical = 3
    }

    public SeverityLevel Severity { get; private set; } = SeverityLevel.Info;

    private AuditLog() { }

    /// <summary>
    /// Sets the hash chain value for audit integrity verification.
    /// </summary>
    public void SetPreviousHash(string hash)
    {
        PreviousHash = hash;
    }

    /// <summary>
    /// Creates a new audit log entry
    /// </summary>
    public static AuditLog Create(
        Guid tenantId,
        Guid? userId,
        string userEmail,
        string action,
        string entityType,
        Guid? entityId,
        string? changes = null,
        string? ipAddress = null,
        string? userAgent = null,
        int? statusCode = null,
        string? errorMessage = null,
        SeverityLevel severity = SeverityLevel.Info
    )
    {
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            UserId = userId,
            UserEmail = userEmail,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Changes = changes,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            StatusCode = statusCode,
            ErrorMessage = errorMessage,
            CreatedAt = DateTime.UtcNow,
            Severity = severity
        };

        return log;
    }

    /// <summary>
    /// Helper factory for API errors
    /// </summary>
    public static AuditLog CreateApiError(
        Guid tenantId,
        Guid? userId,
        string userEmail,
        string action,
        int statusCode,
        string errorMessage,
        string? ipAddress = null,
        string? userAgent = null
    )
    {
        return Create(
            tenantId,
            userId,
            userEmail,
            action,
            "API",
            null,
            null,
            ipAddress,
            userAgent,
            statusCode,
            errorMessage,
            SeverityLevel.Error
        );
    }

    /// <summary>
    /// Helper factory for data modifications
    /// </summary>
    public static AuditLog CreateDataModification(
        Guid tenantId,
        Guid userId,
        string userEmail,
        string action,
        string entityType,
        Guid entityId,
        string changesJson
    )
    {
        return Create(
            tenantId,
            userId,
            userEmail,
            action,
            entityType,
            entityId,
            changesJson,
            null,
            null,
            null,
            null,
            SeverityLevel.Info
        );
    }
}
