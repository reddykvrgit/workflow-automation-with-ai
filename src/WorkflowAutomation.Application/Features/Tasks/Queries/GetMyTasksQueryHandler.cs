namespace WorkflowAutomation.Application.Features.Tasks.Queries;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WorkflowAutomation.Infrastructure.Auth;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Handles retrieval of tasks assigned to the current user.
/// </summary>
public class GetMyTasksQueryHandler : IRequestHandler<GetMyTasksQuery, GetMyTasksResponse>
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public GetMyTasksQueryHandler(
        AppDbContext context,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task<GetMyTasksResponse> Handle(
        GetMyTasksQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;

        var query = _context.WorkflowTasks
            .AsNoTracking()
            .Where(t => t.TenantId == _tenantContext.TenantId && t.AssignedToUserId == userId)
            .OrderByDescending(t => t.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(t => new MyTaskItem
            {
                Id = t.Id,
                WorkflowInstanceId = t.WorkflowInstanceId,
                StepId = t.StepId,
                TaskType = t.TaskType,
                Name = t.Name,
                Description = t.Description,
                Status = t.Status.ToString(),
                DueAt = t.DueAt,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new GetMyTasksResponse
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
