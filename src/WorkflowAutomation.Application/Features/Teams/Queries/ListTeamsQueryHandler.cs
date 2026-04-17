namespace WorkflowAutomation.Application.Features.Teams.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles listing all teams within the current tenant.
/// </summary>
public class ListTeamsQueryHandler : IRequestHandler<ListTeamsQuery, ListTeamsResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public ListTeamsQueryHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<ListTeamsResponse> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var items = await _context.Teams
            .AsNoTracking()
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.Name)
            .Select(t => new ListTeamsItem
            {
                Id = t.Id,
                Name = t.Name,
                Slug = t.Slug,
                Description = t.Description,
                ParentTeamId = t.ParentTeamId,
                TeamLeadId = t.TeamLeadId,
                MemberCount = t.MemberCount,
                IsActive = t.IsActive
            })
            .ToListAsync(cancellationToken);

        return new ListTeamsResponse
        {
            Items = items
        };
    }
}
