using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetLocationHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_Assets_AssetEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceActivities_AssetEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.DropColumn(
                name: "AssetEntityId",
                table: "MaintenanceActivities");

            migrationBuilder.AddColumn<string>(
                name: "LocationBasedCode",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AssetLocationHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HolderId = table.Column<int>(type: "int", nullable: true),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedById = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetLocationHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetLocationHistories_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetLocationHistories_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetLocationHistories_Members_HolderId",
                        column: x => x.HolderId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetLocationHistories_Users_ChangedById",
                        column: x => x.ChangedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_AssetId",
                table: "AssetLocationHistories",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_ChangedById",
                table: "AssetLocationHistories",
                column: "ChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_HolderId",
                table: "AssetLocationHistories",
                column: "HolderId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_LocationId",
                table: "AssetLocationHistories",
                column: "LocationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetLocationHistories");

            migrationBuilder.DropColumn(
                name: "LocationBasedCode",
                table: "Assets");

            migrationBuilder.AddColumn<int>(
                name: "AssetEntityId",
                table: "MaintenanceActivities",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "MaintenanceActivities",
                keyColumn: "Id",
                keyValue: 9001,
                column: "AssetEntityId",
                value: null);

            migrationBuilder.UpdateData(
                table: "MaintenanceActivities",
                keyColumn: "Id",
                keyValue: 9002,
                column: "AssetEntityId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_AssetEntityId",
                table: "MaintenanceActivities",
                column: "AssetEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_Assets_AssetEntityId",
                table: "MaintenanceActivities",
                column: "AssetEntityId",
                principalTable: "Assets",
                principalColumn: "Id");
        }
    }
}
