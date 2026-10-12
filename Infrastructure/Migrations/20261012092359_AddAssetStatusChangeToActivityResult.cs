using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetStatusChangeToActivityResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NewAssetStatusId",
                table: "MaintenanceActivityResults",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PreviousAssetStatusId",
                table: "MaintenanceActivityResults",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResultingAssetStatusId",
                table: "MaintenanceActivityResults",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SourceMaintenanceActivityResultId",
                table: "AssetStatuses",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "SystemEnums",
                columns: new[] { "Id", "BadgeColor", "Code", "Color", "CreateDate", "CreatedBy", "Description", "DisplayOrder", "Icon", "IsActive", "IsDeleted", "IsSystem", "LocalizationKey", "Metadata", "ModifiedBy", "ModifyDate", "Name", "ParentId", "Title" },
                values: new object[] { 7318, null, 8, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 8, null, true, false, true, null, null, null, null, "MaintenanceActivity", 7301, "فعالیت نگهداری" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_NewAssetStatusId",
                table: "MaintenanceActivityResults",
                column: "NewAssetStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_PreviousAssetStatusId",
                table: "MaintenanceActivityResults",
                column: "PreviousAssetStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_ResultingAssetStatusId",
                table: "MaintenanceActivityResults",
                column: "ResultingAssetStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_SourceMaintenanceActivityResultId",
                table: "AssetStatuses",
                column: "SourceMaintenanceActivityResultId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_MaintenanceActivityResults_SourceMaintenanceActivityResultId",
                table: "AssetStatuses",
                column: "SourceMaintenanceActivityResultId",
                principalTable: "MaintenanceActivityResults",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_AssetStatuses_ResultingAssetStatusId",
                table: "MaintenanceActivityResults",
                column: "ResultingAssetStatusId",
                principalTable: "AssetStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_SystemEnums_NewAssetStatusId",
                table: "MaintenanceActivityResults",
                column: "NewAssetStatusId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_SystemEnums_PreviousAssetStatusId",
                table: "MaintenanceActivityResults",
                column: "PreviousAssetStatusId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_MaintenanceActivityResults_SourceMaintenanceActivityResultId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_AssetStatuses_ResultingAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_SystemEnums_NewAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_SystemEnums_PreviousAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivityResults_NewAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivityResults_PreviousAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivityResults_ResultingAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropIndex(
                name: "IX_AssetStatuses_SourceMaintenanceActivityResultId",
                table: "AssetStatuses");

            migrationBuilder.DeleteData(
                table: "SystemEnums",
                keyColumn: "Id",
                keyValue: 7318);

            migrationBuilder.DropColumn(
                name: "NewAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropColumn(
                name: "PreviousAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropColumn(
                name: "ResultingAssetStatusId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropColumn(
                name: "SourceMaintenanceActivityResultId",
                table: "AssetStatuses");
        }
    }
}
