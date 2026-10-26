using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceEventTypes2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IntervalMonthsOverride",
                table: "MaintenanceActivityAssignments",
                newName: "IntervalValue");

            migrationBuilder.RenameColumn(
                name: "IntervalHoursOverride",
                table: "MaintenanceActivityAssignments",
                newName: "IntervalUnitId");

            migrationBuilder.RenameColumn(
                name: "IntervalDaysOverride",
                table: "MaintenanceActivityAssignments",
                newName: "IntervalCycles");

            migrationBuilder.RenameColumn(
                name: "IntervalCyclesOverride",
                table: "MaintenanceActivityAssignments",
                newName: "EventTypeId");

            migrationBuilder.AlterColumn<bool>(
                name: "IsOverridden",
                table: "MaintenanceActivityAssignments",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "ConditionCriteria",
                table: "MaintenanceActivityAssignments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "IntervalOperatingHours",
                table: "MaintenanceActivityAssignments",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TriggerTypeId",
                table: "MaintenanceActivityAssignments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_EventTypeId",
                table: "MaintenanceActivityAssignments",
                column: "EventTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityAssignments_MaintenanceEventTypes_EventTypeId",
                table: "MaintenanceActivityAssignments",
                column: "EventTypeId",
                principalTable: "MaintenanceEventTypes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityAssignments_MaintenanceEventTypes_EventTypeId",
                table: "MaintenanceActivityAssignments");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivityAssignments_EventTypeId",
                table: "MaintenanceActivityAssignments");

            migrationBuilder.DropColumn(
                name: "ConditionCriteria",
                table: "MaintenanceActivityAssignments");

            migrationBuilder.DropColumn(
                name: "IntervalOperatingHours",
                table: "MaintenanceActivityAssignments");

            migrationBuilder.DropColumn(
                name: "TriggerTypeId",
                table: "MaintenanceActivityAssignments");

            migrationBuilder.RenameColumn(
                name: "IntervalValue",
                table: "MaintenanceActivityAssignments",
                newName: "IntervalMonthsOverride");

            migrationBuilder.RenameColumn(
                name: "IntervalUnitId",
                table: "MaintenanceActivityAssignments",
                newName: "IntervalHoursOverride");

            migrationBuilder.RenameColumn(
                name: "IntervalCycles",
                table: "MaintenanceActivityAssignments",
                newName: "IntervalDaysOverride");

            migrationBuilder.RenameColumn(
                name: "EventTypeId",
                table: "MaintenanceActivityAssignments",
                newName: "IntervalCyclesOverride");

            migrationBuilder.AlterColumn<bool>(
                name: "IsOverridden",
                table: "MaintenanceActivityAssignments",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);
        }
    }
}
