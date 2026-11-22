using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteAttributeIdfromMaintenanceActivityResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReportAttributes_AttributeId",
                table: "MaintenanceActivityResults");

            migrationBuilder.RenameColumn(
                name: "AttributeId",
                table: "MaintenanceActivityResults",
                newName: "ActivityReportAttributeEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceActivityResults_AttributeId",
                table: "MaintenanceActivityResults",
                newName: "IX_MaintenanceActivityResults_ActivityReportAttributeEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReportAttributes_ActivityReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                column: "ActivityReportAttributeEntityId",
                principalTable: "ActivityReportAttributes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReportAttributes_ActivityReportAttributeEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.RenameColumn(
                name: "ActivityReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                newName: "AttributeId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceActivityResults_ActivityReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                newName: "IX_MaintenanceActivityResults_AttributeId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReportAttributes_AttributeId",
                table: "MaintenanceActivityResults",
                column: "AttributeId",
                principalTable: "ActivityReportAttributes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
