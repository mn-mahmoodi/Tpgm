using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceActivity3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TaskTypeId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "SystemEnums",
                columns: new[] { "Id", "BadgeColor", "Code", "Color", "CreateDate", "CreatedBy", "Description", "DisplayOrder", "Icon", "IsActive", "IsDeleted", "IsSystem", "LocalizationKey", "Metadata", "ModifiedBy", "ModifyDate", "Name", "ParentId", "Title" },
                values: new object[,]
                {
                    { 5920, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 509, null, true, false, true, null, null, null, null, "MaintenanceTaskType", null, "نوع کار اجرایی" },
                    { 5921, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "VisualInspection", 5920, "بازرسی بصری" },
                    { 5922, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "OilChange", 5920, "تعویض روغن" },
                    { 5923, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Greasing", 5920, "روغن‌کاری" },
                    { 5924, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Cleaning", 5920, "تمیزکاری" },
                    { 5925, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "FilterReplacement", 5920, "تعویض فیلتر" },
                    { 5926, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "BeltReplacement", 5920, "تعویض تسمه" },
                    { 5927, null, 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 7, null, true, false, true, null, null, null, null, "Calibration", 5920, "کالیبراسیون" },
                    { 5928, null, 8, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 8, null, true, false, true, null, null, null, null, "Alignment", 5920, "بالانس و تراز" },
                    { 5929, null, 9, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 9, null, true, false, true, null, null, null, null, "Tightening", 5920, "سفت‌کاری" },
                    { 5930, null, 10, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 10, null, true, false, true, null, null, null, null, "LeakTest", 5920, "تست نشتی" },
                    { 5931, null, 11, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 11, null, true, false, true, null, null, null, null, "Sampling", 5920, "نمونه‌برداری" },
                    { 5932, null, 12, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 12, null, true, false, true, null, null, null, null, "Overhaul", 5920, "اورهال" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_TaskTypeId",
                table: "MaintenanceActivities",
                column: "TaskTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_TaskTypeId",
                table: "MaintenanceActivities",
                column: "TaskTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_TaskTypeId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_TaskTypeId",
                table: "MaintenanceActivities");

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5921);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5922);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5923);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5924);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5925);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5926);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5927);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5928);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5929);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5930);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5931);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5932);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5920);

            migrationBuilder.DropColumn(
                name: "TaskTypeId",
                table: "MaintenanceActivities");
        }
    }
}
