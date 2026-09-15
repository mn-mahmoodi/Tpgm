using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMealCountAndOutsideCallsToOperationReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MealCount",
                table: "OperationReports");

            migrationBuilder.DropColumn(
                name: "OutsideCalls",
                table: "OperationReports");
        }
    }
}
