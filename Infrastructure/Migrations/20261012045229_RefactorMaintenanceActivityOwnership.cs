using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorMaintenanceActivityOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "FK_MaintenanceActivities_MaintenanceSchedules_MaintenanceScheduleId",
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
                name: "IX_MaintenanceActivities_MaintenanceScheduleId_IsActive",
                table: "MaintenanceActivities");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MaintenanceActivity_OneOwner",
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
                name: "MaintenanceScheduleId",
                table: "MaintenanceActivities");

            migrationBuilder.CreateTable(
                name: "MaintenanceActivityAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: false),
                    MaintenanceScheduleId = table.Column<int>(type: "int", nullable: true),
                    CatalogCategoryId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    IsOverridden = table.Column<bool>(type: "bit", nullable: false),
                    IntervalHoursOverride = table.Column<int>(type: "int", nullable: true),
                    IntervalDaysOverride = table.Column<int>(type: "int", nullable: true),
                    IntervalMonthsOverride = table.Column<int>(type: "int", nullable: true),
                    IntervalCyclesOverride = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceActivityAssignments", x => x.Id);
                    table.CheckConstraint("CK_MaintenanceActivityAssignment_OneOwner", "(CASE WHEN MaintenanceScheduleId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogCategoryId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogId IS NULL THEN 0 ELSE 1 END +  CASE WHEN AssetId IS NULL THEN 0 ELSE 1 END) <= 1");
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityAssignments_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityAssignments_CatalogCategories_CatalogCategoryId",
                        column: x => x.CatalogCategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityAssignments_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityAssignments_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityAssignments_MaintenanceSchedules_MaintenanceScheduleId",
                        column: x => x.MaintenanceScheduleId,
                        principalTable: "MaintenanceSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_AssetId_IsActive",
                table: "MaintenanceActivityAssignments",
                columns: new[] { "AssetId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_CatalogCategoryId_IsActive",
                table: "MaintenanceActivityAssignments",
                columns: new[] { "CatalogCategoryId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_CatalogId_IsActive",
                table: "MaintenanceActivityAssignments",
                columns: new[] { "CatalogId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_MaintenanceActivityId_IsActive",
                table: "MaintenanceActivityAssignments",
                columns: new[] { "MaintenanceActivityId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_MaintenanceScheduleId_IsActive",
                table: "MaintenanceActivityAssignments",
                columns: new[] { "MaintenanceScheduleId", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaintenanceActivityAssignments");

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

            migrationBuilder.AddColumn<int>(
                name: "MaintenanceScheduleId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "MaintenanceActivities",
                keyColumn: "Id",
                keyValue: 9001,
                columns: new[] { "AssetId", "CatalogCategoryId", "CatalogId", "MaintenanceScheduleId" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "MaintenanceActivities",
                keyColumn: "Id",
                keyValue: 9002,
                columns: new[] { "AssetId", "CatalogCategoryId", "CatalogId", "MaintenanceScheduleId" },
                values: new object[] { null, null, null, null });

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
                name: "IX_MaintenanceActivities_MaintenanceScheduleId_IsActive",
                table: "MaintenanceActivities",
                columns: new[] { "MaintenanceScheduleId", "IsActive" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_MaintenanceActivity_OneOwner",
                table: "MaintenanceActivities",
                sql: "(CASE WHEN MaintenanceScheduleId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogCategoryId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogId IS NULL THEN 0 ELSE 1 END +  CASE WHEN AssetId IS NULL THEN 0 ELSE 1 END) <= 1");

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
                name: "FK_MaintenanceActivities_MaintenanceSchedules_MaintenanceScheduleId",
                table: "MaintenanceActivities",
                column: "MaintenanceScheduleId",
                principalTable: "MaintenanceSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
