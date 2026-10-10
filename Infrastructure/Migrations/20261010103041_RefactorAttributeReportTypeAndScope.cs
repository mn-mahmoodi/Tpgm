using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorAttributeReportTypeAndScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ===== (a)+(b) جدول‌های واسط چند-به-چند =====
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
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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

            // ===== (c) کپی داده‌های موجود به جدول‌های واسط =====
            migrationBuilder.Sql(@"
INSERT INTO OperationReportAttributeReportTypes (AttributeId, ReportTypeId, CreateDate, CreatedBy, IsDeleted)
SELECT a.Id, a.ReportTypeId, GETUTCDATE(), 0, 0
FROM OperationReportAttributes a
WHERE a.ReportTypeId IS NOT NULL;

INSERT INTO OperationReportAttributeScopes (AttributeId, ScopeId, CreateDate, CreatedBy, IsDeleted)
SELECT a.Id, a.ScopeId, GETUTCDATE(), 0, 0
FROM OperationReportAttributes a;
");

            // ===== (d)+(e) حذف FKها، ایندکس‌ها و ستون‌های قدیمی =====
            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_OperationReportTypes_ReportTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_ScopeId",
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

            migrationBuilder.DropColumn(
                name: "ReportTypeId",
                table: "OperationReportAttributes");

            migrationBuilder.DropColumn(
                name: "ScopeId",
                table: "OperationReportAttributes");

            // ===== (f) نرمال‌سازی RequirementTypeId به مقادیر canonical =====
            migrationBuilder.Sql("UPDATE OperationReportAttributes SET RequirementTypeId = 7011 WHERE RequirementTypeId IN (1, 7011);");
            migrationBuilder.Sql("UPDATE OperationReportAttributes SET RequirementTypeId = 7012 WHERE RequirementTypeId IN (2, 7012);");
            migrationBuilder.Sql("UPDATE OperationReportAttributes SET RequirementTypeId = 7013 WHERE RequirementTypeId IN (3, 4, 1510);");
            migrationBuilder.Sql("UPDATE OperationReportAttributes SET RequirementTypeId = 7014 WHERE RequirementTypeId IN (5, 6, 1511);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReportTypeId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScopeId",
                table: "OperationReportAttributes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // بازگردانی داده از جدول‌های واسط به ستون‌ها برای همهٔ سطرها
            migrationBuilder.Sql(@"
UPDATE a
SET a.ScopeId = ISNULL((SELECT MIN(s.ScopeId) FROM OperationReportAttributeScopes s
                        WHERE s.AttributeId = a.Id AND s.IsDeleted = 0), 7211)
FROM OperationReportAttributes a
WHERE a.ScopeId = 0;

UPDATE a
SET a.ReportTypeId = (SELECT MIN(t.ReportTypeId) FROM OperationReportAttributeReportTypes t
                      WHERE t.AttributeId = a.Id AND t.IsDeleted = 0)
FROM OperationReportAttributes a
WHERE a.ReportTypeId IS NULL;
");

            migrationBuilder.DropTable(
                name: "OperationReportAttributeReportTypes");

            migrationBuilder.DropTable(
                name: "OperationReportAttributeScopes");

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

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_OperationReportTypes_ReportTypeId",
                table: "OperationReportAttributes",
                column: "ReportTypeId",
                principalTable: "OperationReportTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OperationReportAttributes_SystemEnums_ScopeId",
                table: "OperationReportAttributes",
                column: "ScopeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
