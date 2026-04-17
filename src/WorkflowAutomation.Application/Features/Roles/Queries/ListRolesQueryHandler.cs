namespace WorkflowAutomation.Application.Features.Roles.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles listing all roles within the current tenant.
/// </summary>
public class ListRolesQueryHandler : IRequestHandler<ListRolesQuery, ListRolesResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public ListRolesQueryHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<ListRolesResponse> Handle(ListRolesQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var items = await _context.Roles
            .AsNoTracking()
            .Where(r => r.TenantId == tenantId)
            .OrderBy(r => r.Name)
            .Select(r => new ListRolesItem
            {
                Id = r.Id,
                Name = r.Name,
                RoleType = r.RoleType,
                Description = r.Description,
                IsBuiltIn = r.IsBuiltIn,
                IsActive = r.IsActive,
                UserCount = r.UserCount
            })
            .ToListAsync(cancellationToken);

        return new ListRolesResponse
        {
            Items = items
        };
    }
}
