using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorMaintenanceResultsWithPolymorphicUsage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkOrderParts");

            migrationBuilder.DropTable(
                name: "WorkOrderPersonnel");

            migrationBuilder.AddColumn<int>(
                name: "MaintenanceActivityResultId",
                table: "WorkOrderTasks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaintenanceActivityResultId",
                table: "ReportActivityResults",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MaintenanceActivityResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    SourceTypeId = table.Column<int>(type: "int", nullable: false),
                    SourceId = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: true),
                    ResultStatusId = table.Column<int>(type: "int", nullable: false),
                    Findings = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Recommendations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PerformedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceActivityResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_SystemEnums_ResultStatusId",
                        column: x => x.ResultStatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_SystemEnums_SourceTypeId",
                        column: x => x.SourceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_Users_PerformedById",
                        column: x => x.PerformedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_Users_VerifiedById",
                        column: x => x.VerifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenancePartUsages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceActivityResultId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SerialNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenancePartUsages", x => x.Id);
                    table.CheckConstraint("CK_MaintenancePartUsage_OneOwner", "(CASE WHEN WorkOrderId IS NULL THEN 0 ELSE 1 END +  CASE WHEN MaintenanceActivityResultId IS NULL THEN 0 ELSE 1 END) <= 1");
                    table.ForeignKey(
                        name: "FK_MaintenancePartUsages_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenancePartUsages_MaintenanceActivityResults_MaintenanceActivityResultId",
                        column: x => x.MaintenanceActivityResultId,
                        principalTable: "MaintenanceActivityResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaintenancePartUsages_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MaintenancePersonnelUsages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceActivityResultId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    HoursWorked = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenancePersonnelUsages", x => x.Id);
                    table.CheckConstraint("CK_MaintenancePersonnelUsage_OneOwner", "(CASE WHEN WorkOrderId IS NULL THEN 0 ELSE 1 END +  CASE WHEN MaintenanceActivityResultId IS NULL THEN 0 ELSE 1 END) <= 1");
                    table.ForeignKey(
                        name: "FK_MaintenancePersonnelUsages_MaintenanceActivityResults_MaintenanceActivityResultId",
                        column: x => x.MaintenanceActivityResultId,
                        principalTable: "MaintenanceActivityResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaintenancePersonnelUsages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenancePersonnelUsages_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_MaintenanceActivityResultId",
                table: "WorkOrderTasks",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_MaintenanceActivityResultId",
                table: "ReportActivityResults",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_AssetId_StartTime",
                table: "MaintenanceActivityResults",
                columns: new[] { "AssetId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_MaintenanceActivityId_StartTime",
                table: "MaintenanceActivityResults",
                columns: new[] { "MaintenanceActivityId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_PerformedById",
                table: "MaintenanceActivityResults",
                column: "PerformedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_ResultStatusId_StartTime",
                table: "MaintenanceActivityResults",
                columns: new[] { "ResultStatusId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_SourceTypeId_SourceId",
                table: "MaintenanceActivityResults",
                columns: new[] { "SourceTypeId", "SourceId" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_VerifiedById",
                table: "MaintenanceActivityResults",
                column: "VerifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_CatalogId",
                table: "MaintenancePartUsages",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_MaintenanceActivityResultId",
                table: "MaintenancePartUsages",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_WorkOrderId",
                table: "MaintenancePartUsages",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_MaintenanceActivityResultId",
                table: "MaintenancePersonnelUsages",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_UserId",
                table: "MaintenancePersonnelUsages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_WorkOrderId",
                table: "MaintenancePersonnelUsages",
                column: "WorkOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportActivityResults_MaintenanceActivityResults_MaintenanceActivityResultId",
                table: "ReportActivityResults",
                column: "MaintenanceActivityResultId",
                principalTable: "MaintenanceActivityResults",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrderTasks_MaintenanceActivityResults_MaintenanceActivityResultId",
                table: "WorkOrderTasks",
                column: "MaintenanceActivityResultId",
                principalTable: "MaintenanceActivityResults",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportActivityResults_MaintenanceActivityResults_MaintenanceActivityResultId",
                table: "ReportActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrderTasks_MaintenanceActivityResults_MaintenanceActivityResultId",
                table: "WorkOrderTasks");

            migrationBuilder.DropTable(
                name: "MaintenancePartUsages");

            migrationBuilder.DropTable(
                name: "MaintenancePersonnelUsages");

            migrationBuilder.DropTable(
                name: "MaintenanceActivityResults");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrderTasks_MaintenanceActivityResultId",
                table: "WorkOrderTasks");

            migrationBuilder.DropIndex(
                name: "IX_ReportActivityResults_MaintenanceActivityResultId",
                table: "ReportActivityResults");

            migrationBuilder.DropColumn(
                name: "MaintenanceActivityResultId",
                table: "WorkOrderTasks");

            migrationBuilder.DropColumn(
                name: "MaintenanceActivityResultId",
                table: "ReportActivityResults");

            migrationBuilder.CreateTable(
                name: "WorkOrderParts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderParts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderParts_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderParts_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkOrderPersonnel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    HoursWorked = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderPersonnel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderPersonnel_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderPersonnel_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderParts_CatalogId",
                table: "WorkOrderParts",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderParts_WorkOrderId",
                table: "WorkOrderParts",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderPersonnel_UserId",
                table: "WorkOrderPersonnel",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderPersonnel_WorkOrderId",
                table: "WorkOrderPersonnel",
                column: "WorkOrderId");
        }
    }
}
