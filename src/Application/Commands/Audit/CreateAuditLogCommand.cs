using System;
using System.Collections.Generic;
using WorkflowAutomation.Domain.Aggregates.Audit;
using WorkflowAutomation.Domain.Common;

namespace WorkflowAutomation.Application.Commands.Audit;

/// <summary>
/// MediatR command for creating audit log entries
/// </summary>
public class CreateAuditLogCommand : IRequest
{
    public Guid TenantId { get; set; }
    public Guid? UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? Changes { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public int? StatusCode { get; set; }
    public string? ErrorMessage { get; set; }
    public AuditLog.SeverityLevel Severity { get; set; } = AuditLog.SeverityLevel.Info;
}

/// <summary>
/// Handler for CreateAuditLogCommand
/// </summary>
public class CreateAuditLogCommandHandler : IRequestHandler<CreateAuditLogCommand>
{
    private readonly IApplicationDbContext _dbContext;

    public CreateAuditLogCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(CreateAuditLogCommand request, CancellationToken cancellationToken)
    {
        var auditLog = AuditLog.Create(
            request.TenantId,
            request.UserId,
            request.UserEmail,
            request.Action,
            request.EntityType,
            request.EntityId,
            request.Changes,
            request.IpAddress,
            request.UserAgent,
            request.StatusCode,
            request.ErrorMessage,
            request.Severity
        );

        _dbContext.AuditLogs.Add(auditLog);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
