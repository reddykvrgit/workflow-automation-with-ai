namespace WorkflowAutomation.Infrastructure.Persistence.Migrations;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

[DbContext(typeof(WorkflowAutomation.Infrastructure.Persistence.AppDbContext))]
[Migration("20260407000007_AddAuditLogs")]
#nullable disable
public partial class AddAuditLogs : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "audit_logs",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: true),
                user_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                entity_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                changes = table.Column<string>(type: "jsonb", nullable: true),
                ip_address = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                user_agent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                status_code = table.Column<int>(type: "integer", nullable: true),
                error_message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                previous_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                severity = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_audit_logs", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_tenant_id",
            schema: "app",
            table: "audit_logs",
            column: "tenant_id");

        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_tenant_created",
            schema: "app",
            table: "audit_logs",
            columns: new[] { "tenant_id", "created_at" });

        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_entity",
            schema: "app",
            table: "audit_logs",
            columns: new[] { "tenant_id", "entity_type", "entity_id" });

        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_user",
            schema: "app",
            table: "audit_logs",
            columns: new[] { "tenant_id", "user_id" });

        migrationBuilder.CreateIndex(
            name: "ix_audit_logs_severity",
            schema: "app",
            table: "audit_logs",
            columns: new[] { "tenant_id", "severity" });

        // Enable RLS
        migrationBuilder.Sql("ALTER TABLE app.audit_logs ENABLE ROW LEVEL SECURITY;");
        migrationBuilder.Sql(@"
            CREATE POLICY tenant_isolation_audit_logs ON app.audit_logs
            USING (tenant_id = current_setting('app.tenant_id', true)::uuid);
        ");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "audit_logs", schema: "app");
    }
}
