namespace WorkflowAutomation.Infrastructure.Persistence.Migrations;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

/// <summary>
/// Migration 005: Add Workflow Execution (WorkflowInstance + WorkflowTask) - Session 6
/// </summary>
#nullable disable
[DbContext(typeof(WorkflowAutomation.Infrastructure.Persistence.AppDbContext))]
[Migration("20260405000005_AddWorkflowExecution")]
public partial class Migration005_AddWorkflowExecution : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // workflow_instances table
        migrationBuilder.CreateTable(
            name: "workflow_instances",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                workflow_definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                workflow_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                initiated_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<int>(type: "integer", nullable: false),
                current_step_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                data_json = table.Column<string>(type: "jsonb", nullable: false),
                started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                next_step_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                task_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_workflow_instances", x => x.id);
                table.ForeignKey(
                    name: "fk_workflow_instances_tenants_tenant_id",
                    column: x => x.tenant_id,
                    principalSchema: "app",
                    principalTable: "tenants",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        // workflow_tasks table
        migrationBuilder.CreateTable(
            name: "workflow_tasks",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                workflow_instance_id = table.Column<Guid>(type: "uuid", nullable: false),
                step_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                task_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                assigned_to_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                assigned_to_role_id = table.Column<Guid>(type: "uuid", nullable: true),
                status = table.Column<int>(type: "integer", nullable: false),
                completed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                result = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                due_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_workflow_tasks", x => x.id);
                table.ForeignKey(
                    name: "fk_workflow_tasks_tenants_tenant_id",
                    column: x => x.tenant_id,
                    principalSchema: "app",
                    principalTable: "tenants",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_workflow_tasks_instances_instance_id",
                    column: x => x.workflow_instance_id,
                    principalSchema: "app",
                    principalTable: "workflow_instances",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        // Create indexes
        migrationBuilder.CreateIndex(
            name: "ix_workflow_instance_tenant_status",
            schema: "app",
            table: "workflow_instances",
            columns: new[] { "tenant_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_workflow_instance_tenant_def",
            schema: "app",
            table: "workflow_instances",
            columns: new[] { "tenant_id", "workflow_definition_id" });

        migrationBuilder.CreateIndex(
            name: "ix_workflow_instance_initiated_by",
            schema: "app",
            table: "workflow_instances",
            column: "initiated_by_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_workflow_instance_created_at",
            schema: "app",
            table: "workflow_instances",
            column: "created_at");

        migrationBuilder.CreateIndex(
            name: "ix_workflow_task_tenant_status",
            schema: "app",
            table: "workflow_tasks",
            columns: new[] { "tenant_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_workflow_task_instance",
            schema: "app",
            table: "workflow_tasks",
            column: "workflow_instance_id");

        migrationBuilder.CreateIndex(
            name: "ix_workflow_task_assigned_to",
            schema: "app",
            table: "workflow_tasks",
            column: "assigned_to_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_workflow_task_created_at",
            schema: "app",
            table: "workflow_tasks",
            column: "created_at");

        // Enable RLS
        migrationBuilder.Sql(@"
            ALTER TABLE app.workflow_instances ENABLE ROW LEVEL SECURITY;
            CREATE POLICY workflow_instances_tenant_isolation ON app.workflow_instances
                USING (tenant_id = current_setting('app.tenant_id')::uuid);

            ALTER TABLE app.workflow_tasks ENABLE ROW LEVEL SECURITY;
            CREATE POLICY workflow_tasks_tenant_isolation ON app.workflow_tasks
                USING (tenant_id = current_setting('app.tenant_id')::uuid);
        ");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "workflow_tasks", schema: "app");
        migrationBuilder.DropTable(name: "workflow_instances", schema: "app");
    }
}
