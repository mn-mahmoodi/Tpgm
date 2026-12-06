using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteActivityReportItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReportAttributeValues_ActivityReportItems_ActivityReportItemId",
                table: "ActivityReportAttributeValues");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatusHistories_ActivityReportItems_ActivityReportItemEntityId",
                table: "AssetStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReportItems_ActivityReportItemEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropTable(
                name: "ActivityReportItems");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivityResults_ActivityReportItemEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropIndex(
                name: "IX_AssetStatusHistories_ActivityReportItemEntityId",
                table: "AssetStatusHistories");

            migrationBuilder.DropIndex(
                name: "IX_ActivityReportAttributeValues_ActivityReportItemId_AttributeId",
                table: "ActivityReportAttributeValues");

            migrationBuilder.DropColumn(
                name: "ActivityReportItemEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropColumn(
                name: "ActivityReportItemEntityId",
                table: "AssetStatusHistories");

            migrationBuilder.DropColumn(
                name: "ActivityReportItemId",
                table: "ActivityReportAttributeValues");

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "ActivityReportAttributeValues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "GridBreakBefore",
                table: "ActivityReportAttributeValues",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "GridCols",
                table: "ActivityReportAttributeValues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "GridMobileFullWidth",
                table: "ActivityReportAttributeValues",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "GridRows",
                table: "ActivityReportAttributeValues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ScopeId",
                table: "ActivityReportAttributeValues",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "ActivityReportAttributeValues");

            migrationBuilder.DropColumn(
                name: "GridBreakBefore",
                table: "ActivityReportAttributeValues");

            migrationBuilder.DropColumn(
                name: "GridCols",
                table: "ActivityReportAttributeValues");

            migrationBuilder.DropColumn(
                name: "GridMobileFullWidth",
                table: "ActivityReportAttributeValues");

            migrationBuilder.DropColumn(
                name: "GridRows",
                table: "ActivityReportAttributeValues");

            migrationBuilder.DropColumn(
                name: "ScopeId",
                table: "ActivityReportAttributeValues");

            migrationBuilder.AddColumn<int>(
                name: "ActivityReportItemEntityId",
                table: "MaintenanceActivityResults",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ActivityReportItemEntityId",
                table: "AssetStatusHistories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ActivityReportItemId",
                table: "ActivityReportAttributeValues",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ActivityReportItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityReportId = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GeneralNote = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityReportItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityReportItems_ActivityReports_ActivityReportId",
                        column: x => x.ActivityReportId,
                        principalTable: "ActivityReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActivityReportItems_SystemEnums_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActivityReportItems_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActivityReportItems_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_ActivityReportItemEntityId",
                table: "MaintenanceActivityResults",
                column: "ActivityReportItemEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatusHistories_ActivityReportItemEntityId",
                table: "AssetStatusHistories",
                column: "ActivityReportItemEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeValues_ActivityReportItemId_AttributeId",
                table: "ActivityReportAttributeValues",
                columns: new[] { "ActivityReportItemId", "AttributeId" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportItems_ActivityReportId",
                table: "ActivityReportItems",
                column: "ActivityReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportItems_CreatedById",
                table: "ActivityReportItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportItems_ModifiedById",
                table: "ActivityReportItems",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportItems_ScopeId",
                table: "ActivityReportItems",
                column: "ScopeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeValues_ActivityReportItems_ActivityReportItemId",
                table: "ActivityReportAttributeValues",
                column: "ActivityReportItemId",
                principalTable: "ActivityReportItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatusHistories_ActivityReportItems_ActivityReportItemEntityId",
                table: "AssetStatusHistories",
                column: "ActivityReportItemEntityId",
                principalTable: "ActivityReportItems",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReportItems_ActivityReportItemEntityId",
                table: "MaintenanceActivityResults",
                column: "ActivityReportItemEntityId",
                principalTable: "ActivityReportItems",
                principalColumn: "Id");
        }
    }
}
