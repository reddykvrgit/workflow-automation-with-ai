namespace WorkflowAutomation.Infrastructure.Persistence.Migrations;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

/// <summary>
/// Migration 003: Add Users + RBAC (Roles, Teams, and role assignments)
/// </summary>
#nullable disable
[DbContext(typeof(WorkflowAutomation.Infrastructure.Persistence.AppDbContext))]
[Migration("20260403000003_AddUsersAndRBAC")]
public partial class Migration003_AddUsersAndRBAC : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Create roles table with RLS
        migrationBuilder.CreateTable(
            name: "roles",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                role_type = table.Column<int>(type: "integer", nullable: false),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                permissions = table.Column<long>(type: "bigint", nullable: false),
                is_built_in = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                user_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_roles", x => x.id);
                table.ForeignKey(
                    name: "fk_roles_tenants_tenant_id",
                    column: x => x.tenant_id,
                    principalSchema: "app",
                    principalTable: "tenants",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        // Create teams table with RLS
        migrationBuilder.CreateTable(
            name: "teams",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                parent_team_id = table.Column<Guid>(type: "uuid", nullable: true),
                team_lead_id = table.Column<Guid>(type: "uuid", nullable: true),
                member_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_teams", x => x.id);
                table.ForeignKey(
                    name: "fk_teams_tenants_tenant_id",
                    column: x => x.tenant_id,
                    principalSchema: "app",
                    principalTable: "tenants",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_teams_teams_parent_team_id",
                    column: x => x.parent_team_id,
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        // Create user_roles table (not RLS, but scoped by business logic)
        migrationBuilder.CreateTable(
            name: "user_roles",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_roles", x => x.id);
                table.ForeignKey(
                    name: "fk_user_roles_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_user_roles_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "app",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        // Create user_teams table (not RLS, scoped by business logic)
        migrationBuilder.CreateTable(
            name: "user_teams",
            schema: "app",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                team_id = table.Column<Guid>(type: "uuid", nullable: false),
                team_role_id = table.Column<Guid>(type: "uuid", nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_teams", x => x.id);
                table.ForeignKey(
                    name: "fk_user_teams_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "app",
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_user_teams_teams_team_id",
                    column: x => x.team_id,
                    principalSchema: "app",
                    principalTable: "teams",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        // Create unique indexes
        migrationBuilder.CreateIndex(
            name: "uk_role_tenant_name",
            schema: "app",
            table: "roles",
            columns: new[] { "tenant_id", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_role_is_active",
            schema: "app",
            table: "roles",
            column: "is_active");

        migrationBuilder.CreateIndex(
            name: "ix_role_created_at",
            schema: "app",
            table: "roles",
            column: "created_at");

        migrationBuilder.CreateIndex(
            name: "uk_team_tenant_slug",
            schema: "app",
            table: "teams",
            columns: new[] { "tenant_id", "slug" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_team_parent_id",
            schema: "app",
            table: "teams",
            column: "parent_team_id");

        migrationBuilder.CreateIndex(
            name: "ix_team_is_active",
            schema: "app",
            table: "teams",
            column: "is_active");

        migrationBuilder.CreateIndex(
            name: "uk_user_role",
            schema: "app",
            table: "user_roles",
            columns: new[] { "user_id", "role_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_role_role_id",
            schema: "app",
            table: "user_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_role_is_active",
            schema: "app",
            table: "user_roles",
            column: "is_active");

        migrationBuilder.CreateIndex(
            name: "uk_user_team",
            schema: "app",
            table: "user_teams",
            columns: new[] { "user_id", "team_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_team_team_id",
            schema: "app",
            table: "user_teams",
            column: "team_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_team_is_active",
            schema: "app",
            table: "user_teams",
            column: "is_active");

        // Enable RLS on roles and teams tables
        migrationBuilder.Sql(@"
            ALTER TABLE app.roles ENABLE ROW LEVEL SECURITY;
            CREATE POLICY roles_tenant_isolation ON app.roles
                USING (tenant_id = current_setting('app.tenant_id')::uuid);

            ALTER TABLE app.teams ENABLE ROW LEVEL SECURITY;
            CREATE POLICY teams_tenant_isolation ON app.teams
                USING (tenant_id = current_setting('app.tenant_id')::uuid);
        ");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "user_teams",
            schema: "app");

        migrationBuilder.DropTable(
            name: "user_roles",
            schema: "app");

        migrationBuilder.DropTable(
            name: "teams",
            schema: "app");

        migrationBuilder.DropTable(
            name: "roles",
            schema: "app");
    }
}
