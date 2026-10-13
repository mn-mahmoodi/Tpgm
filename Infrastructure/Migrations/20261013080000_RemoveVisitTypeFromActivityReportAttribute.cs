using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <summary>
    /// حذف ستون VisitTypeId از ActivityReportAttributes:
    /// بازدیدها از این پس فقط از طریق MaintenanceActivityId و ActivityTypeId
    /// فعالیت نگهداری متصل (5613 = Visit) تعریف می‌شوند.
    /// (مایگریشن دستی — مدل EF از قبل پاک شده بود ولی ستون در دیتابیس باقی مانده بود)
    /// </summary>
    public partial class RemoveVisitTypeFromActivityReportAttribute : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReportAttributes_SystemEnums_VisitTypeId",
                table: "ActivityReportAttributes");

            migrationBuilder.DropIndex(
                name: "IX_ActivityReportAttributes_VisitTypeId",
                table: "ActivityReportAttributes");

            migrationBuilder.DropColumn(
                name: "VisitTypeId",
                table: "ActivityReportAttributes");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VisitTypeId",
                table: "ActivityReportAttributes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributes_VisitTypeId",
                table: "ActivityReportAttributes",
                column: "VisitTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributes_SystemEnums_VisitTypeId",
                table: "ActivityReportAttributes",
                column: "VisitTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
