namespace WorkflowAutomation.Infrastructure.Persistence.Migrations;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

[DbContext(typeof(WorkflowAutomation.Infrastructure.Persistence.AppDbContext))]
[Migration("20260402000002_AddUsersAndAuth")]
public partial class AddUsersAndAuth : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Create users table
        migrationBuilder.CreateTable(
            name: "users",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                last_login_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
                table.ForeignKey(
                    name: "fk_users_tenants_tenant_id",
                    column: x => x.tenant_id,
                    principalSchema: "app",
                    principalTable: "tenants",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        // Create refresh_tokens table
        migrationBuilder.CreateTable(
            name: "refresh_tokens",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                token_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                is_revoked = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_refresh_tokens", x => x.id);
                table.ForeignKey(
                    name: "fk_refresh_tokens_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Create indexes
        migrationBuilder.CreateIndex(
            name: "uk_user_tenant_email",
            schema: "app",
            table: "users",
            columns: new[] { "tenant_id", "email" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_is_active",
            schema: "app",
            table: "users",
            column: "is_active");

        migrationBuilder.CreateIndex(
            name: "ix_user_created_at",
            schema: "app",
            table: "users",
            column: "created_at");

        migrationBuilder.CreateIndex(
            name: "ix_refresh_token_user_id",
            schema: "app",
            table: "refresh_tokens",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_refresh_token_expires_at",
            schema: "app",
            table: "refresh_tokens",
            column: "expires_at");

        migrationBuilder.CreateIndex(
            name: "ix_refresh_token_is_revoked",
            schema: "app",
            table: "refresh_tokens",
            column: "is_revoked");

        // Enable RLS on users table
        migrationBuilder.Sql(
            @"ALTER TABLE app.users ENABLE ROW LEVEL SECURITY;
              
              CREATE POLICY user_tenant_isolation ON app.users
              FOR ALL
              USING (tenant_id = app.current_tenant_id())
              WITH CHECK (tenant_id = app.current_tenant_id());"
        );

        // Enable RLS on refresh_tokens table
        // Note: refresh_tokens don't have tenant_id directly, need to join with users
        migrationBuilder.Sql(
            @"ALTER TABLE app.refresh_tokens ENABLE ROW LEVEL SECURITY;
              
              -- For refresh_tokens, we allow access if the associated user is in the current tenant
              CREATE POLICY refresh_token_tenant_isolation ON app.refresh_tokens
              FOR ALL
              USING (user_id IN (SELECT id FROM app.users WHERE tenant_id = app.current_tenant_id()))
              WITH CHECK (user_id IN (SELECT id FROM app.users WHERE tenant_id = app.current_tenant_id()));"
        );
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "refresh_tokens", schema: "app");
        migrationBuilder.DropTable(name: "users", schema: "app");
    }
}
