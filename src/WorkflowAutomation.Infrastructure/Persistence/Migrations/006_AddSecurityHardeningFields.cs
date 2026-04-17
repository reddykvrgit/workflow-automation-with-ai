namespace WorkflowAutomation.Infrastructure.Persistence.Migrations;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

[DbContext(typeof(WorkflowAutomation.Infrastructure.Persistence.AppDbContext))]
[Migration("20260406000006_AddSecurityHardeningFields")]
public partial class AddSecurityHardeningFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Add security hardening fields to users table
        migrationBuilder.AddColumn<int>(
            name: "failed_login_attempts",
            schema: "app",
            table: "users",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTime>(
            name: "lockout_end_time",
            schema: "app",
            table: "users",
            type: "timestamp with time zone",
            nullable: true);

        // Create indexes for performance
        migrationBuilder.CreateIndex(
            name: "ix_user_failed_login_attempts",
            schema: "app",
            table: "users",
            column: "failed_login_attempts");

        migrationBuilder.CreateIndex(
            name: "ix_user_lockout_end_time",
            schema: "app",
            table: "users",
            column: "lockout_end_time");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Remove the indexes
        migrationBuilder.DropIndex(
            name: "ix_user_failed_login_attempts",
            schema: "app",
            table: "users");

        migrationBuilder.DropIndex(
            name: "ix_user_lockout_end_time",
            schema: "app",
            table: "users");

        // Remove the columns
        migrationBuilder.DropColumn(
            name: "failed_login_attempts",
            schema: "app",
            table: "users");

        migrationBuilder.DropColumn(
            name: "lockout_end_time",
            schema: "app",
            table: "users");
    }
}
