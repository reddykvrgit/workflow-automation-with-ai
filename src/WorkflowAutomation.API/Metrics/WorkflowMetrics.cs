using System.Diagnostics.Metrics;

namespace WorkflowAutomation.API.Metrics;

/// <summary>
/// Custom metrics for workflow automation system.
/// Uses System.Diagnostics.Metrics for OpenTelemetry-compatible instrumentation.
/// </summary>
public class WorkflowMetrics
{
    private readonly Counter<long> _workflowInstancesStarted;
    private readonly Counter<long> _workflowInstancesCompleted;
    private readonly Counter<long> _workflowInstancesFailed;
    private readonly Counter<long> _tasksCompleted;
    private readonly Counter<long> _tasksSkipped;
    private readonly Histogram<double> _taskCompletionTime;
    private readonly Histogram<double> _workflowExecutionTime;
    private readonly Counter<long> _authenticationFailures;
    private readonly Counter<long> _apiErrors;
    private readonly UpDownCounter<int> _activeWorkflowInstances;

    public WorkflowMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create("WorkflowAutomation", "1.0.0");

        _workflowInstancesStarted = meter.CreateCounter<long>(
            "workflows.instances.started",
            description: "Number of workflow instances started");

        _workflowInstancesCompleted = meter.CreateCounter<long>(
            "workflows.instances.completed",
            description: "Number of workflow instances completed");

        _workflowInstancesFailed = meter.CreateCounter<long>(
            "workflows.instances.failed",
            description: "Number of workflow instances that failed");

        _tasksCompleted = meter.CreateCounter<long>(
            "tasks.completed",
            description: "Number of tasks completed");

        _tasksSkipped = meter.CreateCounter<long>(
            "tasks.skipped",
            description: "Number of tasks skipped");

        _taskCompletionTime = meter.CreateHistogram<double>(
            "tasks.completion_time_seconds",
            unit: "s",
            description: "Time taken to complete tasks");

        _workflowExecutionTime = meter.CreateHistogram<double>(
            "workflows.execution_time_seconds",
            unit: "s",
            description: "Total time for workflow execution");

        _authenticationFailures = meter.CreateCounter<long>(
            "authentication.failures",
            description: "Number of authentication failures");

        _apiErrors = meter.CreateCounter<long>(
            "api.errors",
            description: "Number of API errors");

        _activeWorkflowInstances = meter.CreateUpDownCounter<int>(
            "workflows.instances.active",
            description: "Number of active workflow instances");
    }

    public void RecordWorkflowStarted() =>
        _workflowInstancesStarted.Add(1, new KeyValuePair<string, object?>("status", "started"));

    public void RecordWorkflowCompleted() =>
        _workflowInstancesCompleted.Add(1, new KeyValuePair<string, object?>("status", "completed"));

    public void RecordWorkflowFailed() =>
        _workflowInstancesFailed.Add(1, new KeyValuePair<string, object?>("status", "failed"));

    public void RecordTaskCompleted() =>
        _tasksCompleted.Add(1, new KeyValuePair<string, object?>("status", "completed"));

    public void RecordTaskSkipped() =>
        _tasksSkipped.Add(1, new KeyValuePair<string, object?>("status", "skipped"));

    public void RecordTaskCompletionTime(double seconds) =>
        _taskCompletionTime.Record(seconds);

    public void RecordWorkflowExecutionTime(double seconds) =>
        _workflowExecutionTime.Record(seconds);

    public void RecordAuthenticationFailure() =>
        _authenticationFailures.Add(1);

    public void RecordApiError() =>
        _apiErrors.Add(1);

    public void IncrementActiveInstances() =>
        _activeWorkflowInstances.Add(1);

    public void DecrementActiveInstances() =>
        _activeWorkflowInstances.Add(-1);
}
