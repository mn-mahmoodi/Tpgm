using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorOperationReportSystemFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReportAttributes_OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_Assets_AssetId",
                table: "OperationReportAttributes");

            migrationBuilder.RenameColumn(
                name: "OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                newName: "AttributeId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceActivityResults_OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                newName: "IX_MaintenanceActivityResults_AttributeId");

            migrationBuilder.CreateTable(
                name: "AssetStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PreviousStatusId = table.Column<int>(type: "int", nullable: true),
                    ChangeSourceTypeId = table.Column<int>(type: "int", nullable: false),
                    SourceId = table.Column<int>(type: "int", nullable: true),
                    OperationReportId = table.Column<int>(type: "int", nullable: true),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    AttributeId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangedById = table.Column<int>(type: "int", nullable: true),
                    AssetTransactionEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_AssetTransactions_AssetTransactionEntityId",
                        column: x => x.AssetTransactionEntityId,
                        principalTable: "AssetTransactions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetStatuses_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_OperationReportAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "OperationReportAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetStatuses_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetStatuses_SystemEnums_ChangeSourceTypeId",
                        column: x => x.ChangeSourceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_SystemEnums_PreviousStatusId",
                        column: x => x.PreviousStatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_Users_ChangedById",
                        column: x => x.ChangedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "SystemEnums",
                columns: new[] { "Id", "BadgeColor", "Code", "Color", "CreateDate", "CreatedBy", "Description", "DisplayOrder", "Icon", "IsActive", "IsDeleted", "IsSystem", "LocalizationKey", "Metadata", "ModifiedBy", "ModifyDate", "Name", "ParentId", "Title" },
                values: new object[,]
                {
                    { 7001, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 700, null, true, false, true, null, null, null, null, "ReportRequirementType", null, "نوع نیازمندی گزارش" },
                    { 7101, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 701, null, true, false, true, null, null, null, null, "ReportFieldType", null, "نوع فیلد گزارش" },
                    { 7201, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 702, null, true, false, true, null, null, null, null, "ReportFieldScope", null, "دامنه فیلد" },
                    { 7301, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 703, null, true, false, true, null, null, null, null, "AssetStatusChangeSource", null, "منبع تغییر وضعیت دارایی" },
                    { 7401, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 704, null, true, false, true, null, null, null, null, "MaintenanceResultSourceType", null, "نوع منبع نتیجه فعالیت" },
                    { 7501, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 705, null, true, false, true, null, null, null, null, "MaintenanceResultStatus", null, "وضعیت نتیجه فعالیت" },
                    { 7011, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "ReportField", 7001, "فیلد پویا" },
                    { 7012, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "ReportActivity", 7001, "فعالیت" },
                    { 7013, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "GlobalEquipment", 7001, "تجهیز مشترک" },
                    { 7014, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "UnitEquipment", 7001, "تجهیز وابسته به واحد" },
                    { 7015, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "GlobalVisit", 7001, "بازدید مشترک" },
                    { 7016, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "UnitVisit", 7001, "بازدید وابسته به واحد" },
                    { 7111, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Number", 7101, "عددی" },
                    { 7112, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Text", 7101, "متن کوتاه" },
                    { 7113, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "TextArea", 7101, "متن بلند" },
                    { 7114, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Boolean", 7101, "بله/خیر" },
                    { 7115, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "Date", 7101, "تاریخ" },
                    { 7116, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "Time", 7101, "ساعت" },
                    { 7117, null, 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 7, null, true, false, true, null, null, null, null, "Select", 7101, "انتخابی" },
                    { 7118, null, 8, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 8, null, true, false, true, null, null, null, null, "MultiSelect", 7101, "چندانتخابی" },
                    { 7211, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "ReportLevel", 7201, "سطح گزارش" },
                    { 7212, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "UnitLevel", 7201, "سطح واحد/بخش" },
                    { 7213, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "GlobalEquipment", 7201, "تجهیزات مشترک" },
                    { 7311, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "OperationReport", 7301, "گزارش بهره‌برداری" },
                    { 7312, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "WorkOrder", 7301, "دستور کار" },
                    { 7313, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Borrow", 7301, "امانت" },
                    { 7314, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Return", 7301, "بازگشت از امانت" },
                    { 7315, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "Transfer", 7301, "انتقال" },
                    { 7316, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "Disposal", 7301, "اسقاط" },
                    { 7317, null, 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 7, null, true, false, true, null, null, null, null, "ManualEntry", 7301, "ثبت دستی" },
                    { 7411, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "ReportActivity", 7401, "از گزارش بهره‌برداری (فعالیت)" },
                    { 7412, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "ReportInspection", 7401, "از گزارش بهره‌برداری (بازدید)" },
                    { 7413, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "WorkOrderTask", 7401, "از تسک دستور کار" },
                    { 7414, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "DirectEntry", 7401, "ثبت مستقیم" },
                    { 7511, null, 1, "#28a745", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Success", 7501, "موفق" },
                    { 7512, null, 2, "#dc3545", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Failed", 7501, "ناموفق" },
                    { 7513, null, 3, "#fd7e14", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "PartiallyCompleted", 7501, "نیمه‌کاره" },
                    { 7514, null, 4, "#ffc107", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Pending", 7501, "در انتظار بررسی" },
                    { 7515, null, 5, "#6c757d", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "Cancelled", 7501, "لغو شده" },
                    { 7516, null, 6, "#8b5cf6", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "Deferred", 7501, "به تعویق افتاده" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportTypes_PermissionId",
                table: "OperationReportTypes",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_AssetId_ChangedAt",
                table: "AssetStatuses",
                columns: new[] { "AssetId", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_AssetTransactionEntityId",
                table: "AssetStatuses",
                column: "AssetTransactionEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_AttributeId",
                table: "AssetStatuses",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ChangedById",
                table: "AssetStatuses",
                column: "ChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ChangeSourceTypeId_SourceId",
                table: "AssetStatuses",
                columns: new[] { "ChangeSourceTypeId", "SourceId" });

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_OperationReportId",
                table: "AssetStatuses",
                column: "OperationReportId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_OperationReportItemId",
                table: "AssetStatuses",
                column: "OperationReportItemId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_PreviousStatusId",
                table: "AssetStatuses",
                column: "PreviousStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_StatusId_ChangedAt",
                table: "AssetStatuses",
                columns: new[] { "StatusId", "ChangedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReportAttributes_AttributeId",
                table: "MaintenanceActivityResults",
                column: "AttributeId",
                principalTable: "OperationReportAttributes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_Assets_AssetId",
                table: "OperationReportAttributes",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportTypes_SystemClaims_PermissionId",
                table: "OperationReportTypes",
                column: "PermissionId",
                principalTable: "SystemClaims",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReportAttributes_AttributeId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_Assets_AssetId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportTypes_SystemClaims_PermissionId",
                table: "OperationReportTypes");

            migrationBuilder.DropTable(
                name: "AssetStatuses");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportTypes_PermissionId",
                table: "OperationReportTypes");

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7011);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7012);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7013);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7014);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7015);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7016);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7111);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7112);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7113);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7114);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7115);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7116);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7117);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7118);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7211);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7212);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7213);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7311);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7312);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7313);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7314);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7315);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7316);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7317);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7411);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7412);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7413);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7414);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7511);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7512);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7513);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7514);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7515);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7516);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7001);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7101);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7201);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7301);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7401);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7501);

            migrationBuilder.RenameColumn(
                name: "AttributeId",
                table: "MaintenanceActivityResults",
                newName: "OperationReportAttributeEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceActivityResults_AttributeId",
                table: "MaintenanceActivityResults",
                newName: "IX_MaintenanceActivityResults_OperationReportAttributeEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReportAttributes_OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                column: "OperationReportAttributeEntityId",
                principalTable: "OperationReportAttributes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_Assets_AssetId",
                table: "OperationReportAttributes",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
