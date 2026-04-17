namespace WorkflowAutomation.Application.Features.Users.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Users.Commands;
using WorkflowAutomation.Domain.Aggregates.Users;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles updating a user's profile information.
/// </summary>
public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UpdateUserResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public UpdateUserCommandHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<UpdateUserResponse> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId && u.TenantId == tenantId, cancellationToken)
            ?? throw new InvalidOperationException($"User '{request.UserId}' not found");

        user.UpdateProfile(request.FirstName, request.LastName);

        await _context.SaveChangesAsync(cancellationToken);

        return new UpdateUserResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }
}
