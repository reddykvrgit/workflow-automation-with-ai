namespace WorkflowAutomation.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowAutomation.Application.Features.Roles.Queries;

/// <summary>
/// Admin controller for viewing roles within the current tenant.
/// </summary>
[ApiController]
[Route("v1/admin/roles")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// List all roles.
    /// GET /v1/admin/roles
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListRoles(CancellationToken cancellationToken)
    {
        var query = new ListRolesQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }
}
