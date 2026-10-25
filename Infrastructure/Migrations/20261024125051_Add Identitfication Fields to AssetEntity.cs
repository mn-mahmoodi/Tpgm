using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentitficationFieldstoAssetEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AssetEntityId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CatalogEntityId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSystemDefault",
                table: "Catalogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CountryOfOrigin",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Assets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentityCardImageUrl",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InstallationDate",
                table: "Assets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSystemDefault",
                table: "Assets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ManualDocumentUrl",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Manufacturer",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoomNumber",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceIntervalDays",
                table: "Assets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TechnicalSpecsJson",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WarrantyEndDate",
                table: "Assets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WarrantyStartDate",
                table: "Assets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "MaintenanceActivities",
                keyColumn: "Id",
                keyValue: 9001,
                columns: new[] { "AssetEntityId", "CatalogEntityId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "MaintenanceActivities",
                keyColumn: "Id",
                keyValue: 9002,
                columns: new[] { "AssetEntityId", "CatalogEntityId" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_AssetEntityId",
                table: "MaintenanceActivities",
                column: "AssetEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_CatalogEntityId",
                table: "MaintenanceActivities",
                column: "CatalogEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_DepartmentId",
                table: "Assets",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_SystemEnums_DepartmentId",
                table: "Assets",
                column: "DepartmentId",
                principalTable: "SystemEnums",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_Assets_AssetEntityId",
                table: "MaintenanceActivities",
                column: "AssetEntityId",
                principalTable: "Assets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_Catalogs_CatalogEntityId",
                table: "MaintenanceActivities",
                column: "CatalogEntityId",
                principalTable: "Catalogs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_SystemEnums_DepartmentId",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_Assets_AssetEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_Catalogs_CatalogEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_AssetEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_CatalogEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_Assets_DepartmentId",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "AssetEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "CatalogEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "IsSystemDefault",
                table: "Catalogs");

            migrationBuilder.DropColumn(
                name: "CountryOfOrigin",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "IdentityCardImageUrl",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "InstallationDate",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "IsSystemDefault",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "ManualDocumentUrl",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "Manufacturer",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "RoomNumber",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "ServiceIntervalDays",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "TechnicalSpecsJson",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "WarrantyEndDate",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "WarrantyStartDate",
                table: "Assets");
        }
    }
}
