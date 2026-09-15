using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_MaintenanceScheduleId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_SortOrder",
                table: "MaintenanceActivities");

            migrationBuilder.AddColumn<bool>(
                name: "IsInherited",
                table: "MaintenanceSchedules",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsOverridden",
                table: "MaintenanceSchedules",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SourceScheduleId",
                table: "MaintenanceSchedules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCustomized",
                table: "MaintenanceScheduleAssets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "MaintenanceHSERequirements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MaintenanceActivityId",
                table: "MaintenanceHSERequirements",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MaintenanceScheduleId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcceptanceCriteria",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActivityCode",
                table: "MaintenanceActivities",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ActivityTypeId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssetId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CatalogCategoryId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CatalogId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConditionCriteria",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Consumables",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CrewSize",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CriticalityId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExecutionLevelId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HSENotes",
                table: "MaintenanceActivities",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IntervalCycles",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IntervalDays",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IntervalHours",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IntervalMonths",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsInherited",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsOverridden",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IsolationNotes",
                table: "MaintenanceActivities",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MeasuringInstruments",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcedureSteps",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceDocument",
                table: "MaintenanceActivities",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequiredPPE",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequiredTools",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresConfinedSpacePermit",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresElectricalIsolation",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresElectricalIsolationPermit",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresExcavationPermit",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresFireWatch",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresGasTesting",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresHeightPermit",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresHotWorkPermit",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresJSA",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresLiftingPermit",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresMechanicalIsolation",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresProcessIsolation",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresRadiographyPermit",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresRescuePlan",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresSimulation",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresStandbyPerson",
                table: "MaintenanceActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RiskLevelId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SourceActivityId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpareParts",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialTools",
                table: "MaintenanceActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TriggerTypeId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FireWatchPersonId",
                table: "HSEClearances",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GasTestCompleted",
                table: "HSEClearances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GasTestDate",
                table: "HSEClearances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GasTestResults",
                table: "HSEClearances",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSIMOPSConflict",
                table: "HSEClearances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "IsolationCertificateId",
                table: "HSEClearances",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PermitRequirementId",
                table: "HSEClearances",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RescuePlanApproved",
                table: "HSEClearances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SIMOPSResolution",
                table: "HSEClearances",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StandbyPersonId",
                table: "HSEClearances",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "IsolationCertificates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    CertificateNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsolationTypeId = table.Column<int>(type: "int", nullable: false),
                    IsolationPoint = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsolationMethod = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsolatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeIsolatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    RequestedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IsolationCertificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_SystemEnums_IsolationTypeId",
                        column: x => x.IsolationTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_Users_RequestedById",
                        column: x => x.RequestedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_Users_VerifiedById",
                        column: x => x.VerifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenancePermitRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: false),
                    PermitTypeId = table.Column<int>(type: "int", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ValidityHours = table.Column<int>(type: "int", nullable: true),
                    RequiresGasTest = table.Column<bool>(type: "bit", nullable: false),
                    RequiresFireWatch = table.Column<bool>(type: "bit", nullable: false),
                    RequiresStandbyPerson = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenancePermitRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenancePermitRequirements_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaintenancePermitRequirements_SystemEnums_PermitTypeId",
                        column: x => x.PermitTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "SystemEnums",
                columns: new[] { "Id", "BadgeColor", "Code", "Color", "CreateDate", "CreatedBy", "Description", "DisplayOrder", "Icon", "IsActive", "IsDeleted", "IsSystem", "LocalizationKey", "Metadata", "ModifiedBy", "ModifyDate", "Name", "ParentId", "Title" },
                values: new object[,]
                {
                    { 5001, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 500, null, true, false, true, null, null, null, null, "PermitType", null, "نوع پرمیت" },
                    { 5201, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 501, null, true, false, true, null, null, null, null, "RiskLevel", null, "سطح ریسک" },
                    { 5301, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 502, null, true, false, true, null, null, null, null, "IsolationType", null, "نوع ایزولاسیون" },
                    { 5401, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 503, null, true, false, true, null, null, null, null, "IsolationStatus", null, "وضعیت ایزولاسیون" },
                    { 5501, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 504, null, true, false, true, null, null, null, null, "GasTestType", null, "نوع تست گاز" },
                    { 5601, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 505, null, true, false, true, null, null, null, null, "MaintenanceActivityType", null, "نوع فعالیت نگهداری" },
                    { 5701, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 506, null, true, false, true, null, null, null, null, "MaintenanceTriggerType", null, "نوع محرک نگهداری" },
                    { 5801, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 507, null, true, false, true, null, null, null, null, "MaintenanceCriticality", null, "اهمیت نگهداری" },
                    { 5901, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 508, null, true, false, true, null, null, null, null, "MaintenanceExecutionLevel", null, "سطح اجرای نگهداری" },
                    { 5101, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "HotWork", 5001, "پرمیت کار گرم" },
                    { 5102, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "ColdWork", 5001, "پرمیت کار سرد" },
                    { 5103, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "ConfinedSpace", 5001, "ورود به فضای بسته" },
                    { 5104, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "WorkingAtHeight", 5001, "کار در ارتفاع" },
                    { 5105, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "ElectricalIsolation", 5001, "ایزوله الکتریکی" },
                    { 5106, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "Radiography", 5001, "پرتونگاری صنعتی" },
                    { 5107, null, 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 7, null, true, false, true, null, null, null, null, "Excavation", 5001, "حفاری" },
                    { 5108, null, 8, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 8, null, true, false, true, null, null, null, null, "Lifting", 5001, "باربرداری" },
                    { 5211, null, 1, "#28a745", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Low", 5201, "کم" },
                    { 5212, null, 2, "#ffc107", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Medium", 5201, "متوسط" },
                    { 5213, null, 3, "#fd7e14", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "High", 5201, "بالا" },
                    { 5214, null, 4, "#dc3545", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Critical", 5201, "بحرانی" },
                    { 5311, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Electrical", 5301, "ایزوله الکتریکی" },
                    { 5312, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Mechanical", 5301, "ایزوله مکانیکی" },
                    { 5313, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Process", 5301, "ایزوله فرآیندی" },
                    { 5411, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Requested", 5401, "درخواست‌شده" },
                    { 5412, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Applied", 5401, "اعمال‌شده" },
                    { 5413, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Verified", 5401, "تأییدشده" },
                    { 5414, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Removed", 5401, "رفع‌شده" },
                    { 5511, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "O2", 5501, "اکسیژن" },
                    { 5512, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "LEL", 5501, "حد پایین انفجار" },
                    { 5513, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "H2S", 5501, "سولفید هیدروژن" },
                    { 5514, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "CO", 5501, "مونوکسید کربن" },
                    { 5611, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "PM", 5601, "نگهداری پیشگیرانه" },
                    { 5612, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "CBM", 5601, "نگهداری مبتنی بر وضعیت" },
                    { 5613, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Inspection", 5601, "بازرسی" },
                    { 5614, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Overhaul", 5601, "اورهال" },
                    { 5615, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "Calibration", 5601, "کالیبراسیون" },
                    { 5616, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "Predictive", 5601, "پیشگویانه" },
                    { 5711, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Time", 5701, "زمانی" },
                    { 5712, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "OperatingHours", 5701, "ساعت کارکرد" },
                    { 5713, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Cycles", 5701, "تعداد سیکل" },
                    { 5714, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Condition", 5701, "شرطی" },
                    { 5715, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "Event", 5701, "رویدادی" },
                    { 5811, null, 1, "#dc3545", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Critical", 5801, "بحرانی" },
                    { 5812, null, 2, "#fd7e14", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Important", 5801, "مهم" },
                    { 5813, null, 3, "#28a745", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Normal", 5801, "عادی" },
                    { 5814, null, 4, "#6c757d", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Low", 5801, "کم" },
                    { 5911, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Operator", 5901, "اپراتور" },
                    { 5912, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Technician", 5901, "تکنسین" },
                    { 5913, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Specialist", 5901, "متخصص" },
                    { 5914, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "OEM", 5901, "سازنده" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceSchedules_SourceScheduleId",
                table: "MaintenanceSchedules",
                column: "SourceScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHSERequirements_MaintenanceActivityId",
                table: "MaintenanceHSERequirements",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_ActivityTypeId",
                table: "MaintenanceActivities",
                column: "ActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_AssetId_IsActive",
                table: "MaintenanceActivities",
                columns: new[] { "AssetId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_CatalogCategoryId",
                table: "MaintenanceActivities",
                column: "CatalogCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_CatalogId",
                table: "MaintenanceActivities",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_CriticalityId",
                table: "MaintenanceActivities",
                column: "CriticalityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_ExecutionLevelId",
                table: "MaintenanceActivities",
                column: "ExecutionLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_IsActive",
                table: "MaintenanceActivities",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_MaintenanceScheduleId_IsActive",
                table: "MaintenanceActivities",
                columns: new[] { "MaintenanceScheduleId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_RiskLevelId",
                table: "MaintenanceActivities",
                column: "RiskLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_SourceActivityId",
                table: "MaintenanceActivities",
                column: "SourceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_TriggerTypeId",
                table: "MaintenanceActivities",
                column: "TriggerTypeId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MaintenanceActivity_OneOwner",
                table: "MaintenanceActivities",
                sql: "(CASE WHEN MaintenanceScheduleId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogCategoryId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogId IS NULL THEN 0 ELSE 1 END +  CASE WHEN AssetId IS NULL THEN 0 ELSE 1 END) <= 1");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_FireWatchPersonId",
                table: "HSEClearances",
                column: "FireWatchPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_IsolationCertificateId",
                table: "HSEClearances",
                column: "IsolationCertificateId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_PermitRequirementId",
                table: "HSEClearances",
                column: "PermitRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_StandbyPersonId",
                table: "HSEClearances",
                column: "StandbyPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_WorkOrderId_StatusId",
                table: "HSEClearances",
                columns: new[] { "WorkOrderId", "StatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_CertificateNumber",
                table: "IsolationCertificates",
                column: "CertificateNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_IsolationTypeId",
                table: "IsolationCertificates",
                column: "IsolationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_RequestedById",
                table: "IsolationCertificates",
                column: "RequestedById");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_StatusId",
                table: "IsolationCertificates",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_VerifiedById",
                table: "IsolationCertificates",
                column: "VerifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_WorkOrderId",
                table: "IsolationCertificates",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_WorkOrderId_StatusId",
                table: "IsolationCertificates",
                columns: new[] { "WorkOrderId", "StatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePermitRequirements_MaintenanceActivityId",
                table: "MaintenancePermitRequirements",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePermitRequirements_PermitTypeId",
                table: "MaintenancePermitRequirements",
                column: "PermitTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_IsolationCertificates_IsolationCertificateId",
                table: "HSEClearances",
                column: "IsolationCertificateId",
                principalTable: "IsolationCertificates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_MaintenancePermitRequirements_PermitRequirementId",
                table: "HSEClearances",
                column: "PermitRequirementId",
                principalTable: "MaintenancePermitRequirements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_Users_FireWatchPersonId",
                table: "HSEClearances",
                column: "FireWatchPersonId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_Users_StandbyPersonId",
                table: "HSEClearances",
                column: "StandbyPersonId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_Assets_AssetId",
                table: "MaintenanceActivities",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_CatalogCategories_CatalogCategoryId",
                table: "MaintenanceActivities",
                column: "CatalogCategoryId",
                principalTable: "CatalogCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_Catalogs_CatalogId",
                table: "MaintenanceActivities",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_MaintenanceActivities_SourceActivityId",
                table: "MaintenanceActivities",
                column: "SourceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_ActivityTypeId",
                table: "MaintenanceActivities",
                column: "ActivityTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_CriticalityId",
                table: "MaintenanceActivities",
                column: "CriticalityId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_ExecutionLevelId",
                table: "MaintenanceActivities",
                column: "ExecutionLevelId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_RequiredSkillLevelId",
                table: "MaintenanceActivities",
                column: "RequiredSkillLevelId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_RiskLevelId",
                table: "MaintenanceActivities",
                column: "RiskLevelId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_TriggerTypeId",
                table: "MaintenanceActivities",
                column: "TriggerTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceHSERequirements_MaintenanceActivities_MaintenanceActivityId",
                table: "MaintenanceHSERequirements",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceSchedules_MaintenanceSchedules_SourceScheduleId",
                table: "MaintenanceSchedules",
                column: "SourceScheduleId",
                principalTable: "MaintenanceSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HSEClearances_IsolationCertificates_IsolationCertificateId",
                table: "HSEClearances");

            migrationBuilder.DropForeignKey(
                name: "FK_HSEClearances_MaintenancePermitRequirements_PermitRequirementId",
                table: "HSEClearances");

            migrationBuilder.DropForeignKey(
                name: "FK_HSEClearances_Users_FireWatchPersonId",
                table: "HSEClearances");

            migrationBuilder.DropForeignKey(
                name: "FK_HSEClearances_Users_StandbyPersonId",
                table: "HSEClearances");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_Assets_AssetId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_CatalogCategories_CatalogCategoryId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_Catalogs_CatalogId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_MaintenanceActivities_SourceActivityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_ActivityTypeId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_CriticalityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_ExecutionLevelId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_RequiredSkillLevelId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_RiskLevelId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_SystemEnums_TriggerTypeId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceHSERequirements_MaintenanceActivities_MaintenanceActivityId",
                table: "MaintenanceHSERequirements");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceSchedules_MaintenanceSchedules_SourceScheduleId",
                table: "MaintenanceSchedules");

            migrationBuilder.DropTable(
                name: "IsolationCertificates");

            migrationBuilder.DropTable(
                name: "MaintenancePermitRequirements");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceSchedules_SourceScheduleId",
                table: "MaintenanceSchedules");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceHSERequirements_MaintenanceActivityId",
                table: "MaintenanceHSERequirements");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_ActivityTypeId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_AssetId_IsActive",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_CatalogCategoryId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_CatalogId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_CriticalityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_ExecutionLevelId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_IsActive",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_MaintenanceScheduleId_IsActive",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_RiskLevelId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_SourceActivityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_TriggerTypeId",
                table: "MaintenanceActivities");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MaintenanceActivity_OneOwner",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_HSEClearances_FireWatchPersonId",
                table: "HSEClearances");

            migrationBuilder.DropIndex(
                name: "IX_HSEClearances_IsolationCertificateId",
                table: "HSEClearances");

            migrationBuilder.DropIndex(
                name: "IX_HSEClearances_PermitRequirementId",
                table: "HSEClearances");

            migrationBuilder.DropIndex(
                name: "IX_HSEClearances_StandbyPersonId",
                table: "HSEClearances");

            migrationBuilder.DropIndex(
                name: "IX_HSEClearances_WorkOrderId_StatusId",
                table: "HSEClearances");

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5101);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5102);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5103);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5104);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5105);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5106);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5107);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5108);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5211);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5212);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5213);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5214);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5311);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5312);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5313);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5411);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5412);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5413);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5414);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5511);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5512);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5513);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5514);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5611);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5612);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5613);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5614);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5615);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5616);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5711);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5712);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5713);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5714);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5715);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5811);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5812);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5813);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5814);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5911);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5912);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5913);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5914);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5001);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5201);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5301);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5401);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5501);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5601);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5701);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5801);

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 5901);

            migrationBuilder.DropColumn(
                name: "IsInherited",
                table: "MaintenanceSchedules");

            migrationBuilder.DropColumn(
                name: "IsOverridden",
                table: "MaintenanceSchedules");

            migrationBuilder.DropColumn(
                name: "SourceScheduleId",
                table: "MaintenanceSchedules");

            migrationBuilder.DropColumn(
                name: "IsCustomized",
                table: "MaintenanceScheduleAssets");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "MaintenanceHSERequirements");

            migrationBuilder.DropColumn(
                name: "MaintenanceActivityId",
                table: "MaintenanceHSERequirements");

            migrationBuilder.DropColumn(
                name: "AcceptanceCriteria",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "ActivityCode",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "ActivityTypeId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "AssetId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "CatalogCategoryId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "CatalogId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "ConditionCriteria",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "Consumables",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "CrewSize",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "CriticalityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "ExecutionLevelId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "HSENotes",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IntervalCycles",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IntervalDays",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IntervalHours",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IntervalMonths",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IsInherited",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IsOverridden",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IsolationNotes",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "MeasuringInstruments",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "ProcedureSteps",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "ReferenceDocument",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiredPPE",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiredTools",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresConfinedSpacePermit",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresElectricalIsolation",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresElectricalIsolationPermit",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresExcavationPermit",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresFireWatch",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresGasTesting",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresHeightPermit",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresHotWorkPermit",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresJSA",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresLiftingPermit",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresMechanicalIsolation",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresProcessIsolation",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresRadiographyPermit",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresRescuePlan",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresSimulation",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RequiresStandbyPerson",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "RiskLevelId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "SourceActivityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "SpareParts",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "SpecialTools",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "TriggerTypeId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "FireWatchPersonId",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "GasTestCompleted",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "GasTestDate",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "GasTestResults",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "IsSIMOPSConflict",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "IsolationCertificateId",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "PermitRequirementId",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "RescuePlanApproved",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "SIMOPSResolution",
                table: "HSEClearances");

            migrationBuilder.DropColumn(
                name: "StandbyPersonId",
                table: "HSEClearances");

            migrationBuilder.AlterColumn<int>(
                name: "MaintenanceScheduleId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "MaintenanceActivities",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_MaintenanceScheduleId",
                table: "MaintenanceActivities",
                column: "MaintenanceScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_SortOrder",
                table: "MaintenanceActivities",
                column: "SortOrder");
        }
    }
}
