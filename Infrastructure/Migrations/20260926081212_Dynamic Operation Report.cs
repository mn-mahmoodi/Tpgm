using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DynamicOperationReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReportActivityDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActivityTypeId = table.Column<int>(type: "int", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    UnitNumber = table.Column<int>(type: "int", nullable: true),
                    RequiresPerformedFlag = table.Column<bool>(type: "bit", nullable: false),
                    RequiresNote = table.Column<bool>(type: "bit", nullable: false),
                    RequiresDuration = table.Column<bool>(type: "bit", nullable: false),
                    RequiresNumericValue = table.Column<bool>(type: "bit", nullable: false),
                    NumericFieldLabel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumericFieldUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    DisplayGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportActivityDefinitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportActivityDefinitions_SystemEnums_ActivityTypeId",
                        column: x => x.ActivityTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportActivityDefinitions_SystemEnums_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportFieldDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldTypeId = table.Column<int>(type: "int", nullable: false),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    UnitNumber = table.Column<int>(type: "int", nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Step = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxLength = table.Column<int>(type: "int", nullable: true),
                    EnumTypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllowMultipleValues = table.Column<bool>(type: "bit", nullable: false),
                    VisibilityConditionJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    DisplayGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportTypeId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportFieldDefinitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportFieldDefinitions_SystemEnums_FieldTypeId",
                        column: x => x.FieldTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportFieldDefinitions_SystemEnums_ReportTypeId",
                        column: x => x.ReportTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportFieldDefinitions_SystemEnums_ScopeId",
                        column: x => x.ScopeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportActivityResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    ActivityDefinitionId = table.Column<int>(type: "int", nullable: false),
                    IsPerformed = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PerformedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PerformedById = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportActivityResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_ReportActivityDefinitions_ActivityDefinitionId",
                        column: x => x.ActivityDefinitionId,
                        principalTable: "ReportActivityDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportActivityResults_Users_PerformedById",
                        column: x => x.PerformedById,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ReportFieldValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    FieldDefinitionId = table.Column<int>(type: "int", nullable: false),
                    StringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BooleanValue = table.Column<bool>(type: "bit", nullable: true),
                    DateValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeValue = table.Column<TimeSpan>(type: "time", nullable: true),
                    JsonValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportFieldValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportFieldValues_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReportFieldValues_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportFieldValues_ReportFieldDefinitions_FieldDefinitionId",
                        column: x => x.FieldDefinitionId,
                        principalTable: "ReportFieldDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityDefinitions_ActivityKey",
                table: "ReportActivityDefinitions",
                column: "ActivityKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityDefinitions_ActivityTypeId",
                table: "ReportActivityDefinitions",
                column: "ActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityDefinitions_ScopeId",
                table: "ReportActivityDefinitions",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_ActivityDefinitionId",
                table: "ReportActivityResults",
                column: "ActivityDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_OperationReportId_ActivityDefinitionId",
                table: "ReportActivityResults",
                columns: new[] { "OperationReportId", "ActivityDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_OperationReportItemId",
                table: "ReportActivityResults",
                column: "OperationReportItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportActivityResults_PerformedById",
                table: "ReportActivityResults",
                column: "PerformedById");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldDefinitions_FieldKey",
                table: "ReportFieldDefinitions",
                column: "FieldKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldDefinitions_FieldTypeId",
                table: "ReportFieldDefinitions",
                column: "FieldTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldDefinitions_ReportTypeId",
                table: "ReportFieldDefinitions",
                column: "ReportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldDefinitions_ScopeId_UnitNumber_IsActive",
                table: "ReportFieldDefinitions",
                columns: new[] { "ScopeId", "UnitNumber", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldValues_FieldDefinitionId",
                table: "ReportFieldValues",
                column: "FieldDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldValues_OperationReportId_FieldDefinitionId",
                table: "ReportFieldValues",
                columns: new[] { "OperationReportId", "FieldDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ReportFieldValues_OperationReportItemId_FieldDefinitionId",
                table: "ReportFieldValues",
                columns: new[] { "OperationReportItemId", "FieldDefinitionId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReportActivityResults");

            migrationBuilder.DropTable(
                name: "ReportFieldValues");

            migrationBuilder.DropTable(
                name: "ReportActivityDefinitions");

            migrationBuilder.DropTable(
                name: "ReportFieldDefinitions");
        }
    }
}
