using System.Security.Cryptography;
using System.Text;
using WorkflowAutomation.Domain.Aggregates.Audit;

namespace WorkflowAutomation.Infrastructure.Audit;

/// <summary>
/// Computes SHA256 hash chains for audit log integrity verification.
/// Each record's hash incorporates the previous record's hash, creating
/// a tamper-evident chain similar to a blockchain.
/// </summary>
public class AuditHashService
{
    /// <summary>
    /// Computes a chained SHA256 hash for an audit log entry.
    /// Hash content: {EntityType}:{EntityId}:{Action}:{TimestampUtc:O}
    /// Each record's hash = SHA256(previousHash + content).
    /// First record: hash = SHA256(content).
    /// </summary>
    public string ComputeHash(AuditLog auditLog, string? previousHash)
    {
        var content = $"{auditLog.EntityType}:{auditLog.EntityId}:{auditLog.Action}:{auditLog.CreatedAt:O}";

        var input = string.IsNullOrEmpty(previousHash)
            ? content
            : previousHash + content;

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
