namespace WorkflowAutomation.Infrastructure.WorkflowEngine;

using System.Text.Json;
using WorkflowAutomation.Domain.Aggregates.Workflows;
using WorkflowAutomation.Infrastructure.MultiTenancy;
using WorkflowAutomation.Infrastructure.Persistence;

/// <summary>
/// Core state machine service that drives workflow execution.
/// Parses StepsJson (nodes/edges format) to navigate the workflow graph.
/// </summary>
public class WorkflowEngine : IWorkflowEngine
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public WorkflowEngine(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<WorkflowInstance> StartWorkflowAsync(
        WorkflowDefinition definition,
        Guid initiatedByUserId,
        string? dataJson,
        CancellationToken cancellationToken = default)
    {
        var startStepId = definition.StartStepId
            ?? throw new InvalidOperationException("Workflow definition has no start step");

        var tenantId = _tenantContext.TenantId;

        // Create the workflow instance
        var instance = WorkflowInstance.Create(
            tenantId,
            definition.Id,
            definition.Name,
            initiatedByUserId,
            startStepId);

        if (!string.IsNullOrWhiteSpace(dataJson))
        {
            instance.UpdateData(dataJson);
        }

        _context.WorkflowInstances.Add(instance);

        // Parse steps to find the start step and create the first task
        var step = FindStep(definition.StepsJson, startStepId);
        if (step != null)
        {
            var task = WorkflowTask.Create(
                tenantId,
                instance.Id,
                startStepId,
                step.Type ?? "UserTask",
                step.Name ?? startStepId,
                step.Description,
                assignedToUserId: initiatedByUserId);

            _context.WorkflowTasks.Add(task);
            instance.AddTask();
        }

        await _context.SaveChangesAsync(cancellationToken);

        return instance;
    }

    public async Task CompleteStepAsync(
        WorkflowInstance instance,
        string stepId,
        string? result,
        CancellationToken cancellationToken = default)
    {
        var definition = await _context.WorkflowDefinitions
            .FindAsync(new object[] { instance.WorkflowDefinitionId }, cancellationToken)
            ?? throw new InvalidOperationException("Workflow definition not found");

        var stepsJson = definition.StepsJson;
        var nextStepIds = FindNextSteps(stepsJson, stepId);

        if (nextStepIds.Count == 0)
        {
            // No next steps - workflow is complete
            instance.Complete(DateTime.UtcNow);
        }
        else
        {
            // Transition to the next step (take the first for now)
            var nextStepId = nextStepIds[0];
            instance.TransitionToStep(nextStepId, DateTime.UtcNow);

            // Create a task for the next step
            var nextStep = FindStep(stepsJson, nextStepId);
            if (nextStep != null)
            {
                var task = WorkflowTask.Create(
                    _tenantContext.TenantId,
                    instance.Id,
                    nextStepId,
                    nextStep.Type ?? "UserTask",
                    nextStep.Name ?? nextStepId,
                    nextStep.Description);

                _context.WorkflowTasks.Add(task);
                instance.AddTask();
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Find a step definition by its StepId in the StepsJson.
    /// StepsJson can be either a flat array of WorkflowStep objects,
    /// or a nodes/edges graph format.
    /// </summary>
    private static WorkflowStepDto? FindStep(string stepsJson, string stepId)
    {
        if (string.IsNullOrWhiteSpace(stepsJson))
            return null;

        using var doc = JsonDocument.Parse(stepsJson);
        var root = doc.RootElement;

        // Try nodes/edges format first
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("nodes", out var nodesElement))
        {
            foreach (var node in nodesElement.EnumerateArray())
            {
                var id = node.TryGetProperty("StepId", out var stepIdProp)
                    ? stepIdProp.GetString()
                    : node.TryGetProperty("Key", out var keyProp)
                        ? keyProp.GetString()
                        : null;

                if (id == stepId)
                {
                    return new WorkflowStepDto
                    {
                        StepId = id,
                        Type = node.TryGetProperty("Type", out var typeProp) ? typeProp.GetString() : "UserTask",
                        Name = node.TryGetProperty("Name", out var nameProp) ? nameProp.GetString() : id,
                        Description = node.TryGetProperty("Description", out var descProp) ? descProp.GetString() : null
                    };
                }
            }
        }
        // Try flat array format
        else if (root.ValueKind == JsonValueKind.Array)
        {
            foreach (var element in root.EnumerateArray())
            {
                var id = element.TryGetProperty("StepId", out var stepIdProp)
                    ? stepIdProp.GetString()
                    : null;

                if (id == stepId)
                {
                    return new WorkflowStepDto
                    {
                        StepId = id,
                        Type = element.TryGetProperty("Type", out var typeProp) ? typeProp.GetString() : "UserTask",
                        Name = element.TryGetProperty("Name", out var nameProp) ? nameProp.GetString() : id,
                        Description = element.TryGetProperty("Description", out var descProp) ? descProp.GetString() : null
                    };
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Find the next step IDs after a given step.
    /// Supports both nodes/edges graph format and flat array with NextSteps.
    /// </summary>
    private static List<string> FindNextSteps(string stepsJson, string currentStepId)
    {
        var nextSteps = new List<string>();

        if (string.IsNullOrWhiteSpace(stepsJson))
            return nextSteps;

        using var doc = JsonDocument.Parse(stepsJson);
        var root = doc.RootElement;

        // Try nodes/edges format
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("edges", out var edgesElement))
        {
            foreach (var edge in edgesElement.EnumerateArray())
            {
                var from = edge.TryGetProperty("from", out var fromProp) ? fromProp.GetString() : null;
                var to = edge.TryGetProperty("to", out var toProp) ? toProp.GetString() : null;

                if (from == currentStepId && to != null)
                {
                    nextSteps.Add(to);
                }
            }
        }
        // Try flat array format with NextSteps property
        else if (root.ValueKind == JsonValueKind.Array)
        {
            foreach (var element in root.EnumerateArray())
            {
                var id = element.TryGetProperty("StepId", out var stepIdProp)
                    ? stepIdProp.GetString()
                    : null;

                if (id == currentStepId && element.TryGetProperty("NextSteps", out var nextStepsProp))
                {
                    foreach (var next in nextStepsProp.EnumerateArray())
                    {
                        var nextId = next.GetString();
                        if (nextId != null)
                            nextSteps.Add(nextId);
                    }
                }
            }
        }

        return nextSteps;
    }

    /// <summary>
    /// Internal DTO for parsed step data.
    /// </summary>
    private sealed class WorkflowStepDto
    {
        public string? StepId { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
