using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DynamicOperationReport02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportItems_SystemEnums_FuelTypeId",
                table: "OperationReportItems");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportItems_FuelTypeId",
                table: "OperationReportItems");

            migrationBuilder.DropColumn(
                name: "MealCount",
                table: "OperationReports");

            migrationBuilder.DropColumn(
                name: "OutsideCalls",
                table: "OperationReports");

            migrationBuilder.DropColumn(
                name: "FuelTypeId",
                table: "OperationReportItems");

            migrationBuilder.DropColumn(
                name: "IsCommonSteamActive",
                table: "OperationReportItems");

            migrationBuilder.DropColumn(
                name: "ProductionMW",
                table: "OperationReportItems");

            migrationBuilder.DropColumn(
                name: "SootBlowerAirHeaterDone",
                table: "OperationReportItems");

            migrationBuilder.DropColumn(
                name: "SootBlowerFurnaceDone",
                table: "OperationReportItems");

            migrationBuilder.DropColumn(
                name: "SootBlowerNote",
                table: "OperationReportItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MealCount",
                table: "OperationReports",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OutsideCalls",
                table: "OperationReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FuelTypeId",
                table: "OperationReportItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsCommonSteamActive",
                table: "OperationReportItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "ProductionMW",
                table: "OperationReportItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "SootBlowerAirHeaterDone",
                table: "OperationReportItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SootBlowerFurnaceDone",
                table: "OperationReportItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SootBlowerNote",
                table: "OperationReportItems",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportItems_FuelTypeId",
                table: "OperationReportItems",
                column: "FuelTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportItems_SystemEnums_FuelTypeId",
                table: "OperationReportItems",
                column: "FuelTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
