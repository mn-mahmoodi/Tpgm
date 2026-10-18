using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddChecklist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaintenanceChecklistEntity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InputTypeId = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceChecklistEntity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceChecklistAssignmentEntity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceChecklistId = table.Column<int>(type: "int", nullable: false),
                    CatalogCategoryId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: true),
                    ActivityReportAttributeId = table.Column<int>(type: "int", nullable: true),
                    InheritedFromAssignmentId = table.Column<int>(type: "int", nullable: true),
                    IsCustomized = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceChecklistAssignmentEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignmentEntity_ActivityReportAttributes_ActivityReportAttributeId",
                        column: x => x.ActivityReportAttributeId,
                        principalTable: "ActivityReportAttributes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignmentEntity_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignmentEntity_CatalogCategories_CatalogCategoryId",
                        column: x => x.CatalogCategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignmentEntity_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignmentEntity_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignmentEntity_MaintenanceChecklistEntity_MaintenanceChecklistId",
                        column: x => x.MaintenanceChecklistId,
                        principalTable: "MaintenanceChecklistEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceChecklistResultEntity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceChecklistId = table.Column<int>(type: "int", nullable: false),
                    MaintenanceActivityResultId = table.Column<int>(type: "int", nullable: true),
                    AssetStatusId = table.Column<int>(type: "int", nullable: true),
                    ActivityReportAttributeValueId = table.Column<int>(type: "int", nullable: true),
                    BooleanValue = table.Column<bool>(type: "bit", nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TextValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceChecklistResultEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResultEntity_ActivityReportAttributeValues_ActivityReportAttributeValueId",
                        column: x => x.ActivityReportAttributeValueId,
                        principalTable: "ActivityReportAttributeValues",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResultEntity_AssetStatuses_AssetStatusId",
                        column: x => x.AssetStatusId,
                        principalTable: "AssetStatuses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResultEntity_MaintenanceActivityResults_MaintenanceActivityResultId",
                        column: x => x.MaintenanceActivityResultId,
                        principalTable: "MaintenanceActivityResults",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResultEntity_MaintenanceChecklistEntity_MaintenanceChecklistId",
                        column: x => x.MaintenanceChecklistId,
                        principalTable: "MaintenanceChecklistEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_ActivityReportAttributeId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "ActivityReportAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_AssetId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_CatalogCategoryId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "CatalogCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_CatalogId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_MaintenanceActivityId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignmentEntity_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignmentEntity",
                column: "MaintenanceChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResultEntity_ActivityReportAttributeValueId",
                table: "MaintenanceChecklistResultEntity",
                column: "ActivityReportAttributeValueId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResultEntity_AssetStatusId",
                table: "MaintenanceChecklistResultEntity",
                column: "AssetStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResultEntity_MaintenanceActivityResultId",
                table: "MaintenanceChecklistResultEntity",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResultEntity_MaintenanceChecklistId",
                table: "MaintenanceChecklistResultEntity",
                column: "MaintenanceChecklistId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaintenanceChecklistAssignmentEntity");

            migrationBuilder.DropTable(
                name: "MaintenanceChecklistResultEntity");

            migrationBuilder.DropTable(
                name: "MaintenanceChecklistEntity");
        }
    }
}
