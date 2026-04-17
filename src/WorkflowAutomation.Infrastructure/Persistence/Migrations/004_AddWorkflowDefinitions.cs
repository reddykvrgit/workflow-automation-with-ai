namespace WorkflowAutomation.Infrastructure.Persistence.Migrations;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

/// <summary>
/// Migration 004: Add Workflow Definitions (Session 5)
/// </summary>
#nullable disable
[DbContext(typeof(WorkflowAutomation.Infrastructure.Persistence.AppDbContext))]
[Migration("20260404000004_AddWorkflowDefinitions")]
public partial class Migration004_AddWorkflowDefinitions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "workflow_definitions",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                version = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                steps_json = table.Column<string>(type: "jsonb", nullable: false, defaultValue: "[]"),
                status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                last_modified_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                start_step_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                can_create_instances = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_workflow_definitions", x => x.id);
                table.ForeignKey(
                    name: "fk_workflow_definitions_tenants_tenant_id",
                    column: x => x.tenant_id,
                    principalSchema: "app",
                    principalTable: "tenants",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        // Create indexes
        migrationBuilder.CreateIndex(
            name: "uk_workflow_definition_tenant_slug",
            schema: "app",
            table: "workflow_definitions",
            columns: new[] { "tenant_id", "slug" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_workflow_definition_tenant_status",
            schema: "app",
            table: "workflow_definitions",
            columns: new[] { "tenant_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_workflow_definition_can_create_instances",
            schema: "app",
            table: "workflow_definitions",
            column: "can_create_instances");

        migrationBuilder.CreateIndex(
            name: "ix_workflow_definition_created_at",
            schema: "app",
            table: "workflow_definitions",
            column: "created_at");

        // Enable RLS
        migrationBuilder.Sql(@"
            ALTER TABLE app.workflow_definitions ENABLE ROW LEVEL SECURITY;
            CREATE POLICY workflow_definitions_tenant_isolation ON app.workflow_definitions
                USING (tenant_id = current_setting('app.tenant_id')::uuid);
        ");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "workflow_definitions",
            schema: "app");
    }
}
