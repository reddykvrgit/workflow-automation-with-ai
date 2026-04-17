namespace WorkflowAutomation.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowAutomation.Application.Features.Teams.Commands;
using WorkflowAutomation.Application.Features.Teams.Queries;

/// <summary>
/// Admin controller for managing teams within the current tenant.
/// </summary>
[ApiController]
[Route("v1/admin/teams")]
[Authorize]
public class TeamsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TeamsController> _logger;

    public TeamsController(IMediator mediator, ILogger<TeamsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// List all teams.
    /// GET /v1/admin/teams
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListTeams(CancellationToken cancellationToken)
    {
        var query = new ListTeamsQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Create a new team.
    /// POST /v1/admin/teams
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateTeam([FromBody] CreateTeamCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Created($"v1/admin/teams/{result.TeamId}", result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Create team failed: {Message}", ex.Message);
            return Conflict(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Add a member to a team.
    /// POST /v1/admin/teams/{id}/members
    /// </summary>
    [HttpPost("{id:guid}/members")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddTeamMember(Guid id, [FromBody] AddTeamMemberRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var command = new AddTeamMemberCommand
            {
                TeamId = id,
                UserId = request.UserId
            };

            await _mediator.Send(command, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Add team member failed: {Message}", ex.Message);

            if (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { error = ex.Message });

            return Conflict(new { error = ex.Message });
        }
    }
}

/// <summary>
/// Request body for adding a team member (TeamId comes from route).
/// </summary>
public class AddTeamMemberRequest
{
    public required Guid UserId { get; set; }
}
