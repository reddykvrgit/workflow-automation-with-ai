namespace WorkflowAutomation.Application.Features.Auth.Handlers;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Auth.Commands;
using WorkflowAutomation.Domain.Aggregates.Users;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles logout by revoking all refresh tokens for the user.
/// This prevents any existing refresh tokens from being used for token rotation.
/// </summary>
public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly AppDbContext _context;

    public LogoutCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        // 1. Query all non-revoked refresh tokens for user
        var refreshTokens = await _context.Set<RefreshToken>()
            .Where(rt => rt.UserId == request.UserId && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        // 2. Revoke all tokens
        foreach (var token in refreshTokens)
        {
            token.Revoke();
        }

        _context.Set<RefreshToken>().UpdateRange(refreshTokens);

        // 3. Save changes
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
