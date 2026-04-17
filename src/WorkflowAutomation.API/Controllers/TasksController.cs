namespace WorkflowAutomation.API.Controllers;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkflowAutomation.Application.Features.Tasks.Commands;
using WorkflowAutomation.Application.Features.Tasks.Queries;

/// <summary>
/// Controller for managing workflow tasks.
/// </summary>
[ApiController]
[Route("v1/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TasksController> _logger;

    public TasksController(IMediator mediator, ILogger<TasksController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get tasks assigned to the current user.
    /// GET /v1/tasks/my
    /// </summary>
    [HttpGet("my")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyTasks(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetMyTasksQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get task detail by ID.
    /// GET /v1/tasks/{id}
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskDetail(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetTaskDetailQuery { TaskId = id };
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Task not found: {Message}", ex.Message);
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Complete a task with a result.
    /// POST /v1/tasks/{id}/complete
    /// </summary>
    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteTask(
        Guid id,
        [FromBody] CompleteTaskRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new CompleteTaskCommand
            {
                TaskId = id,
                Result = request.Result,
                FormData = request.FormData
            };

            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Complete task failed: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Reassign a task to a different user.
    /// POST /v1/tasks/{id}/reassign
    /// </summary>
    [HttpPost("{id:guid}/reassign")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReassignTask(
        Guid id,
        [FromBody] ReassignTaskRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new ReassignTaskCommand
            {
                TaskId = id,
                NewAssigneeUserId = request.NewAssigneeUserId
            };

            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Reassign task failed: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
    }
}

/// <summary>
/// Request body for completing a task.
/// </summary>
public class CompleteTaskRequest
{
    public required string Result { get; set; }
    public string? FormData { get; set; }
}

/// <summary>
/// Request body for reassigning a task.
/// </summary>
public class ReassignTaskRequest
{
    public required Guid NewAssigneeUserId { get; set; }
}
