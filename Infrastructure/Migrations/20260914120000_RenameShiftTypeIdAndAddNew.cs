using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameShiftTypeIdAndAddNew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename ShiftTypeId → ShiftId
            migrationBuilder.RenameColumn(
                name: "ShiftTypeId",
                table: "OperationReports",
                newName: "ShiftId");

            migrationBuilder.RenameIndex(
                name: "IX_OperationReports_ShiftTypeId",
                table: "OperationReports",
                newName: "IX_OperationReports_ShiftId");

            // Add new nullable ShiftTypeId for نوع شیفت
            migrationBuilder.AddColumn<int>(
                name: "ShiftTypeId",
                table: "OperationReports",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_ShiftTypeId",
                table: "OperationReports",
                column: "ShiftTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReports_SystemEnums_ShiftId",
                table: "OperationReports",
                column: "ShiftId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReports_SystemEnums_ShiftTypeId",
                table: "OperationReports",
                column: "ShiftTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OperationReports_SystemEnums_ShiftTypeId",
                table: "OperationReports");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReports_SystemEnums_ShiftId",
                table: "OperationReports");

            migrationBuilder.DropIndex(
                name: "IX_OperationReports_ShiftTypeId",
                table: "OperationReports");

            migrationBuilder.DropColumn(
                name: "ShiftTypeId",
                table: "OperationReports");

            migrationBuilder.RenameIndex(
                name: "IX_OperationReports_ShiftId",
                table: "OperationReports",
                newName: "IX_OperationReports_ShiftTypeId");

            migrationBuilder.RenameColumn(
                name: "ShiftId",
                table: "OperationReports",
                newName: "ShiftTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReports_SystemEnums_ShiftTypeId",
                table: "OperationReports",
                column: "ShiftTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
