using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGridLayoutFieldsToOperationReportAttribute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "GridBreakBefore",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "GridCols",
                table: "OperationReportAttributes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "GridMobileFullWidth",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "GridOrder",
                table: "OperationReportAttributes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GridRows",
                table: "OperationReportAttributes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10001,
                columns: new[] { "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows" },
                values: new object[] { false, 6, true, 0, 1 });

            migrationBuilder.UpdateData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10002,
                columns: new[] { "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows" },
                values: new object[] { false, 6, true, 0, 1 });

            migrationBuilder.UpdateData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10003,
                columns: new[] { "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows" },
                values: new object[] { false, 6, true, 0, 1 });

            migrationBuilder.UpdateData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10004,
                columns: new[] { "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows" },
                values: new object[] { false, 6, true, 0, 1 });

            migrationBuilder.UpdateData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10005,
                columns: new[] { "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows" },
                values: new object[] { false, 6, true, 0, 1 });

            migrationBuilder.UpdateData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10006,
                columns: new[] { "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows" },
                values: new object[] { false, 6, true, 0, 1 });

            migrationBuilder.UpdateData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10007,
                columns: new[] { "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows" },
                values: new object[] { false, 6, true, 0, 1 });

            migrationBuilder.UpdateData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10008,
                columns: new[] { "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows" },
                values: new object[] { false, 6, true, 0, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GridBreakBefore",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "GridCols",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "GridMobileFullWidth",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "GridOrder",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "GridRows",
                table: "OperationReportAttributes");
        }
    }
}
