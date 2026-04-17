namespace WorkflowAutomation.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowAutomation.Application.Features.Workflows.Commands;
using WorkflowAutomation.Application.Features.Workflows.Queries;
using WorkflowAutomation.Domain.Aggregates.Workflows;

/// <summary>
/// Controller for managing workflow definitions within the current tenant.
/// </summary>
[ApiController]
[Route("v1/workflows")]
[Authorize]
public class WorkflowsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<WorkflowsController> _logger;

    public WorkflowsController(IMediator mediator, ILogger<WorkflowsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// List workflow definitions with pagination and optional status filter.
    /// GET /v1/workflows?pageNumber=1&amp;pageSize=20&amp;status=Draft
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListWorkflows(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] WorkflowStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = new ListWorkflowsQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Status = status
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a single workflow definition by ID, including steps.
    /// GET /v1/workflows/{id}
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWorkflow(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetWorkflowQuery { WorkflowId = id };
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Workflow not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new workflow definition in Draft status.
    /// POST /v1/workflows
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateWorkflow(
        [FromBody] CreateWorkflowCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetWorkflow), new { id = result.WorkflowId }, result);
    }

    /// <summary>
    /// Update a workflow definition (Draft only).
    /// PUT /v1/workflows/{id}
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateWorkflow(
        Guid id,
        [FromBody] UpdateWorkflowDraftRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new UpdateWorkflowDraftCommand
            {
                WorkflowId = id,
                Name = request.Name,
                Description = request.Description,
                StepsJson = request.StepsJson,
                StartStepId = request.StartStepId
            };

            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Only Draft"))
        {
            _logger.LogWarning("Cannot edit workflow: {Message}", ex.Message);
            return Conflict(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Workflow not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Publish a workflow definition (Draft -> Published).
    /// POST /v1/workflows/{id}/publish
    /// </summary>
    [HttpPost("{id:guid}/publish")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PublishWorkflow(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var command = new PublishWorkflowCommand { WorkflowId = id };
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already published") || ex.Message.Contains("without a start step"))
        {
            _logger.LogWarning("Cannot publish workflow: {Message}", ex.Message);
            return Conflict(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Workflow not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Archive a workflow definition.
    /// POST /v1/workflows/{id}/archive
    /// </summary>
    [HttpPost("{id:guid}/archive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ArchiveWorkflow(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var command = new ArchiveWorkflowCommand { WorkflowId = id };
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Workflow not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Export a workflow definition as full JSON for import/export.
    /// GET /v1/workflows/{id}/export
    /// </summary>
    [HttpGet("{id:guid}/export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportWorkflow(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new ExportWorkflowQuery { WorkflowId = id };
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Workflow not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
    }
}

/// <summary>
/// Request body for updating a workflow draft (excludes WorkflowId which comes from route).
/// </summary>
public class UpdateWorkflowDraftRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? StepsJson { get; set; }
    public string? StartStepId { get; set; }
}
