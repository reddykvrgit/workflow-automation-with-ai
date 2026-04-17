/// <summary>
/// Custom metrics for workflow automation system
/// </summary>
public static class WorkflowMetrics
{
    private static readonly Meter Meter = new("WorkflowAutomation", "1.0.0");

    public static Counter<long> WorkflowInstancesStarted { get; } =
        Meter.CreateCounter<long>(
            "workflows.instances.started",
            description: "Number of workflow instances started"
        );

    public static Counter<long> WorkflowInstancesCompleted { get; } =
        Meter.CreateCounter<long>(
            "workflows.instances.completed",
            description: "Number of workflow instances completed"
        );

    public static Counter<long> WorkflowInstancesFailed { get; } =
        Meter.CreateCounter<long>(
            "workflows.instances.failed",
            description: "Number of workflow instances that failed"
        );

    public static Counter<long> TasksCompleted { get; } =
        Meter.CreateCounter<long>(
            "tasks.completed",
            description: "Number of tasks completed"
        );

    public static Counter<long> TasksSkipped { get; } =
        Meter.CreateCounter<long>(
            "tasks.skipped",
            description: "Number of tasks skipped"
        );

    public static Histogram<double> TaskCompletionTime { get; } =
        Meter.CreateHistogram<double>(
            "tasks.completion_time_seconds",
            unit: "s",
            description: "Time taken to complete tasks"
        );

    public static Histogram<double> WorkflowExecutionTime { get; } =
        Meter.CreateHistogram<double>(
            "workflows.execution_time_seconds",
            unit: "s",
            description: "Total time for workflow execution"
        );

    public static Counter<long> AuthenticationFailures { get; } =
        Meter.CreateCounter<long>(
            "authentication.failures",
            description: "Number of authentication failures"
        );

    public static Counter<long> ApiErrors { get; } =
        Meter.CreateCounter<long>(
            "api.errors",
            description: "Number of API errors"
        );

    public static UpDownCounter<int> ActiveWorkflowInstances { get; } =
        Meter.CreateUpDownCounter<int>(
            "workflows.instances.active",
            description: "Number of active workflow instances"
        );

    public static void RecordWorkflowStarted() =>
        WorkflowInstancesStarted.Add(1, new("status", "started"));

    public static void RecordWorkflowCompleted() =>
        WorkflowInstancesCompleted.Add(1, new("status", "completed"));

    public static void RecordWorkflowFailed() =>
        WorkflowInstancesFailed.Add(1, new("status", "failed"));

    public static void RecordTaskCompleted() =>
        TasksCompleted.Add(1, new("status", "completed"));

    public static void RecordTaskSkipped() =>
        TasksSkipped.Add(1, new("status", "skipped"));

    public static void RecordTaskCompletionTime(double seconds) =>
        TaskCompletionTime.Record(seconds);

    public static void RecordWorkflowExecutionTime(double seconds) =>
        WorkflowExecutionTime.Record(seconds);

    public static void RecordAuthenticationFailure() =>
        AuthenticationFailures.Add(1);

    public static void RecordApiError() =>
        ApiErrors.Add(1);

    public static void IncrementActiveInstances() =>
        ActiveWorkflowInstances.Add(1);

    public static void DecrementActiveInstances() =>
        ActiveWorkflowInstances.Add(-1);
}
