using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorAttributeAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ===== (1) ساخت جدول انتساب (ReportType + Scope با تنظیمات چیدمان) =====
            migrationBuilder.CreateTable(
                name: "OperationReportAttributeAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    ReportTypeId = table.Column<int>(type: "int", nullable: false),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    DisplayGroup = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    VisibilityConditionJson = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GridCols = table.Column<int>(type: "int", nullable: false),
                    GridRows = table.Column<int>(type: "int", nullable: false),
                    GridBreakBefore = table.Column<bool>(type: "bit", nullable: false),
                    GridMobileFullWidth = table.Column<bool>(type: "bit", nullable: false),
                    GridOrder = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationReportAttributeAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeAssignments_OperationReportAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "OperationReportAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeAssignments_OperationReportTypes_ReportTypeId",
                        column: x => x.ReportTypeId,
                        principalTable: "OperationReportTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeAssignments_SystemEnums_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeAssignments_AttributeId",
                table: "OperationReportAttributeAssignments",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeAssignments_AttributeId_ReportTypeId_ScopeId",
                table: "OperationReportAttributeAssignments",
                columns: new[] { "AttributeId", "ReportTypeId", "ScopeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeAssignments_ReportTypeId",
                table: "OperationReportAttributeAssignments",
                column: "ReportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeAssignments_ScopeId",
                table: "OperationReportAttributeAssignments",
                column: "ScopeId");

            // ===== (2) کپی داده: ضرب دکارتی ReportType × Scope برای هر Attribute
            //        + کپی تنظیمات چیدمان از ستون‌های قدیمی OperationReportAttributes =====
            migrationBuilder.Sql(@"
INSERT INTO OperationReportAttributeAssignments
    (AttributeId, ReportTypeId, ScopeId, DisplayGroup, DisplayOrder, IsActive,
     VisibilityConditionJson, Remarks, GridCols, GridRows, GridBreakBefore,
     GridMobileFullWidth, GridOrder, CreateDate, CreatedBy, IsDeleted)
SELECT
    rt.AttributeId, rt.ReportTypeId, s.ScopeId,
    a.DisplayGroup, a.DisplayOrder, a.IsActive,
    a.VisibilityConditionJson, a.Remarks,
    a.GridCols, a.GridRows, a.GridBreakBefore,
    a.GridMobileFullWidth, a.GridOrder,
    GETUTCDATE(), 0, 0
FROM OperationReportAttributeReportTypes rt
INNER JOIN OperationReportAttributeScopes s ON s.AttributeId = rt.AttributeId
INNER JOIN OperationReportAttributes a        ON a.Id = rt.AttributeId
WHERE rt.IsDeleted = 0 AND s.IsDeleted = 0 AND a.IsDeleted = 0;
");

            // پشتیبان: Attributeهایی که ReportType دارند ولی هیچ Scope ندارند → Scope پیش‌فرض ReportLevel
            migrationBuilder.Sql(@"
INSERT INTO OperationReportAttributeAssignments
    (AttributeId, ReportTypeId, ScopeId, DisplayGroup, DisplayOrder, IsActive,
     VisibilityConditionJson, Remarks, GridCols, GridRows, GridBreakBefore,
     GridMobileFullWidth, GridOrder, CreateDate, CreatedBy, IsDeleted)
SELECT
    rt.AttributeId, rt.ReportTypeId, 7211,
    a.DisplayGroup, a.DisplayOrder, a.IsActive,
    a.VisibilityConditionJson, a.Remarks,
    a.GridCols, a.GridRows, a.GridBreakBefore,
    a.GridMobileFullWidth, a.GridOrder,
    GETUTCDATE(), 0, 0
FROM OperationReportAttributeReportTypes rt
INNER JOIN OperationReportAttributes a ON a.Id = rt.AttributeId
WHERE rt.IsDeleted = 0 AND a.IsDeleted = 0
  AND NOT EXISTS (
      SELECT 1 FROM OperationReportAttributeScopes s
      WHERE s.AttributeId = rt.AttributeId AND s.IsDeleted = 0);
");

            // ===== (3) حذف جدول‌های واسط قدیمی =====
            migrationBuilder.DropTable(
                name: "OperationReportAttributeReportTypes");

            migrationBuilder.DropTable(
                name: "OperationReportAttributeScopes");

            // ===== (4) حذف ستون‌های چیدمان از OperationReportAttributes (به انتساب منتقل شدند) =====
            migrationBuilder.DropColumn(
                name: "DisplayGroup",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "OperationReportAttributes");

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

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "VisibilityConditionJson",
                table: "OperationReportAttributes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ===== (1) بازگردانی ستون‌های چیدمان روی OperationReportAttributes =====
            migrationBuilder.AddColumn<string>(
                name: "DisplayGroup",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "OperationReportAttributes",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
                defaultValue: 6);

            migrationBuilder.AddColumn<bool>(
                name: "GridMobileFullWidth",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: true);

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
                defaultValue: 1);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "OperationReportAttributes",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "OperationReportAttributes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VisibilityConditionJson",
                table: "OperationReportAttributes",
                type: "nvarchar(max)",
                nullable: true);

            // ===== (2) بازسازی جدول‌های واسط قدیمی =====
            migrationBuilder.CreateTable(
                name: "OperationReportAttributeReportTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    ReportTypeId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationReportAttributeReportTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeReportTypes_OperationReportAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "OperationReportAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeReportTypes_OperationReportTypes_ReportTypeId",
                        column: x => x.ReportTypeId,
                        principalTable: "OperationReportTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OperationReportAttributeScopes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationReportAttributeScopes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeScopes_OperationReportAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "OperationReportAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributeScopes_SystemEnums_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeReportTypes_AttributeId_ReportTypeId",
                table: "OperationReportAttributeReportTypes",
                columns: new[] { "AttributeId", "ReportTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeReportTypes_ReportTypeId",
                table: "OperationReportAttributeReportTypes",
                column: "ReportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeScopes_AttributeId_ScopeId",
                table: "OperationReportAttributeScopes",
                columns: new[] { "AttributeId", "ScopeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributeScopes_ScopeId",
                table: "OperationReportAttributeScopes",
                column: "ScopeId");

            // ===== (3) کپی داده از انتساب‌ها به جدول‌های واسط + ستون‌های قدیمی =====
            // (هر انتساب، ستون‌های چیدمانش را روی سطر Attribute می‌نویسد؛ در صورت تعارض، کمترین مقدار برنده است)
            migrationBuilder.Sql(@"
UPDATE a
SET a.DisplayGroup = sub.DisplayGroup,
    a.DisplayOrder = sub.DisplayOrder,
    a.IsActive      = sub.IsActive,
    a.VisibilityConditionJson = sub.VisibilityConditionJson,
    a.Remarks       = sub.Remarks,
    a.GridCols      = sub.GridCols,
    a.GridRows      = sub.GridRows,
    a.GridBreakBefore = sub.GridBreakBefore,
    a.GridMobileFullWidth = sub.GridMobileFullWidth,
    a.GridOrder     = sub.GridOrder
FROM OperationReportAttributes a
INNER JOIN (
    SELECT AttributeId,
           MIN(DisplayGroup) AS DisplayGroup,
           MIN(DisplayOrder) AS DisplayOrder,
           MIN(CAST(IsActive AS int)) AS IsActive,
           MIN(VisibilityConditionJson) AS VisibilityConditionJson,
           MIN(Remarks) AS Remarks,
           MIN(GridCols) AS GridCols,
           MIN(GridRows) AS GridRows,
           MIN(CAST(GridBreakBefore AS int)) AS GridBreakBefore,
           MIN(CAST(GridMobileFullWidth AS int)) AS GridMobileFullWidth,
           MIN(GridOrder) AS GridOrder
    FROM OperationReportAttributeAssignments
    WHERE IsDeleted = 0
    GROUP BY AttributeId
) sub ON sub.AttributeId = a.Id;
");

            migrationBuilder.Sql(@"
INSERT INTO OperationReportAttributeReportTypes (AttributeId, ReportTypeId, CreateDate, CreatedBy, IsDeleted)
SELECT DISTINCT x.AttributeId, x.ReportTypeId, GETUTCDATE(), 0, 0
FROM OperationReportAttributeAssignments x
WHERE x.IsDeleted = 0;
");

            migrationBuilder.Sql(@"
INSERT INTO OperationReportAttributeScopes (AttributeId, ScopeId, CreateDate, CreatedBy, IsDeleted)
SELECT DISTINCT x.AttributeId, x.ScopeId, GETUTCDATE(), 0, 0
FROM OperationReportAttributeAssignments x
WHERE x.IsDeleted = 0;
");

            // ===== (4) حذف جدول انتساب =====
            migrationBuilder.DropTable(
                name: "OperationReportAttributeAssignments");
        }
    }
}
