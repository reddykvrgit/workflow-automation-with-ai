namespace WorkflowAutomation.Application.Features.Workflows.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles paginated listing of workflow definitions within the current tenant.
/// </summary>
public class ListWorkflowsQueryHandler : IRequestHandler<ListWorkflowsQuery, ListWorkflowsResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public ListWorkflowsQueryHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<ListWorkflowsResponse> Handle(ListWorkflowsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.WorkflowDefinitions
            .AsNoTracking()
            .AsQueryable();

        if (request.Status.HasValue)
        {
            query = query.Where(w => w.Status == request.Status.Value);
        }

        query = query.OrderByDescending(w => w.UpdatedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(w => new ListWorkflowsItem
            {
                Id = w.Id,
                Name = w.Name,
                Slug = w.Slug,
                Version = w.Version,
                Description = w.Description,
                Status = w.Status.ToString(),
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return new ListWorkflowsResponse
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
