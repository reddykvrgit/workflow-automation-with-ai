namespace WorkflowAutomation.Application.Features.Teams.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Teams.Commands;
using WorkflowAutomation.Domain.Aggregates.Users;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles adding a user to a team.
/// </summary>
public class AddTeamMemberCommandHandler : IRequestHandler<AddTeamMemberCommand, Unit>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public AddTeamMemberCommandHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Unit> Handle(AddTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        // Verify team exists in tenant
        var team = await _context.Teams
            .FirstOrDefaultAsync(t => t.Id == request.TeamId && t.TenantId == tenantId, cancellationToken)
            ?? throw new InvalidOperationException($"Team '{request.TeamId}' not found");

        // Verify user exists in tenant
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == request.UserId && u.TenantId == tenantId, cancellationToken);

        if (!userExists)
            throw new InvalidOperationException($"User '{request.UserId}' not found");

        // Check if already a member
        var alreadyMember = await _context.UserTeams
            .AnyAsync(ut => ut.TeamId == request.TeamId && ut.UserId == request.UserId && ut.IsActive, cancellationToken);

        if (alreadyMember)
            throw new InvalidOperationException("User is already a member of this team");

        // Create membership
        var userTeam = UserTeam.Create(request.UserId, request.TeamId);
        _context.UserTeams.Add(userTeam);

        team.AddMember();

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
