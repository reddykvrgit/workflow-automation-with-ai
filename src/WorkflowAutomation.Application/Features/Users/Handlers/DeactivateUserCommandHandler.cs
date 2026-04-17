namespace WorkflowAutomation.Application.Features.Users.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Users.Commands;
using WorkflowAutomation.Domain.Aggregates.Users;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles user deactivation (soft delete).
/// </summary>
public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, Unit>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public DeactivateUserCommandHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Unit> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId && u.TenantId == tenantId, cancellationToken)
            ?? throw new InvalidOperationException($"User '{request.UserId}' not found");

        user.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
