using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Domain.Aggregates.Audit;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.Persistence;

namespace WorkflowAutomation.API.Controllers;

/// <summary>
/// API endpoints for querying audit logs.
/// Provides compliance and security audit trail.
/// </summary>
[ApiController]
[Route("v1/audit")]
[Authorize]
public class AuditController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public AuditController(AppDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    /// <summary>
    /// List audit logs for current tenant with optional filtering.
    /// </summary>
    [HttpGet("logs")]
    public async Task<IActionResult> ListAuditLogs(
        [FromQuery] string? entityType = null,
        [FromQuery] int? severityLevel = null,
        [FromQuery] int pageSize = 50,
        [FromQuery] int pageNumber = 1,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.AuditLogs.AsQueryable();

        if (!string.IsNullOrEmpty(entityType))
        {
            query = query.Where(x => x.EntityType.Contains(entityType));
        }

        if (severityLevel.HasValue)
        {
            query = query.Where(x => (int)x.Severity >= severityLevel.Value);
        }

        var total = await query.CountAsync(cancellationToken);
        var logs = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new
            {
                l.Id,
                l.UserEmail,
                l.Action,
                l.EntityType,
                l.EntityId,
                l.Severity,
                l.StatusCode,
                l.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(new { total, pageNumber, pageSize, logs });
    }

    /// <summary>
    /// Get specific audit log entry.
    /// </summary>
    [HttpGet("logs/{id}")]
    public async Task<IActionResult> GetAuditLog(Guid id, CancellationToken cancellationToken = default)
    {
        var log = await _dbContext.AuditLogs.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (log == null)
            return NotFound();

        return Ok(log);
    }

    /// <summary>
    /// Get audit logs for specific entity.
    /// </summary>
    [HttpGet("entity/{entityType}/{entityId}")]
    public async Task<IActionResult> GetEntityAuditHistory(
        string entityType,
        Guid entityId,
        [FromQuery] int pageSize = 50,
        [FromQuery] int pageNumber = 1,
        CancellationToken cancellationToken = default)
    {
        var logs = await _dbContext.AuditLogs
            .Where(x => x.EntityType == entityType && x.EntityId == entityId)
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(logs);
    }
}
