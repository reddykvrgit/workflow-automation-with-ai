namespace WorkflowAutomation.Application.Features.Teams.Handlers;

using System.Text.RegularExpressions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Application.Features.Teams.Commands;
using WorkflowAutomation.Domain.Aggregates.Teams;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles team creation: generates slug, creates Team entity, persists.
/// </summary>
public partial class CreateTeamCommandHandler : IRequestHandler<CreateTeamCommand, CreateTeamResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public CreateTeamCommandHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<CreateTeamResponse> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        // Generate URL-friendly slug from team name
        var slug = SlugRegex().Replace(request.Name.ToLowerInvariant().Replace(' ', '-'), "");

        // Ensure slug is unique within tenant
        var slugExists = await _context.Teams
            .AnyAsync(t => t.TenantId == tenantId && t.Slug == slug, cancellationToken);

        if (slugExists)
            throw new InvalidOperationException($"A team with slug '{slug}' already exists in this tenant");

        var team = Team.Create(
            tenantId,
            request.Name,
            slug,
            request.Description,
            request.ParentTeamId,
            request.TeamLeadId);

        _context.Teams.Add(team);
        await _context.SaveChangesAsync(cancellationToken);

        return new CreateTeamResponse
        {
            TeamId = team.Id,
            Name = team.Name,
            Slug = team.Slug
        };
    }

    [GeneratedRegex("[^a-z0-9-]")]
    private static partial Regex SlugRegex();
}
