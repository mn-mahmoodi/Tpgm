using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeMaintenanceActivityAssignmentTriggerType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TriggerTypeId",
                table: "MaintenanceActivityAssignments");

            migrationBuilder.AddColumn<short>(
                name: "TriggerType",
                table: "MaintenanceActivityAssignments",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TriggerType",
                table: "MaintenanceActivityAssignments");

            migrationBuilder.AddColumn<int>(
                name: "TriggerTypeId",
                table: "MaintenanceActivityAssignments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
