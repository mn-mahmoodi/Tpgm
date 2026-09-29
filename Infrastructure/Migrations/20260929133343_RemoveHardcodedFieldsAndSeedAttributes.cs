using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveHardcodedFieldsAndSeedAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MaintenanceActivities",
                columns: new[] { "Id", "AcceptanceCriteria", "ActivityCode", "ActivityTypeId", "AssetId", "CatalogCategoryId", "CatalogId", "ConditionCriteria", "Consumables", "CreateDate", "CreatedBy", "CrewSize", "CriticalityId", "Description", "EstimatedDurationMinutes", "ExecutionLevelId", "HSENotes", "IntervalCycles", "IntervalDays", "IntervalHours", "IntervalMonths", "IsActive", "IsDeleted", "IsInherited", "IsOverridden", "IsolationNotes", "MaintenanceScheduleId", "MeasuringInstruments", "ModifiedBy", "ModifyDate", "Name", "ProcedureSteps", "ReferenceDocument", "RequiredPPE", "RequiredSkillLevelId", "RequiredTools", "RequiresConfinedSpacePermit", "RequiresElectricalIsolation", "RequiresElectricalIsolationPermit", "RequiresExcavationPermit", "RequiresFireWatch", "RequiresGasTesting", "RequiresHeightPermit", "RequiresHotWorkPermit", "RequiresJSA", "RequiresLiftingPermit", "RequiresMechanicalIsolation", "RequiresProcessIsolation", "RequiresRadiographyPermit", "RequiresRescuePlan", "RequiresSimulation", "RequiresStandbyPerson", "RiskLevelId", "SortOrder", "SourceActivityId", "SpareParts", "SpecialTools", "TaskTypeId", "TriggerTypeId" },
                values: new object[,]
                {
                    { 9001, null, "SOOT-FURNACE", 5613, null, null, null, null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, null, "عملیات سوت‌بلوئر (تمیزکاری) کوره با بخار", 30, null, null, null, null, null, null, true, false, false, false, null, null, null, null, null, "تمیزکاری سوت‌بلوئر کوره", null, null, null, null, null, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, null, 1, null, null, null, null, null },
                    { 9002, null, "SOOT-AIR-HEATER", 5613, null, null, null, null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, null, "عملیات سوت‌بلوئر (تمیزکاری) ایرهیتر با بخار", 30, null, null, null, null, null, null, true, false, false, false, null, null, null, null, null, "تمیزکاری سوت‌بلوئر ایرهیتر", null, null, null, null, null, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, null, 2, null, null, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "OperationReportTypes",
                columns: new[] { "Id", "CreateDate", "CreatedBy", "DepartmentId", "Description", "DisplayOrder", "Icon", "IsActive", "IsDeleted", "ModifiedBy", "ModifyDate", "PermissionId", "RequiresApproval", "Title", "TypeKey" },
                values: new object[] { 9001, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, "گزارش روزانه شیفت بهره‌برداری نیروگاه", 1, "📋", true, false, null, null, null, true, "گزارش روزانه بهره‌برداری", "OperationDaily" });

            migrationBuilder.InsertData(
                table: "OperationReportAttributes",
                columns: new[] { "Id", "AllowMultipleValues", "AllowedStatusId", "AssetId", "AttributeKey", "CreateDate", "CreatedBy", "DefaultValue", "DepartmentId", "Description", "DisplayGroup", "DisplayOrder", "EnumTypeName", "FieldTypeId", "HelpText", "Icon", "IsActive", "IsDeleted", "IsReadOnly", "IsRequired", "MaintenanceActivityId", "MaxLength", "MaxValue", "MinValue", "ModifiedBy", "ModifyDate", "NumericFieldLabel", "NumericFieldUnit", "Placeholder", "Remarks", "ReportTypeId", "RequirementTypeId", "RequiresDoer", "RequiresDuration", "RequiresNote", "RequiresNumericValue", "RequiresPerformedFlag", "RequiresTime", "ScopeId", "Step", "Title", "Unit", "UnitNumber", "VisibilityConditionJson", "VisitTypeId" },
                values: new object[,]
                {
                    { 10001, false, null, null, "MealCount", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "0", null, "تعداد وعده غذای مصرفی در طول شیفت", null, 1, null, 7111, null, "🍽️", true, false, false, false, null, null, null, null, null, null, null, null, "0", null, 9001, 7011, false, false, false, false, false, false, 7211, null, "تعداد غذای مصرفی شیفت", null, null, null, null },
                    { 10002, false, null, null, "OutsideCalls", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, null, "شماره تلفن، نام شخص و موضوع تماس خارج از ساعت اداری", null, 2, null, 7113, null, "📞", true, false, false, false, null, null, null, null, null, null, null, null, "شماره تلفن، نام شخص، موضوع تماس ...", null, 9001, 7011, false, false, false, false, false, false, 7211, null, "تماس‌های تلفنی خارج از ساعت اداری", null, null, null, null },
                    { 10003, false, null, null, "ProductionMW", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "0", null, "میزان تولید لحظه‌ای واحد", null, 1, null, 7111, null, "⚡", true, false, false, false, null, null, 1000m, 0m, null, null, null, null, "مقدار تولید", null, 9001, 7011, false, false, false, false, false, false, 7212, 0.5m, "میزان تولید", "MW", null, null, null },
                    { 10004, false, null, null, "FuelTypeId", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, null, "نوع سوخت مصرفی واحد", null, 2, "FuelType", 7117, null, "⛽", true, false, false, false, null, null, null, null, null, null, null, null, null, null, 9001, 7011, false, false, false, false, false, false, 7212, null, "نوع سوخت", null, null, null, null },
                    { 10005, false, null, null, "IsCommonSteamActive", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, "false", null, "آیا بخار مشترک فعال است؟", null, 3, null, 7114, null, "♨️", true, false, false, false, null, null, null, null, null, null, null, null, null, null, 9001, 7011, false, false, false, false, false, false, 7212, null, "بخار مشترک فعال", null, null, null, null },
                    { 10006, false, null, null, "SootBlowerFurnace", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, null, "انجام عملیات سوت‌بلوئر کوره", null, 4, null, null, null, "🧹", true, false, false, false, 9001, null, null, null, null, null, null, null, null, null, 9001, 7012, false, false, true, false, true, false, 7212, null, "سوت‌بلوئر کوره", null, null, null, null },
                    { 10007, false, null, null, "SootBlowerAirHeater", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, null, "انجام عملیات سوت‌بلوئر ایرهیتر", null, 5, null, null, null, "🧹", true, false, false, false, 9002, null, null, null, null, null, null, null, null, null, 9001, 7012, false, false, true, false, true, false, 7212, null, "سوت‌بلوئر ایرهیتر", null, null, null, null },
                    { 10008, false, null, null, "SootBlowerNote", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, null, "زمان اجرا، فشار بخار، نقاط انجام شده، نکات مهم", null, 6, null, 7113, null, "📝", true, false, false, false, null, null, null, null, null, null, null, null, "زمان اجرا، فشار بخار، نقاط انجام شده، نکات مهم ...", null, 9001, 7011, false, false, false, false, false, false, 7212, null, "توضیحات سوت‌بلوئر", null, null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10001);

            migrationBuilder.DeleteData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10002);

            migrationBuilder.DeleteData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10003);

            migrationBuilder.DeleteData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10004);

            migrationBuilder.DeleteData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10005);

            migrationBuilder.DeleteData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10006);

            migrationBuilder.DeleteData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10007);

            migrationBuilder.DeleteData(
                table: "OperationReportAttributes",
                keyColumn: "Id",
                keyValue: 10008);

            migrationBuilder.DeleteData(
                table: "MaintenanceActivities",
                keyColumn: "Id",
                keyValue: 9001);

            migrationBuilder.DeleteData(
                table: "MaintenanceActivities",
                keyColumn: "Id",
                keyValue: 9002);

            migrationBuilder.DeleteData(
                table: "OperationReportTypes",
                keyColumn: "Id",
                keyValue: 9001);
        }
    }
}
