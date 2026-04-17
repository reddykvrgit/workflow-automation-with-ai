namespace WorkflowAutomation.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowAutomation.Application.Features.Instances.Commands;
using WorkflowAutomation.Application.Features.Instances.Queries;
using WorkflowAutomation.Domain.Aggregates.Workflows;

/// <summary>
/// Controller for managing workflow instances.
/// </summary>
[ApiController]
[Route("v1/instances")]
[Authorize]
public class InstancesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<InstancesController> _logger;

    public InstancesController(IMediator mediator, ILogger<InstancesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Start a new workflow instance.
    /// POST /v1/instances
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> StartInstance(
        [FromBody] StartWorkflowInstanceCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetInstance), new { id = result.InstanceId }, result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Start instance failed: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// List workflow instances with pagination and optional status filter.
    /// GET /v1/instances?pageNumber=1&amp;pageSize=20&amp;status=Running
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListInstances(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] WorkflowInstanceStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = new ListInstancesQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Status = status
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a single workflow instance by ID.
    /// GET /v1/instances/{id}
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInstance(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetInstanceQuery { InstanceId = id };
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Instance not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Cancel a running workflow instance.
    /// POST /v1/instances/{id}/cancel
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelInstance(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var command = new CancelInstanceCommand { InstanceId = id };
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Cancel instance failed: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
    }
}
