namespace WorkflowAutomation.Application.Features.Instances.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles paginated listing of workflow instances within the current tenant.
/// </summary>
public class ListInstancesQueryHandler : IRequestHandler<ListInstancesQuery, ListInstancesResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public ListInstancesQueryHandler(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<ListInstancesResponse> Handle(
        ListInstancesQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.WorkflowInstances
            .AsNoTracking()
            .Where(i => i.TenantId == _tenantContext.TenantId);

        if (request.Status.HasValue)
        {
            query = query.Where(i => i.Status == request.Status.Value);
        }

        query = query.OrderByDescending(i => i.StartedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(i => new ListInstancesItem
            {
                Id = i.Id,
                WorkflowDefinitionId = i.WorkflowDefinitionId,
                WorkflowName = i.WorkflowName,
                InitiatedByUserId = i.InitiatedByUserId,
                Status = i.Status.ToString(),
                CurrentStepId = i.CurrentStepId,
                StartedAt = i.StartedAt,
                CompletedAt = i.CompletedAt
            })
            .ToListAsync(cancellationToken);

        return new ListInstancesResponse
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
