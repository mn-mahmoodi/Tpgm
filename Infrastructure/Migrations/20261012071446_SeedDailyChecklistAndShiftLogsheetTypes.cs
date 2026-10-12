using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDailyChecklistAndShiftLogsheetTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ActivityReportAttributes",
                columns: new[] { "Id", "AllowMultipleValues", "AllowedStatusId", "AssetId", "AttributeKey", "CreateDate", "CreatedBy", "DefaultValue", "DepartmentId", "Description", "EnumTypeName", "FieldTypeId", "HelpText", "Icon", "IsDeleted", "IsReadOnly", "IsRequired", "MaintenanceActivityId", "MaxLength", "MaxValue", "MinValue", "ModifiedBy", "ModifyDate", "NumericFieldLabel", "NumericFieldUnit", "Placeholder", "RequirementTypeId", "RequiresDoer", "RequiresDuration", "RequiresNote", "RequiresNumericValue", "RequiresPerformedFlag", "RequiresTime", "Step", "Title", "Unit", "UnitNumber" },
                values: new object[,]
                {
                    { 10101, false, null, null, "DailyChecklist_BoilerPressure", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "0", null, "فشار بخار دیگ در حالت عادی", null, 7111, null, "🔧", false, false, false, null, null, 200m, 0m, null, null, null, null, "فشار دیگ", 7011, false, false, false, false, false, false, 0.1m, "فشار دیگ", "bar", null },
                    { 10102, false, null, null, "DailyChecklist_OilTemperature", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "0", null, "دمای روغن یاتاقان‌ها", null, 7111, null, "🌡️", false, false, false, null, null, 150m, 0m, null, null, null, null, "دمای روغن", 7011, false, false, false, false, false, false, 0.5m, "دمای روغن", "°C", null },
                    { 10103, false, null, null, "DailyChecklist_WaterLevel", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "0", null, "سطح آب در منبع/دی‌ریتور", null, 7111, null, "💧", false, false, false, null, null, 100m, 0m, null, null, null, null, "سطح آب", 7011, false, false, false, false, false, false, 1m, "سطح آب", "%", null },
                    { 10104, false, null, null, "ShiftLogsheet_FuelConsumption", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "0", null, "مصرف سوخت در طول شیفت", null, 7111, null, "⛽", false, false, false, null, null, null, 0m, null, null, null, null, "مصرف سوخت", 7011, false, false, false, false, false, false, 1m, "مصرف سوخت", "لیتر", null },
                    { 10105, false, null, null, "ShiftLogsheet_EnergyProduction", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "0", null, "انرژی تولیدشده در طول شیفت", null, 7111, null, "⚡", false, false, false, null, null, null, 0m, null, null, null, null, "تولید انرژی", 7011, false, false, false, false, false, false, 0.1m, "تولید انرژی", "MWh", null },
                    { 10106, false, null, null, "ShiftLogsheet_ShiftNotes", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, null, "توضیحات و رویدادهای مهم شیفت", null, 7113, null, "📝", false, false, false, null, null, null, null, null, null, null, null, "توضیحات شیفت ...", 7011, false, false, false, false, false, false, null, "توضیحات شیفت", null, null }
                });

            migrationBuilder.InsertData(
                table: "ActivityReportTypes",
                columns: new[] { "Id", "CreateDate", "CreatedBy", "DepartmentId", "Description", "DisplayOrder", "Icon", "IsActive", "IsDeleted", "ModifiedBy", "ModifyDate", "PermissionId", "RequiresApproval", "Title", "TypeKey" },
                values: new object[,]
                {
                    { 9101, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, "چک‌لیست بازرسی روزانه تجهیزات (جایگزین موجودیت‌های حذف‌شدهٔ Checklist)", 10, "✅", true, false, null, null, null, true, "چک‌لیست روزانه", "DailyChecklist" },
                    { 9102, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, "لاگ‌شیت ثبت پارامترهای شیفت (مصرف سوخت، تولید انرژی، توضیحات)", 11, "📒", true, false, null, null, null, false, "لاگ‌شیت شیفت", "ShiftLogsheet" }
                });

            migrationBuilder.InsertData(
                table: "ActivityReportAttributeAssignments",
                columns: new[] { "Id", "AttributeId", "CreateDate", "CreatedBy", "DisplayGroup", "DisplayOrder", "GridBreakBefore", "GridCols", "GridMobileFullWidth", "GridOrder", "GridRows", "IsActive", "IsDeleted", "ModifiedBy", "ModifyDate", "Remarks", "ReportTypeId", "ScopeId", "VisibilityConditionJson" },
                values: new object[,]
                {
                    { 101, 10101, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "پارامترهای دیگ", 1, false, 4, true, 1, 1, true, false, null, null, null, 9101, 7211, null },
                    { 102, 10102, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "پارامترهای دیگ", 2, false, 4, true, 2, 1, true, false, null, null, null, 9101, 7211, null },
                    { 103, 10103, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "پارامترهای دیگ", 3, false, 4, true, 3, 1, true, false, null, null, null, 9101, 7211, null },
                    { 104, 10104, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "پارامترهای شیفت", 1, false, 4, true, 1, 1, true, false, null, null, null, 9102, 7211, null },
                    { 105, 10105, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "پارامترهای شیفت", 2, false, 4, true, 2, 1, true, false, null, null, null, 9102, 7211, null },
                    { 106, 10106, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "خلاصه شیفت", 3, false, 6, true, 3, 2, true, false, null, null, null, 9102, 7211, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ActivityReportAttributeAssignments",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributeAssignments",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributeAssignments",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributeAssignments",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributeAssignments",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributeAssignments",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributes",
                keyColumn: "Id",
                keyValue: 10101);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributes",
                keyColumn: "Id",
                keyValue: 10102);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributes",
                keyColumn: "Id",
                keyValue: 10103);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributes",
                keyColumn: "Id",
                keyValue: 10104);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributes",
                keyColumn: "Id",
                keyValue: 10105);

            migrationBuilder.DeleteData(
                table: "ActivityReportAttributes",
                keyColumn: "Id",
                keyValue: 10106);

            migrationBuilder.DeleteData(
                table: "ActivityReportTypes",
                keyColumn: "Id",
                keyValue: 9101);

            migrationBuilder.DeleteData(
                table: "ActivityReportTypes",
                keyColumn: "Id",
                keyValue: 9102);
        }
    }
}
