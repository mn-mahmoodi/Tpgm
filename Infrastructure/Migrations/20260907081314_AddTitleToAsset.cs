using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTitleToAsset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.AlterColumn<int>(
                name: "VisitTypeId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                table: "OperationReportAttributes",
                column: "VisitTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Assets");

            migrationBuilder.AlterColumn<int>(
                name: "VisitTypeId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                table: "OperationReportAttributes",
                column: "VisitTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
