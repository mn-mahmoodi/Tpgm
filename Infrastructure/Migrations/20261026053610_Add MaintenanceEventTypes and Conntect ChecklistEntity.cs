using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaintenanceEventTypesandConntectChecklistEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_ActivityReportAttributes_ActivityReportAttributeId",
                table: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_Assets_AssetId",
                table: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_CatalogCategories_CatalogCategoryId",
                table: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_Catalogs_CatalogId",
                table: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_MaintenanceActivities_MaintenanceActivityId",
                table: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_MaintenanceChecklistEntity_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResultEntity_ActivityReportAttributeValues_ActivityReportAttributeValueId",
                table: "MaintenanceChecklistResultEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResultEntity_AssetStatuses_AssetStatusId",
                table: "MaintenanceChecklistResultEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResultEntity_MaintenanceActivityResults_MaintenanceActivityResultId",
                table: "MaintenanceChecklistResultEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResultEntity_MaintenanceChecklistEntity_MaintenanceChecklistId",
                table: "MaintenanceChecklistResultEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaintenanceChecklistResultEntity",
                table: "MaintenanceChecklistResultEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaintenanceChecklistEntity",
                table: "MaintenanceChecklistEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaintenanceChecklistAssignmentEntity",
                table: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.RenameTable(
                name: "MaintenanceChecklistResultEntity",
                newName: "MaintenanceChecklistResults");

            migrationBuilder.RenameTable(
                name: "MaintenanceChecklistEntity",
                newName: "MaintenanceChecklists");

            migrationBuilder.RenameTable(
                name: "MaintenanceChecklistAssignmentEntity",
                newName: "MaintenanceChecklistAssignments");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistResultEntity_MaintenanceChecklistId",
                table: "MaintenanceChecklistResults",
                newName: "IX_MaintenanceChecklistResults_MaintenanceChecklistId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistResultEntity_MaintenanceActivityResultId",
                table: "MaintenanceChecklistResults",
                newName: "IX_MaintenanceChecklistResults_MaintenanceActivityResultId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistResultEntity_AssetStatusId",
                table: "MaintenanceChecklistResults",
                newName: "IX_MaintenanceChecklistResults_AssetStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistResultEntity_ActivityReportAttributeValueId",
                table: "MaintenanceChecklistResults",
                newName: "IX_MaintenanceChecklistResults_ActivityReportAttributeValueId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignments",
                newName: "IX_MaintenanceChecklistAssignments_MaintenanceChecklistId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_MaintenanceActivityId",
                table: "MaintenanceChecklistAssignments",
                newName: "IX_MaintenanceChecklistAssignments_MaintenanceActivityId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_CatalogId",
                table: "MaintenanceChecklistAssignments",
                newName: "IX_MaintenanceChecklistAssignments_CatalogId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_CatalogCategoryId",
                table: "MaintenanceChecklistAssignments",
                newName: "IX_MaintenanceChecklistAssignments_CatalogCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_AssetId",
                table: "MaintenanceChecklistAssignments",
                newName: "IX_MaintenanceChecklistAssignments_AssetId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_ActivityReportAttributeId",
                table: "MaintenanceChecklistAssignments",
                newName: "IX_MaintenanceChecklistAssignments_ActivityReportAttributeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaintenanceChecklistResults",
                table: "MaintenanceChecklistResults",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaintenanceChecklists",
                table: "MaintenanceChecklists",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaintenanceChecklistAssignments",
                table: "MaintenanceChecklistAssignments",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "MaintenanceEventTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceEventTypes", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_ActivityReportAttributes_ActivityReportAttributeId",
                table: "MaintenanceChecklistAssignments",
                column: "ActivityReportAttributeId",
                principalTable: "ActivityReportAttributes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_Assets_AssetId",
                table: "MaintenanceChecklistAssignments",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_CatalogCategories_CatalogCategoryId",
                table: "MaintenanceChecklistAssignments",
                column: "CatalogCategoryId",
                principalTable: "CatalogCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_Catalogs_CatalogId",
                table: "MaintenanceChecklistAssignments",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_MaintenanceActivities_MaintenanceActivityId",
                table: "MaintenanceChecklistAssignments",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_MaintenanceChecklists_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignments",
                column: "MaintenanceChecklistId",
                principalTable: "MaintenanceChecklists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_ActivityReportAttributeValues_ActivityReportAttributeValueId",
                table: "MaintenanceChecklistResults",
                column: "ActivityReportAttributeValueId",
                principalTable: "ActivityReportAttributeValues",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_AssetStatuses_AssetStatusId",
                table: "MaintenanceChecklistResults",
                column: "AssetStatusId",
                principalTable: "AssetStatuses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_MaintenanceActivityResults_MaintenanceActivityResultId",
                table: "MaintenanceChecklistResults",
                column: "MaintenanceActivityResultId",
                principalTable: "MaintenanceActivityResults",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_MaintenanceChecklists_MaintenanceChecklistId",
                table: "MaintenanceChecklistResults",
                column: "MaintenanceChecklistId",
                principalTable: "MaintenanceChecklists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignments_ActivityReportAttributes_ActivityReportAttributeId",
                table: "MaintenanceChecklistAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignments_Assets_AssetId",
                table: "MaintenanceChecklistAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignments_CatalogCategories_CatalogCategoryId",
                table: "MaintenanceChecklistAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignments_Catalogs_CatalogId",
                table: "MaintenanceChecklistAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignments_MaintenanceActivities_MaintenanceActivityId",
                table: "MaintenanceChecklistAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistAssignments_MaintenanceChecklists_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResults_ActivityReportAttributeValues_ActivityReportAttributeValueId",
                table: "MaintenanceChecklistResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResults_AssetStatuses_AssetStatusId",
                table: "MaintenanceChecklistResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResults_MaintenanceActivityResults_MaintenanceActivityResultId",
                table: "MaintenanceChecklistResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResults_MaintenanceChecklists_MaintenanceChecklistId",
                table: "MaintenanceChecklistResults");

            migrationBuilder.DropTable(
                name: "MaintenanceEventTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaintenanceChecklists",
                table: "MaintenanceChecklists");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaintenanceChecklistResults",
                table: "MaintenanceChecklistResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaintenanceChecklistAssignments",
                table: "MaintenanceChecklistAssignments");

            migrationBuilder.RenameTable(
                name: "MaintenanceChecklists",
                newName: "MaintenanceChecklistEntity");

            migrationBuilder.RenameTable(
                name: "MaintenanceChecklistResults",
                newName: "MaintenanceChecklistResultEntity");

            migrationBuilder.RenameTable(
                name: "MaintenanceChecklistAssignments",
                newName: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistResults_MaintenanceChecklistId",
                table: "MaintenanceChecklistResultEntity",
                newName: "IX_MaintenanceChecklistResultEntity_MaintenanceChecklistId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistResults_MaintenanceActivityResultId",
                table: "MaintenanceChecklistResultEntity",
                newName: "IX_MaintenanceChecklistResultEntity_MaintenanceActivityResultId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistResults_AssetStatusId",
                table: "MaintenanceChecklistResultEntity",
                newName: "IX_MaintenanceChecklistResultEntity_AssetStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistResults_ActivityReportAttributeValueId",
                table: "MaintenanceChecklistResultEntity",
                newName: "IX_MaintenanceChecklistResultEntity_ActivityReportAttributeValueId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignments_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignmentEntity",
                newName: "IX_MaintenanceChecklistAssignmentEntity_MaintenanceChecklistId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignments_MaintenanceActivityId",
                table: "MaintenanceChecklistAssignmentEntity",
                newName: "IX_MaintenanceChecklistAssignmentEntity_MaintenanceActivityId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignments_CatalogId",
                table: "MaintenanceChecklistAssignmentEntity",
                newName: "IX_MaintenanceChecklistAssignmentEntity_CatalogId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignments_CatalogCategoryId",
                table: "MaintenanceChecklistAssignmentEntity",
                newName: "IX_MaintenanceChecklistAssignmentEntity_CatalogCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignments_AssetId",
                table: "MaintenanceChecklistAssignmentEntity",
                newName: "IX_MaintenanceChecklistAssignmentEntity_AssetId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceChecklistAssignments_ActivityReportAttributeId",
                table: "MaintenanceChecklistAssignmentEntity",
                newName: "IX_MaintenanceChecklistAssignmentEntity_ActivityReportAttributeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaintenanceChecklistEntity",
                table: "MaintenanceChecklistEntity",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaintenanceChecklistResultEntity",
                table: "MaintenanceChecklistResultEntity",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaintenanceChecklistAssignmentEntity",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_ActivityReportAttributes_ActivityReportAttributeId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "ActivityReportAttributeId",
                principalTable: "ActivityReportAttributes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_Assets_AssetId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_CatalogCategories_CatalogCategoryId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "CatalogCategoryId",
                principalTable: "CatalogCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_Catalogs_CatalogId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_MaintenanceActivities_MaintenanceActivityId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignmentEntity_MaintenanceChecklistEntity_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "MaintenanceChecklistId",
                principalTable: "MaintenanceChecklistEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResultEntity_ActivityReportAttributeValues_ActivityReportAttributeValueId",
                table: "MaintenanceChecklistResultEntity",
                column: "ActivityReportAttributeValueId",
                principalTable: "ActivityReportAttributeValues",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResultEntity_AssetStatuses_AssetStatusId",
                table: "MaintenanceChecklistResultEntity",
                column: "AssetStatusId",
                principalTable: "AssetStatuses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResultEntity_MaintenanceActivityResults_MaintenanceActivityResultId",
                table: "MaintenanceChecklistResultEntity",
                column: "MaintenanceActivityResultId",
                principalTable: "MaintenanceActivityResults",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResultEntity_MaintenanceChecklistEntity_MaintenanceChecklistId",
                table: "MaintenanceChecklistResultEntity",
                column: "MaintenanceChecklistId",
                principalTable: "MaintenanceChecklistEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
