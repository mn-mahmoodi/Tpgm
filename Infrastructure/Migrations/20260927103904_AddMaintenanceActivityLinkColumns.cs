using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceActivityLinkColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaintenanceActivityId",
                table: "WorkOrderTasks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaintenanceActivityId",
                table: "ReportActivityDefinitions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_MaintenanceActivityId",
                table: "WorkOrderTasks",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityDefinitions_MaintenanceActivityId",
                table: "ReportActivityDefinitions",
                column: "MaintenanceActivityId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportActivityDefinitions_MaintenanceActivities_MaintenanceActivityId",
                table: "ReportActivityDefinitions",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrderTasks_MaintenanceActivities_MaintenanceActivityId",
                table: "WorkOrderTasks",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportActivityDefinitions_MaintenanceActivities_MaintenanceActivityId",
                table: "ReportActivityDefinitions");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrderTasks_MaintenanceActivities_MaintenanceActivityId",
                table: "WorkOrderTasks");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrderTasks_MaintenanceActivityId",
                table: "WorkOrderTasks");

            migrationBuilder.DropIndex(
                name: "IX_ReportActivityDefinitions_MaintenanceActivityId",
                table: "ReportActivityDefinitions");

            migrationBuilder.DropColumn(
                name: "MaintenanceActivityId",
                table: "WorkOrderTasks");

            migrationBuilder.DropColumn(
                name: "MaintenanceActivityId",
                table: "ReportActivityDefinitions");
        }
    }
}
