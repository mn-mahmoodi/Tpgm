using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorOperationReportToDynamicSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // پاک‌سازی ردیف‌های قدیمی جدول مشخصات (بدون AttributeKey و برای طراحی قدیمی)
            migrationBuilder.Sql("DELETE FROM [dbo].[OperationReportAttributes];");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_Users_PerformedById",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportItems_SystemEnums_FuelTypeId",
                table: "OperationReportItems");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrderTasks_MaintenanceActivities_MaintenanceActivityId",
                table: "WorkOrderTasks");

            migrationBuilder.DropTable(
                name: "EquipmentStatus");

            migrationBuilder.DropTable(
                name: "OperationVisits");

            migrationBuilder.DropTable(
                name: "ReportActivityResults");

            migrationBuilder.DropTable(
                name: "ReportFieldValues");

            migrationBuilder.DropTable(
                name: "ReportActivityDefinitions");

            migrationBuilder.DropTable(
                name: "ReportFieldDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportItems_FuelTypeId",
                table: "OperationReportItems");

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

            migrationBuilder.RenameColumn(
                name: "MealCount",
                table: "OperationReports",
                newName: "ReportTypeId");

            // مقادیر MealCount قدیمی معادل معتبری در OperationReportTypes ندارند
            migrationBuilder.Sql("UPDATE [dbo].[OperationReports] SET [ReportTypeId] = NULL WHERE [ReportTypeId] IS NOT NULL;");

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "OperationReports",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "OperationReportItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FloorNumber",
                table: "OperationReportItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowMultipleValues",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "AttributeKey",
                table: "OperationReportAttributes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DefaultValue",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "OperationReportAttributes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisplayGroup",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnumTypeName",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FieldTypeId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HelpText",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "OperationReportAttributes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReadOnly",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRequired",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MaintenanceActivityId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxLength",
                table: "OperationReportAttributes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxValue",
                table: "OperationReportAttributes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinValue",
                table: "OperationReportAttributes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumericFieldLabel",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumericFieldUnit",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Placeholder",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReportTypeId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresDoer",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresDuration",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresNote",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresNumericValue",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresPerformedFlag",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresTime",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ScopeId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Step",
                table: "OperationReportAttributes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "OperationReportAttributes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VisibilityConditionJson",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OperationReportEntityId",
                table: "MaintenanceActivityResults",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OperationReportItemEntityId",
                table: "MaintenanceActivityResults",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OperationReportAttributeValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    StringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BooleanValue = table.Column<bool>(type: "bit", nullable: true),
                    DateValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeValue = table.Column<TimeSpan>(type: "time", nullable: true),
                    JsonValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationReportAttributeValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeValues_OperationReportAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "OperationReportAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeValues_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeValues_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OperationReportTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationReportTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationReportTypes_SystemEnums_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_DepartmentId",
                table: "OperationReports",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_ReportTypeId",
                table: "OperationReports",
                column: "ReportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportItems_DepartmentId",
                table: "OperationReportItems",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_AttributeKey",
                table: "OperationReportAttributes",
                column: "AttributeKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_DepartmentId",
                table: "OperationReportAttributes",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_FieldTypeId",
                table: "OperationReportAttributes",
                column: "FieldTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_MaintenanceActivityId",
                table: "OperationReportAttributes",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_ReportTypeId_UnitNumber",
                table: "OperationReportAttributes",
                columns: new[] { "ReportTypeId", "UnitNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_RequirementTypeId_ScopeId_IsActive",
                table: "OperationReportAttributes",
                columns: new[] { "RequirementTypeId", "ScopeId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_ScopeId",
                table: "OperationReportAttributes",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                column: "OperationReportAttributeEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_OperationReportEntityId",
                table: "MaintenanceActivityResults",
                column: "OperationReportEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_OperationReportItemEntityId",
                table: "MaintenanceActivityResults",
                column: "OperationReportItemEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeValues_AttributeId",
                table: "OperationReportAttributeValues",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeValues_OperationReportId_AttributeId",
                table: "OperationReportAttributeValues",
                columns: new[] { "OperationReportId", "AttributeId" });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeValues_OperationReportItemId_AttributeId",
                table: "OperationReportAttributeValues",
                columns: new[] { "OperationReportItemId", "AttributeId" });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportTypes_DepartmentId",
                table: "OperationReportTypes",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportTypes_TypeKey",
                table: "OperationReportTypes",
                column: "TypeKey",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReportAttributes_OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults",
                column: "OperationReportAttributeEntityId",
                principalTable: "OperationReportAttributes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReportItems_OperationReportItemEntityId",
                table: "MaintenanceActivityResults",
                column: "OperationReportItemEntityId",
                principalTable: "OperationReportItems",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReports_OperationReportEntityId",
                table: "MaintenanceActivityResults",
                column: "OperationReportEntityId",
                principalTable: "OperationReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_Users_PerformedById",
                table: "MaintenanceActivityResults",
                column: "PerformedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_MaintenanceActivities_MaintenanceActivityId",
                table: "OperationReportAttributes",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_OperationReportTypes_ReportTypeId",
                table: "OperationReportAttributes",
                column: "ReportTypeId",
                principalTable: "OperationReportTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_DepartmentId",
                table: "OperationReportAttributes",
                column: "DepartmentId",
                principalTable: "SystemEnums",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_FieldTypeId",
                table: "OperationReportAttributes",
                column: "FieldTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_ScopeId",
                table: "OperationReportAttributes",
                column: "ScopeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                table: "OperationReportAttributes",
                column: "VisitTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportItems_SystemEnums_DepartmentId",
                table: "OperationReportItems",
                column: "DepartmentId",
                principalTable: "SystemEnums",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReports_OperationReportTypes_ReportTypeId",
                table: "OperationReports",
                column: "ReportTypeId",
                principalTable: "OperationReportTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReports_SystemEnums_DepartmentId",
                table: "OperationReports",
                column: "DepartmentId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrderTasks_MaintenanceActivities_MaintenanceActivityId",
                table: "WorkOrderTasks",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReportAttributes_OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReportItems_OperationReportItemEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_OperationReports_OperationReportEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_Users_PerformedById",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_MaintenanceActivities_MaintenanceActivityId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_OperationReportTypes_ReportTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_DepartmentId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_FieldTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_ScopeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportItems_SystemEnums_DepartmentId",
                table: "OperationReportItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReports_OperationReportTypes_ReportTypeId",
                table: "OperationReports");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReports_SystemEnums_DepartmentId",
                table: "OperationReports");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrderTasks_MaintenanceActivities_MaintenanceActivityId",
                table: "WorkOrderTasks");

            migrationBuilder.DropTable(
                name: "OperationReportAttributeValues");

            migrationBuilder.DropTable(
                name: "OperationReportTypes");

            migrationBuilder.DropIndex(
                name: "IX_OperationReports_DepartmentId",
                table: "OperationReports");

            migrationBuilder.DropIndex(
                name: "IX_OperationReports_ReportTypeId",
                table: "OperationReports");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportItems_DepartmentId",
                table: "OperationReportItems");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportAttributes_AttributeKey",
                table: "OperationReportAttributes");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportAttributes_DepartmentId",
                table: "OperationReportAttributes");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportAttributes_FieldTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportAttributes_MaintenanceActivityId",
                table: "OperationReportAttributes");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportAttributes_ReportTypeId_UnitNumber",
                table: "OperationReportAttributes");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportAttributes_RequirementTypeId_ScopeId_IsActive",
                table: "OperationReportAttributes");

            migrationBuilder.DropIndex(
                name: "IX_OperationReportAttributes_ScopeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivityResults_OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivityResults_OperationReportEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivityResults_OperationReportItemEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "OperationReports");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "OperationReportItems");

            migrationBuilder.DropColumn(
                name: "FloorNumber",
                table: "OperationReportItems");

            migrationBuilder.DropColumn(
                name: "AllowMultipleValues",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "AttributeKey",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "DefaultValue",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "DisplayGroup",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "EnumTypeName",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "FieldTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "HelpText",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "Icon",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "IsReadOnly",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "IsRequired",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "MaintenanceActivityId",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "MaxLength",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "MaxValue",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "MinValue",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "NumericFieldLabel",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "NumericFieldUnit",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "Placeholder",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "ReportTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "RequiresDoer",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "RequiresDuration",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "RequiresNote",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "RequiresNumericValue",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "RequiresPerformedFlag",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "RequiresTime",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "ScopeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "Step",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "VisibilityConditionJson",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "OperationReportAttributeEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropColumn(
                name: "OperationReportEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropColumn(
                name: "OperationReportItemEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.RenameColumn(
                name: "ReportTypeId",
                table: "OperationReports",
                newName: "MealCount");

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

            migrationBuilder.CreateTable(
                name: "EquipmentStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    EquipmentStatusId = table.Column<int>(type: "int", nullable: false),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentStatus_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentStatus_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentStatus_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentStatus_SystemEnums_EquipmentStatusId",
                        column: x => x.EquipmentStatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OperationVisits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    VisitTypeId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsPerformed = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationVisits_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationVisits_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationVisits_SystemEnums_VisitTypeId",
                        column: x => x.VisitTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportActivityDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityTypeId = table.Column<int>(type: "int", nullable: false),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: true),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    ActivityKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NumericFieldLabel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumericFieldUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiresDuration = table.Column<bool>(type: "bit", nullable: false),
                    RequiresNote = table.Column<bool>(type: "bit", nullable: false),
                    RequiresNumericValue = table.Column<bool>(type: "bit", nullable: false),
                    RequiresPerformedFlag = table.Column<bool>(type: "bit", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UnitNumber = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportActivityDefinitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportActivityDefinitions_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportActivityDefinitions_SystemEnums_ActivityTypeId",
                        column: x => x.ActivityTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportActivityDefinitions_SystemEnums_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportFieldDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldTypeId = table.Column<int>(type: "int", nullable: false),
                    ReportTypeId = table.Column<int>(type: "int", nullable: true),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    AllowMultipleValues = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    EnumTypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    MaxLength = table.Column<int>(type: "int", nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Step = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitNumber = table.Column<int>(type: "int", nullable: true),
                    VisibilityConditionJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportFieldDefinitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportFieldDefinitions_SystemEnums_FieldTypeId",
                        column: x => x.FieldTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportFieldDefinitions_SystemEnums_ReportTypeId",
                        column: x => x.ReportTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportFieldDefinitions_SystemEnums_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportActivityResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityDefinitionId = table.Column<int>(type: "int", nullable: false),
                    MaintenanceActivityResultId = table.Column<int>(type: "int", nullable: true),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    PerformedById = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsPerformed = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PerformedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportActivityResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_MaintenanceActivityResults_MaintenanceActivityResultId",
                        column: x => x.MaintenanceActivityResultId,
                        principalTable: "MaintenanceActivityResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_ReportActivityDefinitions_ActivityDefinitionId",
                        column: x => x.ActivityDefinitionId,
                        principalTable: "ReportActivityDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_Users_PerformedById",
                        column: x => x.PerformedById,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ReportFieldValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldDefinitionId = table.Column<int>(type: "int", nullable: false),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    BooleanValue = table.Column<bool>(type: "bit", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    DateValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    JsonValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimeValue = table.Column<TimeSpan>(type: "time", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportFieldValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportFieldValues_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportFieldValues_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportFieldValues_ReportFieldDefinitions_FieldDefinitionId",
                        column: x => x.FieldDefinitionId,
                        principalTable: "ReportFieldDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportItems_FuelTypeId",
                table: "OperationReportItems",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentStatus_AssetId",
                table: "EquipmentStatus",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentStatus_EquipmentStatusId",
                table: "EquipmentStatus",
                column: "EquipmentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentStatus_OperationReportId",
                table: "EquipmentStatus",
                column: "OperationReportId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentStatus_OperationReportItemId",
                table: "EquipmentStatus",
                column: "OperationReportItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationVisits_OperationReportId",
                table: "OperationVisits",
                column: "OperationReportId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationVisits_OperationReportItemId",
                table: "OperationVisits",
                column: "OperationReportItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationVisits_VisitTypeId",
                table: "OperationVisits",
                column: "VisitTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityDefinitions_ActivityKey",
                table: "ReportActivityDefinitions",
                column: "ActivityKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityDefinitions_ActivityTypeId",
                table: "ReportActivityDefinitions",
                column: "ActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityDefinitions_MaintenanceActivityId",
                table: "ReportActivityDefinitions",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityDefinitions_ScopeId",
                table: "ReportActivityDefinitions",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_ActivityDefinitionId",
                table: "ReportActivityResults",
                column: "ActivityDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_MaintenanceActivityResultId",
                table: "ReportActivityResults",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_OperationReportId_ActivityDefinitionId",
                table: "ReportActivityResults",
                columns: new[] { "OperationReportId", "ActivityDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_OperationReportItemId",
                table: "ReportActivityResults",
                column: "OperationReportItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_PerformedById",
                table: "ReportActivityResults",
                column: "PerformedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldDefinitions_FieldKey",
                table: "ReportFieldDefinitions",
                column: "FieldKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldDefinitions_FieldTypeId",
                table: "ReportFieldDefinitions",
                column: "FieldTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldDefinitions_ReportTypeId",
                table: "ReportFieldDefinitions",
                column: "ReportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldDefinitions_ScopeId_UnitNumber_IsActive",
                table: "ReportFieldDefinitions",
                columns: new[] { "ScopeId", "UnitNumber", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldValues_FieldDefinitionId",
                table: "ReportFieldValues",
                column: "FieldDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldValues_OperationReportId_FieldDefinitionId",
                table: "ReportFieldValues",
                columns: new[] { "OperationReportId", "FieldDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldValues_OperationReportItemId_FieldDefinitionId",
                table: "ReportFieldValues",
                columns: new[] { "OperationReportItemId", "FieldDefinitionId" });

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_Users_PerformedById",
                table: "MaintenanceActivityResults",
                column: "PerformedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                table: "OperationReportAttributes",
                column: "VisitTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportItems_SystemEnums_FuelTypeId",
                table: "OperationReportItems",
                column: "FuelTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrderTasks_MaintenanceActivities_MaintenanceActivityId",
                table: "WorkOrderTasks",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
