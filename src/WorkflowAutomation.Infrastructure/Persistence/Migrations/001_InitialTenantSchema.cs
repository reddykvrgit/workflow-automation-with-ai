namespace WorkflowAutomation.Infrastructure.Persistence.Migrations;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

/// <summary>
/// Initial migration: creates app schema, tenants table, and RLS policies.
/// </summary>
[DbContext(typeof(WorkflowAutomation.Infrastructure.Persistence.AppDbContext))]
[Migration("20260401000001_InitialTenantSchema")]
public partial class InitialTenantSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Create app schema
        migrationBuilder.Sql("CREATE SCHEMA IF NOT EXISTS app;");

        // Extension for UUID type
        migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS \"uuid-ossp\";");

        // Create tenants table
        migrationBuilder.CreateTable(
            name: "tenants",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                slug = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                status = table.Column<int>(type: "integer", nullable: false),
                plan = table.Column<int>(type: "integer", nullable: false),
                data_region = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                settings = table.Column<string>(type: "jsonb", nullable: false),
                trial_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                workflow_execution_count = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tenants", x => x.id);
            });

        // Create unique index on slug
        migrationBuilder.CreateIndex(
            name: "uk_tenant_slug",
            schema: "app",
            table: "tenants",
            column: "slug",
            unique: true);

        // Create status index for queries filtering by status
        migrationBuilder.CreateIndex(
            name: "ix_tenant_status",
            schema: "app",
            table: "tenants",
            column: "status");

        // Create created_at index for time-based queries
        migrationBuilder.CreateIndex(
            name: "ix_tenant_created_at",
            schema: "app",
            table: "tenants",
            column: "created_at");

        // Enable RLS on tenants table
        migrationBuilder.Sql(
            @"ALTER TABLE app.tenants ENABLE ROW LEVEL SECURITY;
              
              -- RLS Policy: tenants are not tenant-scoped themselves (system table)
              -- No RLS policy needed; all authenticated users can see tenants (for now)"
        );

        // Create helper function for checking tenant access
        migrationBuilder.Sql(
            @"CREATE OR REPLACE FUNCTION app.current_tenant_id()
              RETURNS uuid AS $$
              BEGIN
                RETURN current_setting('app.tenant_id', false)::uuid;
              EXCEPTION WHEN OTHERS THEN
                RETURN NULL::uuid;
              END;
              $$ LANGUAGE plpgsql STABLE;"
        );

        // Create audit log table (for Session 8, but we enable RLS here)
        // For now, it's a placeholder for future audit logging
        migrationBuilder.CreateTable(
            name: "audit_logs",
            schema: "app",
            columns: table => new
            {
                id = table.Column<string>(type: "text", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                entity_type = table.Column<string>(type: "text", nullable: false),
                entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                action = table.Column<string>(type: "text", nullable: false),
                actor_type = table.Column<string>(type: "text", nullable: false),
                actor_id = table.Column<Guid>(type: "uuid", nullable: true),
                before_json = table.Column<string>(type: "jsonb", nullable: true),
                after_json = table.Column<string>(type: "jsonb", nullable: true),
                previous_hash = table.Column<string>(type: "text", nullable: true),
                timestamp_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_audit_logs", x => x.id);
            });

        // Create index on tenant_id for audit log queries
        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_tenant_id",
            schema: "app",
            table: "audit_logs",
            column: "tenant_id");

        // Enable RLS on audit logs
        migrationBuilder.Sql(
            @"ALTER TABLE app.audit_logs ENABLE ROW LEVEL SECURITY;
              
              CREATE POLICY audit_log_tenant_isolation ON app.audit_logs
              FOR ALL
              USING (tenant_id = app.current_tenant_id())
              WITH CHECK (tenant_id = app.current_tenant_id());"
        );
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Drop audit logs table
        migrationBuilder.DropTable(name: "audit_logs", schema: "app");

        // Drop tenants table
        migrationBuilder.DropTable(name: "tenants", schema: "app");

        // Drop helper function
        migrationBuilder.Sql("DROP FUNCTION IF EXISTS app.current_tenant_id();");

        // Drop extensions
        migrationBuilder.Sql("DROP EXTENSION IF EXISTS \"uuid-ossp\";");

        // Drop schema
        migrationBuilder.Sql("DROP SCHEMA IF EXISTS app;");
    }
}
