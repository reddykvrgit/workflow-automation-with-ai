# Observability Setup for Workflow Automation Platform

## Overview

The platform includes comprehensive observability through:
- **Structured Logging**: Serilog with OpenTelemetry correlation IDs
- **Distributed Tracing**: OpenTelemetry with Jaeger exporter
- **Metrics**: Prometheus metrics using OpenTelemetry Meter API
- **Dashboards**: Pre-configured Grafana dashboards

## Components

### Prometheus (http://localhost:9090)
- Scrapes metrics from the API every 15 seconds
- Stores time-series data locally
- Provides metric query language (PromQL)

### Grafana (http://localhost:3000)
- **Default credentials**: admin / admin
- Pre-configured Prometheus data source
- Open source dashboard for workflow metrics

### Jaeger (http://localhost:16686)
- Traces API requests end-to-end
- Visualizes request flows and latencies
- Helps identify performance bottlenecks

### Serilog
- Structured JSON logging to console and file
- Log files stored in `logs/` directory
- Per-request correlation IDs for tracing

## Key Metrics

### Workflow Metrics
- `workflows_instances_started` - Counter of started workflow instances
- `workflows_instances_completed` - Counter of completed instances
- `workflows_instances_failed` - Counter of failed instances
- `workflows_instances_active` - Gauge of active instances
- `workflows_execution_time_seconds` - Histogram of execution times

### Task Metrics
- `tasks_completed` - Counter of completed tasks
- `tasks_skipped` - Counter of skipped tasks
- `tasks_completion_time_seconds` - Histogram of task completion times

### System Metrics
- `authentication_failures` - Counter of failed authentication attempts
- `api_errors` - Counter of API errors
- `http_request_duration_ms` - HTTP request latencies

## Audit Logging

All significant operations are logged to the `audit_logs` table:

### Audit Log Fields
- `tenant_id` - Multi-tenant isolation
- `user_id` - Who performed the action
- `user_email` - Email of the user
- `action` - Operation type (Create, Update, Delete, Publish, etc.)
- `entity_type` - What was affected (Workflow, Task, User, etc.)
- `entity_id` - Specific entity ID
- `changes` - JSON of before/after values
- `severity` - Info, Warning, Error, Critical
- `ip_address` - Source IP address
- `user_agent` - Client user agent
- `status_code` - HTTP response status
- `error_message` - Error details if applicable

### Audit Log Query Examples

```sql
-- Recent audit logs for a tenant
SELECT * FROM audit_logs 
WHERE tenant_id = '...' 
ORDER BY created_at DESC LIMIT 100;

-- Critical errors in the last hour
SELECT * FROM audit_logs 
WHERE tenant_id = '...' 
  AND severity = 3 
  AND created_at > now() - interval '1 hour';

-- User activity
SELECT * FROM audit_logs 
WHERE tenant_id = '...' 
  AND user_id = '...' 
ORDER BY created_at DESC;

-- Workflow modifications
SELECT * FROM audit_logs 
WHERE tenant_id = '...' 
  AND entity_type = 'WorkflowDefinition' 
ORDER BY created_at DESC;
```

## Health Checks

Three health check endpoints for orchestration:

### `/health/startup` 
- Indicates if the application has completed initialization
- Used by container orchestrators for startup probes

### `/health/live`
- Simple liveness check (no database dependency)
- Used for container restart policies

### `/health/ready`
- Checks database connectivity and service availability
- Used for load balancer routing decisions

All endpoints return JSON with structured status information.

## Getting Started

1. Start the observability stack:
   ```bash
   docker-compose up -d prometheus grafana jaeger
   ```

2. Access dashboards:
   - Prometheus: http://localhost:9090
   - Grafana: http://localhost:3000
   - Jaeger: http://localhost:16686

3. Monitor logs:
   ```bash
   tail -f logs/workflow-automation-*.log
   ```

4. Query metrics with PromQL:
   ```
   # Workflow success rate (last 5 minutes)
   rate(workflows_instances_completed[5m]) / (rate(workflows_instances_completed[5m]) + rate(workflows_instances_failed[5m]))
   
   # Average task completion time
   avg(tasks_completion_time_seconds_bucket)
   
   # API error rate
   rate(api_errors[5m])
   ```

## Configuration

Environment variables in `.env`:
- `ASPNETCORE_ENVIRONMENT` - Development/Production
- `Observability__Otlp__Endpoint` - Jaeger collector endpoint
- `Serilog__MinimumLevel` - Log level

## Best Practices

1. **Metric Collection**: Use WorkflowMetrics static methods in application code
2. **Audit Logging**: Log all data modifications and sensitive operations
3. **Correlation IDs**: Automatically added to requests via middleware
4. **Log Level**: Set to Warning or Error in production
5. **Retention**: Configure log rotation based on storage capacity

## Troubleshooting

### No metrics appearing in Grafana
- Verify API is exposing `/metrics` endpoint
- Check Prometheus scrape logs: `http://localhost:9090/targets`
- Ensure Prometheus is configured with correct API target

### Traces not appearing in Jaeger
- Verify OLTP endpoint is reachable from API container
- Check `Observability__Otlp__Endpoint` configuration
- Review OpenTelemetry SDK logs in API output

### High disk usage
- Check log rotation settings in Serilog config
- Monitor PostgreSQL WAL size (`pg_wal` directory)
- Review Prometheus data retention (`--storage.tsdb.retention.time`)
