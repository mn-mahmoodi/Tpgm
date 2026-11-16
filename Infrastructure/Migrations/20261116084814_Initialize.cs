using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initialize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActivityReportAttributeAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    ReportTypeId = table.Column<int>(type: "int", nullable: false),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    DisplayGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    VisibilityConditionJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GridCols = table.Column<int>(type: "int", nullable: false),
                    GridRows = table.Column<int>(type: "int", nullable: false),
                    GridBreakBefore = table.Column<bool>(type: "bit", nullable: false),
                    GridMobileFullWidth = table.Column<bool>(type: "bit", nullable: false),
                    GridOrder = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityReportAttributeAssignments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityReportAttributes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<short>(type: "smallint", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: true),
                    StatusTypeId = table.Column<int>(type: "int", nullable: true),
                    AttributeKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FieldType = table.Column<short>(type: "smallint", nullable: true),
                    DefaultValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Step = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxLength = table.Column<int>(type: "int", nullable: true),
                    EnumTypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllowMultipleValues = table.Column<bool>(type: "bit", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    Placeholder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HelpText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiresPerformedFlag = table.Column<bool>(type: "bit", nullable: false),
                    RequiresNote = table.Column<bool>(type: "bit", nullable: false),
                    RequiresDuration = table.Column<bool>(type: "bit", nullable: false),
                    RequiresNumericValue = table.Column<bool>(type: "bit", nullable: false),
                    RequiresTime = table.Column<bool>(type: "bit", nullable: false),
                    RequiresDoer = table.Column<bool>(type: "bit", nullable: false),
                    NumericFieldLabel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumericFieldUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityReportAttributes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityReportAttributeValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityReportId = table.Column<int>(type: "int", nullable: false),
                    ActivityReportItemId = table.Column<int>(type: "int", nullable: true),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    StringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BooleanValue = table.Column<bool>(type: "bit", nullable: true),
                    DateValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeValue = table.Column<TimeSpan>(type: "time", nullable: true),
                    JsonValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityReportAttributeValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityReportAttributeValues_ActivityReportAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "ActivityReportAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ActivityReportItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityReportId = table.Column<int>(type: "int", nullable: false),
                    GeneralNote = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityReportItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportTypeId = table.Column<int>(type: "int", nullable: true),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    Visibility = table.Column<short>(type: "smallint", nullable: false),
                    ShiftType = table.Column<short>(type: "smallint", nullable: true),
                    ReportDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WorkReport = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    NextReportRemarks = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    VisibilityChangedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VisibilityChangedById = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityReportTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityReportTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                });

            migrationBuilder.CreateTable(
                name: "AssetAttributes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    AttributeTypeId = table.Column<int>(type: "int", nullable: false),
                    AttributeValueId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetAttributes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetComponents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentAssetId = table.Column<int>(type: "int", nullable: false),
                    ComponentType = table.Column<short>(type: "smallint", nullable: false),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    ChildAssetId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetComponents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetLocationHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HolderId = table.Column<int>(type: "int", nullable: true),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ChangedById = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetLocationHistories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    AssetNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TagNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LocationBasedCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Barcode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RFID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QRCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ParentAssetId = table.Column<int>(type: "int", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    CurrentHolderId = table.Column<int>(type: "int", nullable: true),
                    Criticality = table.Column<short>(type: "smallint", nullable: true),
                    IsSafetyCritical = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    Condition = table.Column<short>(type: "smallint", nullable: true),
                    LifecycleState = table.Column<short>(type: "smallint", nullable: true),
                    Supplier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PurchaseOrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InstallationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CommissioningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DecommissionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DisposalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WarrantyStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WarrantyEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TechnicalSpecs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Manufacturer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsCalibrationRequired = table.Column<bool>(type: "bit", nullable: false),
                    CalibrationIntervalDays = table.Column<int>(type: "int", nullable: true),
                    IsSystemDefault = table.Column<bool>(type: "bit", nullable: false),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    Origin = table.Column<short>(type: "smallint", nullable: false),
                    Visibility = table.Column<short>(type: "smallint", nullable: false),
                    VisibilityChangedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VisibilityChangedById = table.Column<int>(type: "int", nullable: true),
                    LastPMDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextPMDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastCorrectiveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastFailureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CurrentOperatingHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CurrentOperatingCycles = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalOperatingHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalFailureCount = table.Column<int>(type: "int", nullable: true),
                    MTBFHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MTTRHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AvailabilityPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalMaintenanceCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OpenWorkOrderCount = table.Column<int>(type: "int", nullable: true),
                    LastCalibrationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextCalibrationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KpiLastUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsUnderWarranty = table.Column<bool>(type: "bit", nullable: false, computedColumnSql: "CASE WHEN [WarrantyEndDate] IS NOT NULL AND [WarrantyEndDate] > GETUTCDATE() THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END", stored: false),
                    AgeInDays = table.Column<int>(type: "int", nullable: true, computedColumnSql: "CASE WHEN [CommissioningDate] IS NULL THEN NULL ELSE DATEDIFF(DAY, [CommissioningDate], GETUTCDATE()) END", stored: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assets_Assets_ParentAssetId",
                        column: x => x.ParentAssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssetStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    PreviousStatus = table.Column<short>(type: "smallint", nullable: true),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChangeSourceType = table.Column<short>(type: "smallint", nullable: false),
                    SourceId = table.Column<int>(type: "int", nullable: true),
                    ActivityReportId = table.Column<int>(type: "int", nullable: true),
                    ActivityReportItemId = table.Column<int>(type: "int", nullable: true),
                    AttributeId = table.Column<int>(type: "int", nullable: true),
                    SourceMaintenanceActivityResultId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ChangedById = table.Column<int>(type: "int", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssetTransactionEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_ActivityReportAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "ActivityReportAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_ActivityReportItems_ActivityReportItemId",
                        column: x => x.ActivityReportItemId,
                        principalTable: "ActivityReportItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_ActivityReports_ActivityReportId",
                        column: x => x.ActivityReportId,
                        principalTable: "ActivityReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetStatuses_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssetTaggings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    TagType = table.Column<short>(type: "smallint", nullable: false),
                    TagValue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TaggingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TaggedById = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VerifiedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetTaggings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetTaggings_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssetTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhysicalAssetId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    IssuedById = table.Column<int>(type: "int", nullable: true),
                    ReceivedById = table.Column<int>(type: "int", nullable: true),
                    TransactionType = table.Column<short>(type: "smallint", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    RenewalCount = table.Column<int>(type: "int", nullable: false),
                    CheckOutCondition = table.Column<short>(type: "smallint", nullable: true),
                    CheckInCondition = table.Column<short>(type: "smallint", nullable: true),
                    CheckOutNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CheckInNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LateFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DamageFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ProcessingFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FeesPaid = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetTransactions_Assets_PhysicalAssetId",
                        column: x => x.PhysicalAssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Attachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceType = table.Column<short>(type: "smallint", nullable: false),
                    ReferenceId = table.Column<int>(type: "int", nullable: false),
                    AttachmentType = table.Column<short>(type: "smallint", nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThumbnailUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MimeType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: true),
                    DurationSeconds = table.Column<int>(type: "int", nullable: true),
                    Width = table.Column<int>(type: "int", nullable: true),
                    Height = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AltText = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SourceAttachmentId = table.Column<int>(type: "int", nullable: true),
                    OwnerType = table.Column<int>(type: "int", nullable: true),
                    IsInherited = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsOverridden = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ActivityReportEntityId = table.Column<int>(type: "int", nullable: true),
                    CatalogEntityId = table.Column<int>(type: "int", nullable: true),
                    CommentEntityId = table.Column<int>(type: "int", nullable: true),
                    TicketEntityId = table.Column<int>(type: "int", nullable: true),
                    WorkOrderEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attachments_ActivityReports_ActivityReportEntityId",
                        column: x => x.ActivityReportEntityId,
                        principalTable: "ActivityReports",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Attributes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttributeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AttributeGroup = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DataType = table.Column<short>(type: "smallint", nullable: false),
                    DefaultUnit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AllowedUnits = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ValidationRule = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DefaultValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AllowedValues = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: true),
                    MaxLength = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsSearchable = table.Column<bool>(type: "bit", nullable: false),
                    IsFilterable = table.Column<bool>(type: "bit", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibleInList = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibleInDetail = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibleInReports = table.Column<bool>(type: "bit", nullable: false),
                    Placeholder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HelpText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApplicableEntryTypes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ApplicableCategories = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsGlobal = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsSystemDefined = table.Column<bool>(type: "bit", nullable: false),
                    AllowCustomValues = table.Column<bool>(type: "bit", nullable: false),
                    IsMultiValue = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attributes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BorrowingPolicies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogItemId = table.Column<int>(type: "int", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    MemberType = table.Column<short>(type: "smallint", nullable: true),
                    BorrowingPeriodDays = table.Column<int>(type: "int", nullable: false),
                    MaxRenewals = table.Column<int>(type: "int", nullable: false),
                    RenewalPeriodDays = table.Column<int>(type: "int", nullable: false),
                    MaxItemsPerMember = table.Column<int>(type: "int", nullable: false),
                    MaxReservationsPerMember = table.Column<int>(type: "int", nullable: false),
                    ReservationHoldDays = table.Column<int>(type: "int", nullable: false),
                    DailyLateFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaxLateFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DamageFeeMultiplier = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    LostItemFeeMultiplier = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    AllowRenewals = table.Column<bool>(type: "bit", nullable: false),
                    AllowReservations = table.Column<bool>(type: "bit", nullable: false),
                    AllowHolds = table.Column<bool>(type: "bit", nullable: false),
                    MinimumMembershipDays = table.Column<int>(type: "int", nullable: false),
                    MemberEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowingPolicies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CatalogAttributeValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    AttributeValue = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    BooleanValue = table.Column<bool>(type: "bit", nullable: true),
                    DateValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    JsonValue = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    ValueSource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifiedById = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogAttributeValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogAttributeValues_Attributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "Attributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CatalogCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Code = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DeweyRangeStart = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DeweyRangeEnd = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LibraryOfCongressCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatalogCategories_CatalogCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Catalogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<short>(type: "smallint", nullable: false),
                    CirculationMode = table.Column<short>(type: "smallint", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AlternateCodes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Volume = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Dimensions = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Material = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TrackIndividualUnits = table.Column<bool>(type: "bit", nullable: false),
                    TrackSerialNumbers = table.Column<bool>(type: "bit", nullable: false),
                    TrackBatchNumbers = table.Column<bool>(type: "bit", nullable: false),
                    TrackExpiryDates = table.Column<bool>(type: "bit", nullable: false),
                    PrimaryWarehouseId = table.Column<int>(type: "int", nullable: true),
                    MinStockLevel = table.Column<int>(type: "int", nullable: true),
                    MaxStockLevel = table.Column<int>(type: "int", nullable: true),
                    ReorderPoint = table.Column<int>(type: "int", nullable: true),
                    LeadTimeDays = table.Column<int>(type: "int", nullable: true),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    RetailPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsObsolete = table.Column<bool>(type: "bit", nullable: false),
                    ObsoleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacementCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsSystemDefault = table.Column<bool>(type: "bit", nullable: false),
                    ExtendedMetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    Visibility = table.Column<short>(type: "smallint", nullable: false),
                    VisibilityChangedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VisibilityChangedById = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Catalogs_CatalogCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Catalogs_CatalogCategories_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceType = table.Column<short>(type: "smallint", nullable: false),
                    ReferenceId = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    HasAttachments = table.Column<bool>(type: "bit", nullable: false),
                    IsInternal = table.Column<bool>(type: "bit", nullable: false),
                    IsWorkflowAction = table.Column<bool>(type: "bit", nullable: false),
                    MetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TicketEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CostCenters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Type = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SubStoreWarehouseId = table.Column<int>(type: "int", nullable: true),
                    ParentCostCenterId = table.Column<int>(type: "int", nullable: true),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    LocationEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostCenters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CostCenters_CostCenters_ParentCostCenterId",
                        column: x => x.ParentCostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Fines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    TransactionId = table.Column<int>(type: "int", nullable: true),
                    PhysicalAssetId = table.Column<int>(type: "int", nullable: true),
                    FineType = table.Column<short>(type: "smallint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AmountPaid = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IssuedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaidDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsWaived = table.Column<bool>(type: "bit", nullable: false),
                    WaivedReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WaivedById = table.Column<int>(type: "int", nullable: true),
                    WaivedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fines_AssetTransactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "AssetTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Fines_Assets_PhysicalAssetId",
                        column: x => x.PhysicalAssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FiscalYears",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    ClosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FiscalYears", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HSEAssessments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeopleId = table.Column<int>(type: "int", nullable: false),
                    AssessmentMonth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ComplianceRate = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    TotalRecords = table.Column<int>(type: "int", nullable: false),
                    CompliantRecords = table.Column<int>(type: "int", nullable: false),
                    SalaryImpact = table.Column<bool>(type: "bit", nullable: false),
                    SalaryDeduction = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    SentToFinanceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HSEAssessments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HSEClearances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    ClearanceType = table.Column<short>(type: "smallint", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    Conditions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    RequestedById = table.Column<int>(type: "int", nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PermitRequirementId = table.Column<int>(type: "int", nullable: true),
                    IsolationCertificateId = table.Column<int>(type: "int", nullable: true),
                    GasTestCompleted = table.Column<bool>(type: "bit", nullable: false),
                    GasTestDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GasTestResults = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsSIMOPSConflict = table.Column<bool>(type: "bit", nullable: false),
                    SIMOPSResolution = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FireWatchPersonId = table.Column<int>(type: "int", nullable: true),
                    StandbyPersonId = table.Column<int>(type: "int", nullable: true),
                    RescuePlanApproved = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HSEClearances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HSERecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeopleId = table.Column<int>(type: "int", nullable: false),
                    SafetyOfficerId = table.Column<int>(type: "int", nullable: false),
                    RecordDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Month = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HelmetCompliant = table.Column<bool>(type: "bit", nullable: false),
                    SafetyShoesCompliant = table.Column<bool>(type: "bit", nullable: false),
                    HeadphonesCompliant = table.Column<bool>(type: "bit", nullable: false),
                    WorkClothesCompliant = table.Column<bool>(type: "bit", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ApprovedByManagerId = table.Column<int>(type: "int", nullable: true),
                    ManagerApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManagerComments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HSERecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InventoryBalances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LotNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManufactureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    QuantityOnHand = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    QuantityReserved = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    QuantityInTransit = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CostMethod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LastReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastIssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastCountDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryBalances_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_InventoryBalances_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<short>(type: "smallint", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Capacity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    UsedCapacity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WarehouseEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Locations_Locations_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceActivities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ActivityCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedDurationMinutes = table.Column<int>(type: "int", nullable: true),
                    RequiredSkillLevel = table.Column<short>(type: "smallint", nullable: true),
                    ExecutionLevel = table.Column<short>(type: "smallint", nullable: true),
                    CrewSize = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    ActivityType = table.Column<short>(type: "smallint", nullable: true),
                    TaskType = table.Column<short>(type: "smallint", nullable: true),
                    Criticality = table.Column<short>(type: "smallint", nullable: true),
                    TriggerType = table.Column<short>(type: "smallint", nullable: true),
                    IntervalHours = table.Column<int>(type: "int", nullable: true),
                    IntervalDays = table.Column<int>(type: "int", nullable: true),
                    IntervalMonths = table.Column<int>(type: "int", nullable: true),
                    IntervalCycles = table.Column<int>(type: "int", nullable: true),
                    ConditionCriteria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequiredTools = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SpecialTools = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeasuringInstruments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiredPPE = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Consumables = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SpareParts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenceDocument = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProcedureSteps = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcceptanceCriteria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceActivityId = table.Column<int>(type: "int", nullable: true),
                    IsInherited = table.Column<bool>(type: "bit", nullable: false),
                    IsOverridden = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_MaintenanceActivities_SourceActivityId",
                        column: x => x.SourceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceActivityAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: false),
                    CatalogCategoryId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    IsOverridden = table.Column<bool>(type: "bit", nullable: false),
                    TriggerTypeId = table.Column<int>(type: "int", nullable: false),
                    IntervalValue = table.Column<int>(type: "int", nullable: true),
                    IntervalUnitId = table.Column<int>(type: "int", nullable: true),
                    IntervalOperatingHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IntervalCycles = table.Column<int>(type: "int", nullable: true),
                    ConditionCriteria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EventTypeId = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceActivityAssignments", x => x.Id);
                    table.CheckConstraint("CK_MaintenanceActivityAssignment_OneOwner", "(CASE WHEN CatalogCategoryId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogId IS NULL THEN 0 ELSE 1 END +  CASE WHEN AssetId IS NULL THEN 0 ELSE 1 END) <= 1");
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
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceActivityResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    AssetStatusHistoryId = table.Column<int>(type: "int", nullable: true),
                    PreviousStatusValue = table.Column<short>(type: "smallint", nullable: true),
                    NewStatusValue = table.Column<short>(type: "smallint", nullable: true),
                    SourceType = table.Column<short>(type: "smallint", nullable: false),
                    SourceId = table.Column<int>(type: "int", nullable: true),
                    AttributeId = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: true),
                    ResultStatus = table.Column<short>(type: "smallint", nullable: false),
                    Findings = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Actions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Recommendations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PerformedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FailureModeId = table.Column<int>(type: "int", nullable: true),
                    ActivityReportEntityId = table.Column<int>(type: "int", nullable: true),
                    ActivityReportItemEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceActivityResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_ActivityReportAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "ActivityReportAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_ActivityReportItems_ActivityReportItemEntityId",
                        column: x => x.ActivityReportItemEntityId,
                        principalTable: "ActivityReportItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_ActivityReports_ActivityReportEntityId",
                        column: x => x.ActivityReportEntityId,
                        principalTable: "ActivityReports",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceActivityResults_AssetStatuses_AssetStatusHistoryId",
                        column: x => x.AssetStatusHistoryId,
                        principalTable: "AssetStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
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
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceChecklistAssignments",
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
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceChecklistAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignments_ActivityReportAttributes_ActivityReportAttributeId",
                        column: x => x.ActivityReportAttributeId,
                        principalTable: "ActivityReportAttributes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignments_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignments_CatalogCategories_CatalogCategoryId",
                        column: x => x.CatalogCategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignments_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignments_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistAssignments_MaintenanceChecklistAssignments_InheritedFromAssignmentId",
                        column: x => x.InheritedFromAssignmentId,
                        principalTable: "MaintenanceChecklistAssignments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceChecklistResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceChecklistId = table.Column<int>(type: "int", nullable: false),
                    MaintenanceActivityResultId = table.Column<int>(type: "int", nullable: true),
                    AssetStatusHistoryId = table.Column<int>(type: "int", nullable: true),
                    ActivityReportAttributeValueId = table.Column<int>(type: "int", nullable: true),
                    BooleanValue = table.Column<bool>(type: "bit", nullable: true),
                    NumericValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TextValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceChecklistResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResults_ActivityReportAttributeValues_ActivityReportAttributeValueId",
                        column: x => x.ActivityReportAttributeValueId,
                        principalTable: "ActivityReportAttributeValues",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResults_AssetStatuses_AssetStatusHistoryId",
                        column: x => x.AssetStatusHistoryId,
                        principalTable: "AssetStatuses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResults_MaintenanceActivityResults_MaintenanceActivityResultId",
                        column: x => x.MaintenanceActivityResultId,
                        principalTable: "MaintenanceActivityResults",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceChecklists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InputTypeId = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceChecklists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceEventTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFailure = table.Column<bool>(type: "bit", nullable: false),
                    FailureCategoryId = table.Column<int>(type: "int", nullable: true),
                    SeverityId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceEventTypes", x => x.Id);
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
                    BatchNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SerialAssetId = table.Column<int>(type: "int", nullable: true),
                    WarehouseId = table.Column<int>(type: "int", nullable: true),
                    StockTransactionId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenancePartUsages", x => x.Id);
                    table.CheckConstraint("CK_MaintenancePartUsage_OneOwner", "(CASE WHEN WorkOrderId IS NULL THEN 0 ELSE 1 END +  CASE WHEN MaintenanceActivityResultId IS NULL THEN 0 ELSE 1 END) <= 1");
                    table.ForeignKey(
                        name: "FK_MaintenancePartUsages_Assets_SerialAssetId",
                        column: x => x.SerialAssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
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
                        onDelete: ReferentialAction.Restrict);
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
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    HoursWorked = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OvertimeHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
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
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: false),
                    RequirementTypeId = table.Column<int>(type: "int", nullable: false),
                    PermitType = table.Column<short>(type: "smallint", nullable: true),
                    HSEClearanceType = table.Column<short>(type: "smallint", nullable: true),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ValidityHours = table.Column<int>(type: "int", nullable: true),
                    DefaultExpiryHours = table.Column<int>(type: "int", nullable: true),
                    RequiresGasTest = table.Column<bool>(type: "bit", nullable: false),
                    RequiresFireWatch = table.Column<bool>(type: "bit", nullable: false),
                    RequiresStandbyPerson = table.Column<bool>(type: "bit", nullable: false),
                    RequiresRescuePlan = table.Column<bool>(type: "bit", nullable: false),
                    RequiresJSA = table.Column<bool>(type: "bit", nullable: false),
                    RiskLevel = table.Column<short>(type: "smallint", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceRequirements_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialRequisitionItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialRequisitionId = table.Column<int>(type: "int", nullable: false),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    QuantityRequested = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    QuantityApproved = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    QuantityIssued = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitOfMeasure = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialRequisitionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialRequisitionItems_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialRequisitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequisitionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RequisitionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequesterId = table.Column<int>(type: "int", nullable: false),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    Priority = table.Column<short>(type: "smallint", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: true),
                    DeliveryAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequiredDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialRequisitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialRequisitions_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialRequisitionStockDocuments",
                columns: table => new
                {
                    IssuedDocumentsId = table.Column<int>(type: "int", nullable: false),
                    MaterialRequisitionEntityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialRequisitionStockDocuments", x => new { x.IssuedDocumentsId, x.MaterialRequisitionEntityId });
                    table.ForeignKey(
                        name: "FK_MaterialRequisitionStockDocuments_MaterialRequisitions_MaterialRequisitionEntityId",
                        column: x => x.MaterialRequisitionEntityId,
                        principalTable: "MaterialRequisitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeopleId = table.Column<int>(type: "int", nullable: false),
                    AssignedWarehouseId = table.Column<int>(type: "int", nullable: true),
                    MemberNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StudentId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Company = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MemberType = table.Column<short>(type: "smallint", nullable: false),
                    MembershipStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MembershipEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    MaxBorrowLimit = table.Column<int>(type: "int", nullable: false),
                    CurrentBorrowedCount = table.Column<int>(type: "int", nullable: false),
                    HasOverdueItems = table.Column<bool>(type: "bit", nullable: false),
                    HasFines = table.Column<bool>(type: "bit", nullable: false),
                    TotalFinesBalance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PIN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RFID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NotificationPreferences = table.Column<short>(type: "smallint", nullable: false),
                    PreferredLanguage = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OAuth2AuthorizationCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RedirectUri = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Scopes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CodeChallenge = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CodeChallengeMethod = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OAuth2AuthorizationCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OAuth2Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ClientSecretHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RedirectUris = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AllowedGrantTypes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AllowedScopes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequirePkce = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AccessTokenLifetimeMinutes = table.Column<int>(type: "int", nullable: true),
                    RefreshTokenLifetimeDays = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OAuth2Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OAuth2RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TokenHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Scopes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Platform = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Browser = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DeviceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastUsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OAuth2RefreshTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Depth = table.Column<int>(type: "int", nullable: false),
                    ManagerUserId = table.Column<int>(type: "int", nullable: true),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationUnits_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_OrganizationUnits_OrganizationUnits_ParentId",
                        column: x => x.ParentId,
                        principalTable: "OrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GenderId = table.Column<int>(type: "int", nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeopleId = table.Column<int>(type: "int", nullable: true),
                    AuthenticationType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_People_PeopleId",
                        column: x => x.PeopleId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Renewals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionId = table.Column<int>(type: "int", nullable: false),
                    RenewalNumber = table.Column<int>(type: "int", nullable: false),
                    OldDueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NewDueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RenewedById = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsAutomatic = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Renewals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Renewals_AssetTransactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "AssetTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Renewals_Members_RenewedById",
                        column: x => x.RenewedById,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Renewals_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Renewals_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    PhysicalAssetId = table.Column<int>(type: "int", nullable: true),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NotifyByDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PickupByDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    PositionInQueue = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NotificationSent = table.Column<bool>(type: "bit", nullable: false),
                    NotificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NotificationMethod = table.Column<short>(type: "smallint", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Assets_PhysicalAssetId",
                        column: x => x.PhysicalAssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Roles_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Roles_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemClaims_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SystemClaims_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SystemEnums",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Code = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    BadgeColor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalizationKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemEnums", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SystemEnums_SystemEnums_ParentId",
                        column: x => x.ParentId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SystemEnums_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SystemEnums_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserOrganizationUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrganizationUnitId = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserOrganizationUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserOrganizationUnits_OrganizationUnits_OrganizationUnitId",
                        column: x => x.OrganizationUnitId,
                        principalTable: "OrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserOrganizationUnits_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserOrganizationUnits_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserOrganizationUnits_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    TotalCapacity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UsedCapacity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    WarehouseType = table.Column<short>(type: "smallint", nullable: false),
                    ParentWarehouseId = table.Column<int>(type: "int", nullable: true),
                    AssignedToEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    Visibility = table.Column<short>(type: "smallint", nullable: false),
                    VisibilityChangedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VisibilityChangedById = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Warehouses_OrganizationUnits_OwnerOrgUnitId",
                        column: x => x.OwnerOrgUnitId,
                        principalTable: "OrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Warehouses_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Warehouses_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Warehouses_Users_VisibilityChangedById",
                        column: x => x.VisibilityChangedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Warehouses_Warehouses_ParentWarehouseId",
                        column: x => x.ParentWarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Titke = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DocumentType = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DefaultPriority = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowDefinitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowDefinitions_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowDefinitions_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleSystemClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    SystemClaimId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleSystemClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleSystemClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSystemClaims_SystemClaims_SystemClaimId",
                        column: x => x.SystemClaimId,
                        principalTable: "SystemClaims",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSystemClaims_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleSystemClaims_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserAccesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    SystemClaimId = table.Column<int>(type: "int", nullable: true),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ScopeType = table.Column<short>(type: "smallint", nullable: false),
                    ScopeId = table.Column<int>(type: "int", nullable: true),
                    IncludeChildren = table.Column<bool>(type: "bit", nullable: false),
                    EntryTypeMask = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccesses", x => x.Id);
                    table.CheckConstraint("CK_UserAccess_RoleOrClaim", "([RoleId] IS NOT NULL AND [SystemClaimId] IS NULL) OR ([RoleId] IS NULL AND [SystemClaimId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_UserAccesses_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserAccesses_SystemClaims_SystemClaimId",
                        column: x => x.SystemClaimId,
                        principalTable: "SystemClaims",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserAccesses_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserAccesses_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserAccesses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysicalInventories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CountDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    CountType = table.Column<short>(type: "smallint", nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FiscalYearId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    CountById = table.Column<int>(type: "int", nullable: false),
                    CountByName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VerifiedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedByName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    ApprovedByName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TotalItemsCounted = table.Column<int>(type: "int", nullable: false),
                    ItemsWithVariance = table.Column<int>(type: "int", nullable: false),
                    TotalVarianceValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    VariancePercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    IsBlindCount = table.Column<bool>(type: "bit", nullable: false),
                    StartedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PostedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FreezeStockMovements = table.Column<bool>(type: "bit", nullable: false),
                    FreezeStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FreezeEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CutoffDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastTransactionId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Conclusion = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AttachmentIds = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysicalInventories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhysicalInventories_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventories_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventories_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventories_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventories_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowInstances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkflowDefinitionId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    StartedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ParentWorkflowInstanceId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowInstances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowInstances_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowInstances_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowInstances_WorkflowDefinitions_WorkflowDefinitionId",
                        column: x => x.WorkflowDefinitionId,
                        principalTable: "WorkflowDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowInstances_WorkflowInstances_ParentWorkflowInstanceId",
                        column: x => x.ParentWorkflowInstanceId,
                        principalTable: "WorkflowInstances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowSteps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkflowDefinitionId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StepOrder = table.Column<int>(type: "int", nullable: false),
                    ParentStepId = table.Column<int>(type: "int", nullable: true),
                    EntryCondition = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequiredRoleId = table.Column<int>(type: "int", nullable: true),
                    RequiredClaimId = table.Column<int>(type: "int", nullable: true),
                    IsParallel = table.Column<bool>(type: "bit", nullable: false),
                    TimeoutHours = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowSteps_SystemEnums_RequiredClaimId",
                        column: x => x.RequiredClaimId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowSteps_SystemEnums_RequiredRoleId",
                        column: x => x.RequiredRoleId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowSteps_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowSteps_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowSteps_WorkflowDefinitions_WorkflowDefinitionId",
                        column: x => x.WorkflowDefinitionId,
                        principalTable: "WorkflowDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowSteps_WorkflowSteps_ParentStepId",
                        column: x => x.ParentStepId,
                        principalTable: "WorkflowSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Category = table.Column<short>(type: "smallint", nullable: false),
                    Priority = table.Column<short>(type: "smallint", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WorkOrderId = table.Column<int>(type: "int", nullable: true),
                    Resolution = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    WorkflowInstanceId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_OrganizationUnits_OwnerOrgUnitId",
                        column: x => x.OwnerOrgUnitId,
                        principalTable: "OrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tickets_Users_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_WorkflowInstances_WorkflowInstanceId",
                        column: x => x.WorkflowInstanceId,
                        principalTable: "WorkflowInstances",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WorkflowTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkflowInstanceId = table.Column<int>(type: "int", nullable: false),
                    WorkflowStepId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    StartedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    RequiredRoleId = table.Column<int>(type: "int", nullable: true),
                    ActionById = table.Column<int>(type: "int", nullable: true),
                    ActionType = table.Column<short>(type: "smallint", nullable: true),
                    ActionComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ParentTaskId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_SystemEnums_RequiredRoleId",
                        column: x => x.RequiredRoleId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_Users_ActionById",
                        column: x => x.ActionById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_Users_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_WorkflowInstances_WorkflowInstanceId",
                        column: x => x.WorkflowInstanceId,
                        principalTable: "WorkflowInstances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_WorkflowSteps_WorkflowStepId",
                        column: x => x.WorkflowStepId,
                        principalTable: "WorkflowSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_WorkflowTasks_ParentTaskId",
                        column: x => x.ParentTaskId,
                        principalTable: "WorkflowTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowTransitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromStepId = table.Column<int>(type: "int", nullable: false),
                    ToStepId = table.Column<int>(type: "int", nullable: true),
                    ConditionExpression = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: true),
                    Label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowTransitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowTransitions_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTransitions_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTransitions_WorkflowSteps_FromStepId",
                        column: x => x.FromStepId,
                        principalTable: "WorkflowSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTransitions_WorkflowSteps_ToStepId",
                        column: x => x.ToStepId,
                        principalTable: "WorkflowSteps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    WorkOrderReason = table.Column<short>(type: "smallint", nullable: false),
                    MaintenanceType = table.Column<short>(type: "smallint", nullable: true),
                    TicketId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    Priority = table.Column<short>(type: "smallint", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    ScheduledStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ScheduledEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConditionBefore = table.Column<short>(type: "smallint", nullable: true),
                    ConditionAfter = table.Column<short>(type: "smallint", nullable: true),
                    IssuesFound = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    WorkPerformed = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SupervisorId = table.Column<int>(type: "int", nullable: true),
                    WorkflowInstanceId = table.Column<int>(type: "int", nullable: true),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    AssetEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrders_Assets_AssetEntityId",
                        column: x => x.AssetEntityId,
                        principalTable: "Assets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WorkOrders_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_OrganizationUnits_OwnerOrgUnitId",
                        column: x => x.OwnerOrgUnitId,
                        principalTable: "OrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkOrders_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_Users_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_WorkflowInstances_WorkflowInstanceId",
                        column: x => x.WorkflowInstanceId,
                        principalTable: "WorkflowInstances",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WorkflowActions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkflowTaskId = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<short>(type: "smallint", nullable: false),
                    ActionById = table.Column<int>(type: "int", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Metadata = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowActions_Users_ActionById",
                        column: x => x.ActionById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowActions_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowActions_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowActions_WorkflowTasks_WorkflowTaskId",
                        column: x => x.WorkflowTaskId,
                        principalTable: "WorkflowTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkOrderTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    ScheduledStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ScheduledEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletionNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    MaintenanceActivityResultId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTasks_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WorkOrderTasks_MaintenanceActivityResults_MaintenanceActivityResultId",
                        column: x => x.MaintenanceActivityResultId,
                        principalTable: "MaintenanceActivityResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WorkOrderTasks_Users_AssignedToId",
                        column: x => x.AssignedToId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTasks_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTasks_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTasks_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentType = table.Column<short>(type: "smallint", nullable: false),
                    DocumentNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DocumentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FromParty = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FromPartyId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ToParty = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ToPartyId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProcessedById = table.Column<int>(type: "int", nullable: false),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPosted = table.Column<bool>(type: "bit", nullable: false),
                    PostedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FiscalYearId = table.Column<int>(type: "int", nullable: true),
                    WorkOrderId = table.Column<int>(type: "int", nullable: true),
                    WorkOrderTaskId = table.Column<int>(type: "int", nullable: true),
                    SupplierId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SupplierName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SupplierInvoiceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SupplierInvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveryNoteNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Carrier = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrackingNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Purpose = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    GLAccountCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AttachmentIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockDocuments_CostCenters_CostCenterId",
                        column: x => x.CostCenterId,
                        principalTable: "CostCenters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocuments_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocuments_OrganizationUnits_OwnerOrgUnitId",
                        column: x => x.OwnerOrgUnitId,
                        principalTable: "OrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StockDocuments_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocuments_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocuments_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocuments_WorkOrderTasks_WorkOrderTaskId",
                        column: x => x.WorkOrderTaskId,
                        principalTable: "WorkOrderTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocuments_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhysicalInventoryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhysicalInventoryId = table.Column<int>(type: "int", nullable: false),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    InventoryBalanceId = table.Column<int>(type: "int", nullable: false),
                    StorageLocationId = table.Column<int>(type: "int", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LotNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SerialNumbers = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SystemQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    PhysicalQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsRecounted = table.Column<bool>(type: "bit", nullable: false),
                    RecountNumber = table.Column<int>(type: "int", nullable: false),
                    OriginalCountQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    RecountReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VarianceResolution = table.Column<short>(type: "smallint", nullable: true),
                    VarianceExplanation = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    AdjustmentCreated = table.Column<bool>(type: "bit", nullable: false),
                    StockAdjustmentDocumentId = table.Column<int>(type: "int", nullable: true),
                    CountedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CountedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ItemCondition = table.Column<short>(type: "smallint", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysicalInventoryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_InventoryBalances_InventoryBalanceId",
                        column: x => x.InventoryBalanceId,
                        principalTable: "InventoryBalances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_Locations_StorageLocationId",
                        column: x => x.StorageLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_PhysicalInventories_PhysicalInventoryId",
                        column: x => x.PhysicalInventoryId,
                        principalTable: "PhysicalInventories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_StockDocuments_StockAdjustmentDocumentId",
                        column: x => x.StockAdjustmentDocumentId,
                        principalTable: "StockDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseRequisitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchaseRequisitionNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RequisitionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequesterId = table.Column<int>(type: "int", nullable: false),
                    OwnerOrgUnitId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    Priority = table.Column<short>(type: "smallint", nullable: false),
                    Purpose = table.Column<short>(type: "smallint", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: true),
                    Justification = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RequiredDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReceivedDocumentId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRequisitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_OrganizationUnits_OwnerOrgUnitId",
                        column: x => x.OwnerOrgUnitId,
                        principalTable: "OrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_StockDocuments_ReceivedDocumentId",
                        column: x => x.ReceivedDocumentId,
                        principalTable: "StockDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_Users_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_Users_RequesterId",
                        column: x => x.RequesterId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockDocumentItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StockDocumentId = table.Column<int>(type: "int", nullable: false),
                    LineNumber = table.Column<int>(type: "int", nullable: false),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UnitOfMeasure = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FromLocationId = table.Column<int>(type: "int", nullable: true),
                    ToLocationId = table.Column<int>(type: "int", nullable: true),
                    FromWarehouseId = table.Column<int>(type: "int", nullable: true),
                    ToWarehouseId = table.Column<int>(type: "int", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LotNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SerialNumbers = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManufactureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InventoryBalanceId = table.Column<int>(type: "int", nullable: true),
                    OrderedQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    AcceptedQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    RejectedQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    QualityRemarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockDocumentItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_InventoryBalances_InventoryBalanceId",
                        column: x => x.InventoryBalanceId,
                        principalTable: "InventoryBalances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_Locations_FromLocationId",
                        column: x => x.FromLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_Locations_ToLocationId",
                        column: x => x.ToLocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_StockDocuments_StockDocumentId",
                        column: x => x.StockDocumentId,
                        principalTable: "StockDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_Warehouses_FromWarehouseId",
                        column: x => x.FromWarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocumentItems_Warehouses_ToWarehouseId",
                        column: x => x.ToWarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseMaterialRequisitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchaseRequisitionId = table.Column<int>(type: "int", nullable: false),
                    MaterialRequisitionId = table.Column<int>(type: "int", nullable: false),
                    QuantityAllocated = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseMaterialRequisitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseMaterialRequisitions_MaterialRequisitions_MaterialRequisitionId",
                        column: x => x.MaterialRequisitionId,
                        principalTable: "MaterialRequisitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseMaterialRequisitions_PurchaseRequisitions_PurchaseRequisitionId",
                        column: x => x.PurchaseRequisitionId,
                        principalTable: "PurchaseRequisitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseMaterialRequisitions_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseMaterialRequisitions_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseRequisitionItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchaseRequisitionId = table.Column<int>(type: "int", nullable: false),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    EstimatedUnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UnitOfMeasure = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedById = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRequisitionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitionItems_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitionItems_PurchaseRequisitions_PurchaseRequisitionId",
                        column: x => x.PurchaseRequisitionId,
                        principalTable: "PurchaseRequisitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitionItems_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitionItems_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeAssignments_AttributeId_ReportTypeId_ScopeId",
                table: "ActivityReportAttributeAssignments",
                columns: new[] { "AttributeId", "ReportTypeId", "ScopeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeAssignments_CreatedById",
                table: "ActivityReportAttributeAssignments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeAssignments_ModifiedById",
                table: "ActivityReportAttributeAssignments",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeAssignments_ReportTypeId",
                table: "ActivityReportAttributeAssignments",
                column: "ReportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeAssignments_ScopeId",
                table: "ActivityReportAttributeAssignments",
                column: "ScopeId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributes_AssetId",
                table: "ActivityReportAttributes",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributes_AttributeKey",
                table: "ActivityReportAttributes",
                column: "AttributeKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributes_CreatedById",
                table: "ActivityReportAttributes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributes_MaintenanceActivityId",
                table: "ActivityReportAttributes",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributes_ModifiedById",
                table: "ActivityReportAttributes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributes_StatusTypeId",
                table: "ActivityReportAttributes",
                column: "StatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributes_Type",
                table: "ActivityReportAttributes",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeValues_ActivityReportId_AttributeId",
                table: "ActivityReportAttributeValues",
                columns: new[] { "ActivityReportId", "AttributeId" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeValues_ActivityReportItemId_AttributeId",
                table: "ActivityReportAttributeValues",
                columns: new[] { "ActivityReportItemId", "AttributeId" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeValues_AttributeId",
                table: "ActivityReportAttributeValues",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeValues_CreatedById",
                table: "ActivityReportAttributeValues",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportAttributeValues_ModifiedById",
                table: "ActivityReportAttributeValues",
                column: "ModifiedById");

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
                name: "IX_ActivityReports_ApprovedById",
                table: "ActivityReports",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReports_CreatedById",
                table: "ActivityReports",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReports_IsApproved",
                table: "ActivityReports",
                column: "IsApproved");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReports_ModifiedById",
                table: "ActivityReports",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReports_OwnerOrgUnitId_Visibility",
                table: "ActivityReports",
                columns: new[] { "OwnerOrgUnitId", "Visibility" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReports_ReportDate",
                table: "ActivityReports",
                column: "ReportDate");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReports_ReportTypeId",
                table: "ActivityReports",
                column: "ReportTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReports_ShiftType",
                table: "ActivityReports",
                column: "ShiftType");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReports_VisibilityChangedById",
                table: "ActivityReports",
                column: "VisibilityChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportTypes_CreatedById",
                table: "ActivityReportTypes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportTypes_DepartmentId",
                table: "ActivityReportTypes",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportTypes_ModifiedById",
                table: "ActivityReportTypes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportTypes_PermissionId",
                table: "ActivityReportTypes",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportTypes_TypeKey",
                table: "ActivityReportTypes",
                column: "TypeKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAttributes_AssetId",
                table: "AssetAttributes",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAttributes_AttributeTypeId",
                table: "AssetAttributes",
                column: "AttributeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAttributes_AttributeValueId",
                table: "AssetAttributes",
                column: "AttributeValueId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAttributes_CreatedById",
                table: "AssetAttributes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAttributes_ModifiedById",
                table: "AssetAttributes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetComponents_CatalogId",
                table: "AssetComponents",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetComponents_ChildAssetId",
                table: "AssetComponents",
                column: "ChildAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetComponents_CreatedById",
                table: "AssetComponents",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetComponents_ModifiedById",
                table: "AssetComponents",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetComponents_ParentAssetId",
                table: "AssetComponents",
                column: "ParentAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_AssetId",
                table: "AssetLocationHistories",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_ChangedById",
                table: "AssetLocationHistories",
                column: "ChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_CreatedById",
                table: "AssetLocationHistories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_HolderId",
                table: "AssetLocationHistories",
                column: "HolderId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_LocationId",
                table: "AssetLocationHistories",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_ModifiedById",
                table: "AssetLocationHistories",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssetNumber",
                table: "Assets",
                column: "AssetNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assets_Barcode",
                table: "Assets",
                column: "Barcode");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_CatalogId",
                table: "Assets",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_CreatedById",
                table: "Assets",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_CurrentHolderId",
                table: "Assets",
                column: "CurrentHolderId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_LocationId",
                table: "Assets",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_ModifiedById",
                table: "Assets",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_OwnerOrgUnitId_Visibility",
                table: "Assets",
                columns: new[] { "OwnerOrgUnitId", "Visibility" });

            migrationBuilder.CreateIndex(
                name: "IX_Assets_ParentAssetId",
                table: "Assets",
                column: "ParentAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_RFID",
                table: "Assets",
                column: "RFID");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_SerialNumber",
                table: "Assets",
                column: "SerialNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_VisibilityChangedById",
                table: "Assets",
                column: "VisibilityChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ActivityReportId",
                table: "AssetStatuses",
                column: "ActivityReportId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ActivityReportItemId",
                table: "AssetStatuses",
                column: "ActivityReportItemId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_AssetId",
                table: "AssetStatuses",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_AssetTransactionEntityId",
                table: "AssetStatuses",
                column: "AssetTransactionEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_AttributeId",
                table: "AssetStatuses",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ChangedById",
                table: "AssetStatuses",
                column: "ChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ChangeSourceType_SourceId",
                table: "AssetStatuses",
                columns: new[] { "ChangeSourceType", "SourceId" });

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_CreatedById",
                table: "AssetStatuses",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ModifiedById",
                table: "AssetStatuses",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_SourceMaintenanceActivityResultId",
                table: "AssetStatuses",
                column: "SourceMaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_AssetId",
                table: "AssetTaggings",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_CreatedById",
                table: "AssetTaggings",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_LocationId",
                table: "AssetTaggings",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_ModifiedById",
                table: "AssetTaggings",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_Status",
                table: "AssetTaggings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_TaggedById",
                table: "AssetTaggings",
                column: "TaggedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_TagValue",
                table: "AssetTaggings",
                column: "TagValue");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_VerifiedById",
                table: "AssetTaggings",
                column: "VerifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_CreatedById",
                table: "AssetTransactions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_IssuedById",
                table: "AssetTransactions",
                column: "IssuedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_MemberId",
                table: "AssetTransactions",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_ModifiedById",
                table: "AssetTransactions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_PhysicalAssetId",
                table: "AssetTransactions",
                column: "PhysicalAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_ReceivedById",
                table: "AssetTransactions",
                column: "ReceivedById");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_ActivityReportEntityId",
                table: "Attachments",
                column: "ActivityReportEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_AttachmentType",
                table: "Attachments",
                column: "AttachmentType");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_CatalogEntityId",
                table: "Attachments",
                column: "CatalogEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_CommentEntityId",
                table: "Attachments",
                column: "CommentEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_CreatedById",
                table: "Attachments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_IsPrimary",
                table: "Attachments",
                column: "IsPrimary");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_ModifiedById",
                table: "Attachments",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_ReferenceId",
                table: "Attachments",
                column: "ReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_ReferenceType",
                table: "Attachments",
                column: "ReferenceType");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_SourceAttachmentId",
                table: "Attachments",
                column: "SourceAttachmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_TicketEntityId",
                table: "Attachments",
                column: "TicketEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_WorkOrderEntityId",
                table: "Attachments",
                column: "WorkOrderEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attributes_AttributeName",
                table: "Attributes",
                column: "AttributeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attributes_Code",
                table: "Attributes",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_Attributes_CreatedById",
                table: "Attributes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Attributes_ModifiedById",
                table: "Attributes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_CatalogItemId",
                table: "BorrowingPolicies",
                column: "CatalogItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_CategoryId",
                table: "BorrowingPolicies",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_CreatedById",
                table: "BorrowingPolicies",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_MemberEntityId",
                table: "BorrowingPolicies",
                column: "MemberEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_ModifiedById",
                table: "BorrowingPolicies",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogAttributeValues_AttributeId",
                table: "CatalogAttributeValues",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogAttributeValues_CatalogId_AttributeId",
                table: "CatalogAttributeValues",
                columns: new[] { "CatalogId", "AttributeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogAttributeValues_CreatedById",
                table: "CatalogAttributeValues",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogAttributeValues_ModifiedById",
                table: "CatalogAttributeValues",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogCategories_Code",
                table: "CatalogCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogCategories_CreatedById",
                table: "CatalogCategories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogCategories_ModifiedById",
                table: "CatalogCategories",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_CatalogCategories_ParentId",
                table: "CatalogCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_CategoryId",
                table: "Catalogs",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_Code",
                table: "Catalogs",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_CreatedById",
                table: "Catalogs",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_ModifiedById",
                table: "Catalogs",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_OwnerOrgUnitId_Visibility",
                table: "Catalogs",
                columns: new[] { "OwnerOrgUnitId", "Visibility" });

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_PrimaryWarehouseId",
                table: "Catalogs",
                column: "PrimaryWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_SubCategoryId",
                table: "Catalogs",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_VisibilityChangedById",
                table: "Catalogs",
                column: "VisibilityChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_CreatedById",
                table: "Comments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_IsInternal",
                table: "Comments",
                column: "IsInternal");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ModifiedById",
                table: "Comments",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TicketEntityId",
                table: "Comments",
                column: "TicketEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_Code",
                table: "CostCenters",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_CreatedById",
                table: "CostCenters",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_LocationEntityId",
                table: "CostCenters",
                column: "LocationEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_ManagerId",
                table: "CostCenters",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_ModifiedById",
                table: "CostCenters",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_ParentCostCenterId",
                table: "CostCenters",
                column: "ParentCostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_SubStoreWarehouseId",
                table: "CostCenters",
                column: "SubStoreWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_Type",
                table: "CostCenters",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_CreatedById",
                table: "Fines",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_MemberId",
                table: "Fines",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_ModifiedById",
                table: "Fines",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_PhysicalAssetId",
                table: "Fines",
                column: "PhysicalAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_TransactionId",
                table: "Fines",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_WaivedById",
                table: "Fines",
                column: "WaivedById");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_CreatedById",
                table: "FiscalYears",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_ModifiedById",
                table: "FiscalYears",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_Year",
                table: "FiscalYears",
                column: "Year",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HSEAssessments_AssessmentMonth",
                table: "HSEAssessments",
                column: "AssessmentMonth");

            migrationBuilder.CreateIndex(
                name: "IX_HSEAssessments_CreatedById",
                table: "HSEAssessments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HSEAssessments_ModifiedById",
                table: "HSEAssessments",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_HSEAssessments_PeopleId",
                table: "HSEAssessments",
                column: "PeopleId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEAssessments_StatusId",
                table: "HSEAssessments",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_ApprovedById",
                table: "HSEClearances",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_ClearanceType",
                table: "HSEClearances",
                column: "ClearanceType");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_CreatedById",
                table: "HSEClearances",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_ExpiryDate",
                table: "HSEClearances",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_FireWatchPersonId",
                table: "HSEClearances",
                column: "FireWatchPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_IsolationCertificateId",
                table: "HSEClearances",
                column: "IsolationCertificateId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_ModifiedById",
                table: "HSEClearances",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_PermitRequirementId",
                table: "HSEClearances",
                column: "PermitRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_RequestedById",
                table: "HSEClearances",
                column: "RequestedById");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_StandbyPersonId",
                table: "HSEClearances",
                column: "StandbyPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_Status",
                table: "HSEClearances",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_WorkOrderId",
                table: "HSEClearances",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_WorkOrderId_Status",
                table: "HSEClearances",
                columns: new[] { "WorkOrderId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_HSERecords_ApprovedByManagerId",
                table: "HSERecords",
                column: "ApprovedByManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_HSERecords_CreatedById",
                table: "HSERecords",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_HSERecords_ModifiedById",
                table: "HSERecords",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_HSERecords_Month",
                table: "HSERecords",
                column: "Month");

            migrationBuilder.CreateIndex(
                name: "IX_HSERecords_PeopleId",
                table: "HSERecords",
                column: "PeopleId");

            migrationBuilder.CreateIndex(
                name: "IX_HSERecords_SafetyOfficerId",
                table: "HSERecords",
                column: "SafetyOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_HSERecords_StatusId",
                table: "HSERecords",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBalances_AssetId",
                table: "InventoryBalances",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBalances_CatalogId",
                table: "InventoryBalances",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBalances_CreatedById",
                table: "InventoryBalances",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBalances_LocationId",
                table: "InventoryBalances",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBalances_ModifiedById",
                table: "InventoryBalances",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBalances_WarehouseId_CatalogId_LocationId",
                table: "InventoryBalances",
                columns: new[] { "WarehouseId", "CatalogId", "LocationId" },
                unique: true,
                filter: "[BatchNumber] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryBalances_WarehouseId_CatalogId_LocationId_BatchNumber",
                table: "InventoryBalances",
                columns: new[] { "WarehouseId", "CatalogId", "LocationId", "BatchNumber" },
                unique: true,
                filter: "[BatchNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_CreatedById",
                table: "Locations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ModifiedById",
                table: "Locations",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ParentId",
                table: "Locations",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_WarehouseEntityId",
                table: "Locations",
                column: "WarehouseEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_WarehouseId_Code",
                table: "Locations",
                columns: new[] { "WarehouseId", "Code" },
                unique: true,
                filter: "[WarehouseId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_CreatedById",
                table: "MaintenanceActivities",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_IsActive",
                table: "MaintenanceActivities",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_ModifiedById",
                table: "MaintenanceActivities",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_SourceActivityId",
                table: "MaintenanceActivities",
                column: "SourceActivityId");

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
                name: "IX_MaintenanceActivityAssignments_CreatedById",
                table: "MaintenanceActivityAssignments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_EventTypeId",
                table: "MaintenanceActivityAssignments",
                column: "EventTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_MaintenanceActivityId_IsActive",
                table: "MaintenanceActivityAssignments",
                columns: new[] { "MaintenanceActivityId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityAssignments_ModifiedById",
                table: "MaintenanceActivityAssignments",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_ActivityReportEntityId",
                table: "MaintenanceActivityResults",
                column: "ActivityReportEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_ActivityReportItemEntityId",
                table: "MaintenanceActivityResults",
                column: "ActivityReportItemEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_AssetId_StartTime",
                table: "MaintenanceActivityResults",
                columns: new[] { "AssetId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_AssetStatusHistoryId",
                table: "MaintenanceActivityResults",
                column: "AssetStatusHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_AttributeId",
                table: "MaintenanceActivityResults",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_CreatedById",
                table: "MaintenanceActivityResults",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_MaintenanceActivityId_StartTime",
                table: "MaintenanceActivityResults",
                columns: new[] { "MaintenanceActivityId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_ModifiedById",
                table: "MaintenanceActivityResults",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_PerformedById",
                table: "MaintenanceActivityResults",
                column: "PerformedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_ResultStatus_StartTime",
                table: "MaintenanceActivityResults",
                columns: new[] { "ResultStatus", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_SourceType_SourceId",
                table: "MaintenanceActivityResults",
                columns: new[] { "SourceType", "SourceId" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivityResults_VerifiedById",
                table: "MaintenanceActivityResults",
                column: "VerifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_ActivityReportAttributeId",
                table: "MaintenanceChecklistAssignments",
                column: "ActivityReportAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_AssetId",
                table: "MaintenanceChecklistAssignments",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_CatalogCategoryId",
                table: "MaintenanceChecklistAssignments",
                column: "CatalogCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_CatalogId",
                table: "MaintenanceChecklistAssignments",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_CreatedById",
                table: "MaintenanceChecklistAssignments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_InheritedFromAssignmentId",
                table: "MaintenanceChecklistAssignments",
                column: "InheritedFromAssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_MaintenanceActivityId",
                table: "MaintenanceChecklistAssignments",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignments",
                column: "MaintenanceChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistAssignments_ModifiedById",
                table: "MaintenanceChecklistAssignments",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_ActivityReportAttributeValueId",
                table: "MaintenanceChecklistResults",
                column: "ActivityReportAttributeValueId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_AssetStatusHistoryId",
                table: "MaintenanceChecklistResults",
                column: "AssetStatusHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_CreatedById",
                table: "MaintenanceChecklistResults",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_MaintenanceActivityResultId",
                table: "MaintenanceChecklistResults",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_MaintenanceChecklistId",
                table: "MaintenanceChecklistResults",
                column: "MaintenanceChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_ModifiedById",
                table: "MaintenanceChecklistResults",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklists_CreatedById",
                table: "MaintenanceChecklists",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklists_ModifiedById",
                table: "MaintenanceChecklists",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceEventTypes_CreatedById",
                table: "MaintenanceEventTypes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceEventTypes_FailureCategoryId",
                table: "MaintenanceEventTypes",
                column: "FailureCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceEventTypes_ModifiedById",
                table: "MaintenanceEventTypes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceEventTypes_SeverityId",
                table: "MaintenanceEventTypes",
                column: "SeverityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_CatalogId",
                table: "MaintenancePartUsages",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_CreatedById",
                table: "MaintenancePartUsages",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_MaintenanceActivityResultId",
                table: "MaintenancePartUsages",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_ModifiedById",
                table: "MaintenancePartUsages",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_SerialAssetId",
                table: "MaintenancePartUsages",
                column: "SerialAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePartUsages_WorkOrderId",
                table: "MaintenancePartUsages",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_CreatedById",
                table: "MaintenancePersonnelUsages",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_MaintenanceActivityResultId",
                table: "MaintenancePersonnelUsages",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_ModifiedById",
                table: "MaintenancePersonnelUsages",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_RoleId",
                table: "MaintenancePersonnelUsages",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_UserId",
                table: "MaintenancePersonnelUsages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePersonnelUsages_WorkOrderId",
                table: "MaintenancePersonnelUsages",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequirements_CreatedById",
                table: "MaintenanceRequirements",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequirements_MaintenanceActivityId",
                table: "MaintenanceRequirements",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequirements_ModifiedById",
                table: "MaintenanceRequirements",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequirements_PermitType",
                table: "MaintenanceRequirements",
                column: "PermitType");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequirements_RequirementTypeId",
                table: "MaintenanceRequirements",
                column: "RequirementTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitionItems_CatalogId",
                table: "MaterialRequisitionItems",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitionItems_CreatedById",
                table: "MaterialRequisitionItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitionItems_MaterialRequisitionId",
                table: "MaterialRequisitionItems",
                column: "MaterialRequisitionId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitionItems_ModifiedById",
                table: "MaterialRequisitionItems",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_ApprovedById",
                table: "MaterialRequisitions",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_CostCenterId",
                table: "MaterialRequisitions",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_CreatedById",
                table: "MaterialRequisitions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_ModifiedById",
                table: "MaterialRequisitions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_OwnerOrgUnitId",
                table: "MaterialRequisitions",
                column: "OwnerOrgUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_Priority",
                table: "MaterialRequisitions",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_RequesterId",
                table: "MaterialRequisitions",
                column: "RequesterId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_RequiredDate",
                table: "MaterialRequisitions",
                column: "RequiredDate");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_RequisitionNumber",
                table: "MaterialRequisitions",
                column: "RequisitionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_Status",
                table: "MaterialRequisitions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_WarehouseId",
                table: "MaterialRequisitions",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitionStockDocuments_MaterialRequisitionEntityId",
                table: "MaterialRequisitionStockDocuments",
                column: "MaterialRequisitionEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_AssignedWarehouseId",
                table: "Members",
                column: "AssignedWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_CreatedById",
                table: "Members",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Members_MemberNumber",
                table: "Members",
                column: "MemberNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_ModifiedById",
                table: "Members",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Members_PeopleId",
                table: "Members",
                column: "PeopleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2AuthorizationCodes_Code",
                table: "OAuth2AuthorizationCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2AuthorizationCodes_CreatedById",
                table: "OAuth2AuthorizationCodes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2AuthorizationCodes_ModifiedById",
                table: "OAuth2AuthorizationCodes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2Clients_ClientId",
                table: "OAuth2Clients",
                column: "ClientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2Clients_CreatedById",
                table: "OAuth2Clients",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2Clients_ModifiedById",
                table: "OAuth2Clients",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2RefreshTokens_CreatedById",
                table: "OAuth2RefreshTokens",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2RefreshTokens_ModifiedById",
                table: "OAuth2RefreshTokens",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2RefreshTokens_TokenHash",
                table: "OAuth2RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationUnits_Code",
                table: "OrganizationUnits",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationUnits_CostCenterId",
                table: "OrganizationUnits",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationUnits_CreatedById",
                table: "OrganizationUnits",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationUnits_IsActive",
                table: "OrganizationUnits",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationUnits_ManagerUserId",
                table: "OrganizationUnits",
                column: "ManagerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationUnits_ModifiedById",
                table: "OrganizationUnits",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationUnits_ParentId",
                table: "OrganizationUnits",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationUnits_Path",
                table: "OrganizationUnits",
                column: "Path");

            migrationBuilder.CreateIndex(
                name: "IX_People_CreatedById",
                table: "People",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_People_ModifiedById",
                table: "People",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_CountNumber",
                table: "PhysicalInventories",
                column: "CountNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_CreatedById",
                table: "PhysicalInventories",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_FiscalYearId",
                table: "PhysicalInventories",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_LocationId",
                table: "PhysicalInventories",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_ModifiedById",
                table: "PhysicalInventories",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_WarehouseId",
                table: "PhysicalInventories",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_CatalogId",
                table: "PhysicalInventoryItems",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_CreatedById",
                table: "PhysicalInventoryItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_InventoryBalanceId",
                table: "PhysicalInventoryItems",
                column: "InventoryBalanceId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_ModifiedById",
                table: "PhysicalInventoryItems",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_PhysicalInventoryId_CatalogId_BatchNumber",
                table: "PhysicalInventoryItems",
                columns: new[] { "PhysicalInventoryId", "CatalogId", "BatchNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_StockAdjustmentDocumentId",
                table: "PhysicalInventoryItems",
                column: "StockAdjustmentDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_StorageLocationId",
                table: "PhysicalInventoryItems",
                column: "StorageLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseMaterialRequisitions_CreatedById",
                table: "PurchaseMaterialRequisitions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseMaterialRequisitions_MaterialRequisitionId",
                table: "PurchaseMaterialRequisitions",
                column: "MaterialRequisitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseMaterialRequisitions_ModifiedById",
                table: "PurchaseMaterialRequisitions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseMaterialRequisitions_PurchaseRequisitionId",
                table: "PurchaseMaterialRequisitions",
                column: "PurchaseRequisitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitionItems_CatalogId",
                table: "PurchaseRequisitionItems",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitionItems_CreatedById",
                table: "PurchaseRequisitionItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitionItems_ModifiedById",
                table: "PurchaseRequisitionItems",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitionItems_PurchaseRequisitionId",
                table: "PurchaseRequisitionItems",
                column: "PurchaseRequisitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_ApprovedById",
                table: "PurchaseRequisitions",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_CreatedById",
                table: "PurchaseRequisitions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_ModifiedById",
                table: "PurchaseRequisitions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_OwnerOrgUnitId",
                table: "PurchaseRequisitions",
                column: "OwnerOrgUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_Priority",
                table: "PurchaseRequisitions",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_PurchaseRequisitionNumber",
                table: "PurchaseRequisitions",
                column: "PurchaseRequisitionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_Purpose",
                table: "PurchaseRequisitions",
                column: "Purpose");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_ReceivedDocumentId",
                table: "PurchaseRequisitions",
                column: "ReceivedDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_RequesterId",
                table: "PurchaseRequisitions",
                column: "RequesterId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_RequiredDate",
                table: "PurchaseRequisitions",
                column: "RequiredDate");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_Status",
                table: "PurchaseRequisitions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_WarehouseId",
                table: "PurchaseRequisitions",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Renewals_CreatedById",
                table: "Renewals",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Renewals_ModifiedById",
                table: "Renewals",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Renewals_RenewedById",
                table: "Renewals",
                column: "RenewedById");

            migrationBuilder.CreateIndex(
                name: "IX_Renewals_TransactionId",
                table: "Renewals",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CatalogId",
                table: "Reservations",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CreatedById",
                table: "Reservations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_MemberId",
                table: "Reservations",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ModifiedById",
                table: "Reservations",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_PhysicalAssetId",
                table: "Reservations",
                column: "PhysicalAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Status",
                table: "Reservations",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_CreatedById",
                table: "Roles",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_ModifiedById",
                table: "Roles",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Roles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RoleSystemClaims_CreatedById",
                table: "RoleSystemClaims",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RoleSystemClaims_ModifiedById",
                table: "RoleSystemClaims",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RoleSystemClaims_RoleId_SystemClaimId",
                table: "RoleSystemClaims",
                columns: new[] { "RoleId", "SystemClaimId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoleSystemClaims_SystemClaimId",
                table: "RoleSystemClaims",
                column: "SystemClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_CatalogId",
                table: "StockDocumentItems",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_CreatedById",
                table: "StockDocumentItems",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_FromLocationId",
                table: "StockDocumentItems",
                column: "FromLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_FromWarehouseId",
                table: "StockDocumentItems",
                column: "FromWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_InventoryBalanceId",
                table: "StockDocumentItems",
                column: "InventoryBalanceId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_ModifiedById",
                table: "StockDocumentItems",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_StockDocumentId",
                table: "StockDocumentItems",
                column: "StockDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_ToLocationId",
                table: "StockDocumentItems",
                column: "ToLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocumentItems_ToWarehouseId",
                table: "StockDocumentItems",
                column: "ToWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_CostCenterId",
                table: "StockDocuments",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_CreatedById",
                table: "StockDocuments",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_DocumentNumber",
                table: "StockDocuments",
                column: "DocumentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_DocumentType",
                table: "StockDocuments",
                column: "DocumentType");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_FiscalYearId",
                table: "StockDocuments",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_ModifiedById",
                table: "StockDocuments",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_OwnerOrgUnitId",
                table: "StockDocuments",
                column: "OwnerOrgUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_Status",
                table: "StockDocuments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_WarehouseId",
                table: "StockDocuments",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_WorkOrderId",
                table: "StockDocuments",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_WorkOrderTaskId",
                table: "StockDocuments",
                column: "WorkOrderTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemClaims_Code",
                table: "SystemClaims",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemClaims_CreatedById",
                table: "SystemClaims",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SystemClaims_ModifiedById",
                table: "SystemClaims",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_SystemClaims_Name",
                table: "SystemClaims",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnums_CreatedById",
                table: "SystemEnums",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnums_ModifiedById",
                table: "SystemEnums",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnums_ParentId",
                table: "SystemEnums",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AssetId",
                table: "Tickets",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AssignedToId",
                table: "Tickets",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CatalogId",
                table: "Tickets",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Category",
                table: "Tickets",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CreatedById",
                table: "Tickets",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ModifiedById",
                table: "Tickets",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_OwnerOrgUnitId",
                table: "Tickets",
                column: "OwnerOrgUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Priority",
                table: "Tickets",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Status",
                table: "Tickets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_WorkflowInstanceId",
                table: "Tickets",
                column: "WorkflowInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_WorkOrderId",
                table: "Tickets",
                column: "WorkOrderId",
                unique: true,
                filter: "[WorkOrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccesses_CreatedById",
                table: "UserAccesses",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccesses_ModifiedById",
                table: "UserAccesses",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccesses_RoleId",
                table: "UserAccesses",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccesses_SystemClaimId",
                table: "UserAccesses",
                column: "SystemClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccesses_UserId_RoleId",
                table: "UserAccesses",
                columns: new[] { "UserId", "RoleId" },
                filter: "[RoleId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccesses_UserId_SystemClaimId",
                table: "UserAccesses",
                columns: new[] { "UserId", "SystemClaimId" },
                filter: "[SystemClaimId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganizationUnits_CreatedById",
                table: "UserOrganizationUnits",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganizationUnits_ModifiedById",
                table: "UserOrganizationUnits",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganizationUnits_OrganizationUnitId",
                table: "UserOrganizationUnits",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganizationUnits_UserId",
                table: "UserOrganizationUnits",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganizationUnits_UserId_OrganizationUnitId",
                table: "UserOrganizationUnits",
                columns: new[] { "UserId", "OrganizationUnitId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PeopleId",
                table: "Users",
                column: "PeopleId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Code",
                table: "Warehouses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_CreatedById",
                table: "Warehouses",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_ModifiedById",
                table: "Warehouses",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_OwnerOrgUnitId_Visibility",
                table: "Warehouses",
                columns: new[] { "OwnerOrgUnitId", "Visibility" });

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_ParentWarehouseId",
                table: "Warehouses",
                column: "ParentWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_VisibilityChangedById",
                table: "Warehouses",
                column: "VisibilityChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowActions_ActionById",
                table: "WorkflowActions",
                column: "ActionById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowActions_ActionType",
                table: "WorkflowActions",
                column: "ActionType");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowActions_CreatedById",
                table: "WorkflowActions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowActions_ModifiedById",
                table: "WorkflowActions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowActions_WorkflowTaskId",
                table: "WorkflowActions",
                column: "WorkflowTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowDefinitions_CreatedById",
                table: "WorkflowDefinitions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowDefinitions_DocumentType",
                table: "WorkflowDefinitions",
                column: "DocumentType");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowDefinitions_IsActive",
                table: "WorkflowDefinitions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowDefinitions_ModifiedById",
                table: "WorkflowDefinitions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowDefinitions_Name",
                table: "WorkflowDefinitions",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_CreatedById",
                table: "WorkflowInstances",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_DocumentId",
                table: "WorkflowInstances",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_DocumentTypeId",
                table: "WorkflowInstances",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_ModifiedById",
                table: "WorkflowInstances",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_ParentWorkflowInstanceId",
                table: "WorkflowInstances",
                column: "ParentWorkflowInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_Status",
                table: "WorkflowInstances",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_WorkflowDefinitionId",
                table: "WorkflowInstances",
                column: "WorkflowDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_CreatedById",
                table: "WorkflowSteps",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_ModifiedById",
                table: "WorkflowSteps",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_ParentStepId",
                table: "WorkflowSteps",
                column: "ParentStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_RequiredClaimId",
                table: "WorkflowSteps",
                column: "RequiredClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_RequiredRoleId",
                table: "WorkflowSteps",
                column: "RequiredRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_StepOrder",
                table: "WorkflowSteps",
                column: "StepOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowSteps_WorkflowDefinitionId",
                table: "WorkflowSteps",
                column: "WorkflowDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_ActionById",
                table: "WorkflowTasks",
                column: "ActionById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_AssignedToId",
                table: "WorkflowTasks",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_CreatedById",
                table: "WorkflowTasks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_ModifiedById",
                table: "WorkflowTasks",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_ParentTaskId",
                table: "WorkflowTasks",
                column: "ParentTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_RequiredRoleId",
                table: "WorkflowTasks",
                column: "RequiredRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_Status",
                table: "WorkflowTasks",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_WorkflowInstanceId",
                table: "WorkflowTasks",
                column: "WorkflowInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_WorkflowStepId",
                table: "WorkflowTasks",
                column: "WorkflowStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_CreatedById",
                table: "WorkflowTransitions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_FromStepId",
                table: "WorkflowTransitions",
                column: "FromStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_ModifiedById",
                table: "WorkflowTransitions",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_Priority",
                table: "WorkflowTransitions",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_ToStepId",
                table: "WorkflowTransitions",
                column: "ToStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_AssetEntityId",
                table: "WorkOrders",
                column: "AssetEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_AssetId",
                table: "WorkOrders",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_CatalogId",
                table: "WorkOrders",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_ConditionAfter",
                table: "WorkOrders",
                column: "ConditionAfter");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_ConditionBefore",
                table: "WorkOrders",
                column: "ConditionBefore");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_CreatedById",
                table: "WorkOrders",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_MaintenanceType",
                table: "WorkOrders",
                column: "MaintenanceType");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_ModifiedById",
                table: "WorkOrders",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_OwnerOrgUnitId",
                table: "WorkOrders",
                column: "OwnerOrgUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_Priority",
                table: "WorkOrders",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_Status",
                table: "WorkOrders",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_SupervisorId",
                table: "WorkOrders",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_TicketId",
                table: "WorkOrders",
                column: "TicketId",
                unique: true,
                filter: "[TicketId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_WorkflowInstanceId",
                table: "WorkOrders",
                column: "WorkflowInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_WorkOrderNumber",
                table: "WorkOrders",
                column: "WorkOrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_WorkOrderReason",
                table: "WorkOrders",
                column: "WorkOrderReason");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_AssignedToId",
                table: "WorkOrderTasks",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_CreatedById",
                table: "WorkOrderTasks",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_MaintenanceActivityId",
                table: "WorkOrderTasks",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_MaintenanceActivityResultId",
                table: "WorkOrderTasks",
                column: "MaintenanceActivityResultId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_ModifiedById",
                table: "WorkOrderTasks",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_Status",
                table: "WorkOrderTasks",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_WorkOrderId",
                table: "WorkOrderTasks",
                column: "WorkOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeAssignments_ActivityReportAttributes_AttributeId",
                table: "ActivityReportAttributeAssignments",
                column: "AttributeId",
                principalTable: "ActivityReportAttributes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeAssignments_ActivityReportTypes_ReportTypeId",
                table: "ActivityReportAttributeAssignments",
                column: "ReportTypeId",
                principalTable: "ActivityReportTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeAssignments_SystemEnums_ScopeId",
                table: "ActivityReportAttributeAssignments",
                column: "ScopeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeAssignments_Users_CreatedById",
                table: "ActivityReportAttributeAssignments",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeAssignments_Users_ModifiedById",
                table: "ActivityReportAttributeAssignments",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributes_Assets_AssetId",
                table: "ActivityReportAttributes",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributes_MaintenanceActivities_MaintenanceActivityId",
                table: "ActivityReportAttributes",
                column: "MaintenanceActivityId",
                principalTable: "MaintenanceActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributes_SystemEnums_StatusTypeId",
                table: "ActivityReportAttributes",
                column: "StatusTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributes_Users_CreatedById",
                table: "ActivityReportAttributes",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributes_Users_ModifiedById",
                table: "ActivityReportAttributes",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeValues_ActivityReportItems_ActivityReportItemId",
                table: "ActivityReportAttributeValues",
                column: "ActivityReportItemId",
                principalTable: "ActivityReportItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeValues_ActivityReports_ActivityReportId",
                table: "ActivityReportAttributeValues",
                column: "ActivityReportId",
                principalTable: "ActivityReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeValues_Users_CreatedById",
                table: "ActivityReportAttributeValues",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportAttributeValues_Users_ModifiedById",
                table: "ActivityReportAttributeValues",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportItems_ActivityReports_ActivityReportId",
                table: "ActivityReportItems",
                column: "ActivityReportId",
                principalTable: "ActivityReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportItems_Users_CreatedById",
                table: "ActivityReportItems",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportItems_Users_ModifiedById",
                table: "ActivityReportItems",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReports_ActivityReportTypes_ReportTypeId",
                table: "ActivityReports",
                column: "ReportTypeId",
                principalTable: "ActivityReportTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReports_OrganizationUnits_OwnerOrgUnitId",
                table: "ActivityReports",
                column: "OwnerOrgUnitId",
                principalTable: "OrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReports_Users_ApprovedById",
                table: "ActivityReports",
                column: "ApprovedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReports_Users_CreatedById",
                table: "ActivityReports",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReports_Users_ModifiedById",
                table: "ActivityReports",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReports_Users_VisibilityChangedById",
                table: "ActivityReports",
                column: "VisibilityChangedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportTypes_SystemClaims_PermissionId",
                table: "ActivityReportTypes",
                column: "PermissionId",
                principalTable: "SystemClaims",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportTypes_SystemEnums_DepartmentId",
                table: "ActivityReportTypes",
                column: "DepartmentId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportTypes_Users_CreatedById",
                table: "ActivityReportTypes",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportTypes_Users_ModifiedById",
                table: "ActivityReportTypes",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_Users_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_Users_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetAttributes_Assets_AssetId",
                table: "AssetAttributes",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetAttributes_SystemEnums_AttributeTypeId",
                table: "AssetAttributes",
                column: "AttributeTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetAttributes_SystemEnums_AttributeValueId",
                table: "AssetAttributes",
                column: "AttributeValueId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetAttributes_Users_CreatedById",
                table: "AssetAttributes",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetAttributes_Users_ModifiedById",
                table: "AssetAttributes",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetComponents_Assets_ChildAssetId",
                table: "AssetComponents",
                column: "ChildAssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetComponents_Assets_ParentAssetId",
                table: "AssetComponents",
                column: "ParentAssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetComponents_Catalogs_CatalogId",
                table: "AssetComponents",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetComponents_Users_CreatedById",
                table: "AssetComponents",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetComponents_Users_ModifiedById",
                table: "AssetComponents",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLocationHistories_Assets_AssetId",
                table: "AssetLocationHistories",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLocationHistories_Locations_LocationId",
                table: "AssetLocationHistories",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLocationHistories_Members_HolderId",
                table: "AssetLocationHistories",
                column: "HolderId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLocationHistories_Users_ChangedById",
                table: "AssetLocationHistories",
                column: "ChangedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLocationHistories_Users_CreatedById",
                table: "AssetLocationHistories",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLocationHistories_Users_ModifiedById",
                table: "AssetLocationHistories",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Catalogs_CatalogId",
                table: "Assets",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Locations_LocationId",
                table: "Assets",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Members_CurrentHolderId",
                table: "Assets",
                column: "CurrentHolderId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_OrganizationUnits_OwnerOrgUnitId",
                table: "Assets",
                column: "OwnerOrgUnitId",
                principalTable: "OrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Users_CreatedById",
                table: "Assets",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Users_ModifiedById",
                table: "Assets",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Users_VisibilityChangedById",
                table: "Assets",
                column: "VisibilityChangedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_AssetTransactions_AssetTransactionEntityId",
                table: "AssetStatuses",
                column: "AssetTransactionEntityId",
                principalTable: "AssetTransactions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_MaintenanceActivityResults_SourceMaintenanceActivityResultId",
                table: "AssetStatuses",
                column: "SourceMaintenanceActivityResultId",
                principalTable: "MaintenanceActivityResults",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_Users_ChangedById",
                table: "AssetStatuses",
                column: "ChangedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_Users_CreatedById",
                table: "AssetStatuses",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_Users_ModifiedById",
                table: "AssetStatuses",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTaggings_Locations_LocationId",
                table: "AssetTaggings",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTaggings_Users_CreatedById",
                table: "AssetTaggings",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTaggings_Users_ModifiedById",
                table: "AssetTaggings",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTaggings_Users_TaggedById",
                table: "AssetTaggings",
                column: "TaggedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTaggings_Users_VerifiedById",
                table: "AssetTaggings",
                column: "VerifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTransactions_Members_IssuedById",
                table: "AssetTransactions",
                column: "IssuedById",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTransactions_Members_MemberId",
                table: "AssetTransactions",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTransactions_Members_ReceivedById",
                table: "AssetTransactions",
                column: "ReceivedById",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTransactions_Users_CreatedById",
                table: "AssetTransactions",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetTransactions_Users_ModifiedById",
                table: "AssetTransactions",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_Catalogs_CatalogEntityId",
                table: "Attachments",
                column: "CatalogEntityId",
                principalTable: "Catalogs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_Comments_CommentEntityId",
                table: "Attachments",
                column: "CommentEntityId",
                principalTable: "Comments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_Tickets_TicketEntityId",
                table: "Attachments",
                column: "TicketEntityId",
                principalTable: "Tickets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_Users_CreatedById",
                table: "Attachments",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_Users_ModifiedById",
                table: "Attachments",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Attachments_WorkOrders_WorkOrderEntityId",
                table: "Attachments",
                column: "WorkOrderEntityId",
                principalTable: "WorkOrders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Users_CreatedById",
                table: "Attributes",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Users_ModifiedById",
                table: "Attributes",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowingPolicies_CatalogCategories_CategoryId",
                table: "BorrowingPolicies",
                column: "CategoryId",
                principalTable: "CatalogCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowingPolicies_Catalogs_CatalogItemId",
                table: "BorrowingPolicies",
                column: "CatalogItemId",
                principalTable: "Catalogs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowingPolicies_Members_MemberEntityId",
                table: "BorrowingPolicies",
                column: "MemberEntityId",
                principalTable: "Members",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowingPolicies_Users_CreatedById",
                table: "BorrowingPolicies",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowingPolicies_Users_ModifiedById",
                table: "BorrowingPolicies",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CatalogAttributeValues_Catalogs_CatalogId",
                table: "CatalogAttributeValues",
                column: "CatalogId",
                principalTable: "Catalogs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CatalogAttributeValues_Users_CreatedById",
                table: "CatalogAttributeValues",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CatalogAttributeValues_Users_ModifiedById",
                table: "CatalogAttributeValues",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CatalogCategories_Users_CreatedById",
                table: "CatalogCategories",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CatalogCategories_Users_ModifiedById",
                table: "CatalogCategories",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Catalogs_OrganizationUnits_OwnerOrgUnitId",
                table: "Catalogs",
                column: "OwnerOrgUnitId",
                principalTable: "OrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Catalogs_Users_CreatedById",
                table: "Catalogs",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Catalogs_Users_ModifiedById",
                table: "Catalogs",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Catalogs_Users_VisibilityChangedById",
                table: "Catalogs",
                column: "VisibilityChangedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Catalogs_Warehouses_PrimaryWarehouseId",
                table: "Catalogs",
                column: "PrimaryWarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Tickets_TicketEntityId",
                table: "Comments",
                column: "TicketEntityId",
                principalTable: "Tickets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_CreatedById",
                table: "Comments",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_ModifiedById",
                table: "Comments",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CostCenters_Locations_LocationEntityId",
                table: "CostCenters",
                column: "LocationEntityId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CostCenters_Users_CreatedById",
                table: "CostCenters",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CostCenters_Users_ManagerId",
                table: "CostCenters",
                column: "ManagerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CostCenters_Users_ModifiedById",
                table: "CostCenters",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CostCenters_Warehouses_SubStoreWarehouseId",
                table: "CostCenters",
                column: "SubStoreWarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fines_Members_MemberId",
                table: "Fines",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fines_Members_WaivedById",
                table: "Fines",
                column: "WaivedById",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fines_Users_CreatedById",
                table: "Fines",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Fines_Users_ModifiedById",
                table: "Fines",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FiscalYears_Users_CreatedById",
                table: "FiscalYears",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FiscalYears_Users_ModifiedById",
                table: "FiscalYears",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEAssessments_People_PeopleId",
                table: "HSEAssessments",
                column: "PeopleId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEAssessments_SystemEnums_StatusId",
                table: "HSEAssessments",
                column: "StatusId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEAssessments_Users_CreatedById",
                table: "HSEAssessments",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEAssessments_Users_ModifiedById",
                table: "HSEAssessments",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_MaintenanceRequirements_PermitRequirementId",
                table: "HSEClearances",
                column: "PermitRequirementId",
                principalTable: "MaintenanceRequirements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_Users_ApprovedById",
                table: "HSEClearances",
                column: "ApprovedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_Users_CreatedById",
                table: "HSEClearances",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_Users_FireWatchPersonId",
                table: "HSEClearances",
                column: "FireWatchPersonId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_Users_ModifiedById",
                table: "HSEClearances",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_Users_RequestedById",
                table: "HSEClearances",
                column: "RequestedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_Users_StandbyPersonId",
                table: "HSEClearances",
                column: "StandbyPersonId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSEClearances_WorkOrders_WorkOrderId",
                table: "HSEClearances",
                column: "WorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSERecords_People_PeopleId",
                table: "HSERecords",
                column: "PeopleId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSERecords_SystemEnums_StatusId",
                table: "HSERecords",
                column: "StatusId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSERecords_Users_ApprovedByManagerId",
                table: "HSERecords",
                column: "ApprovedByManagerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSERecords_Users_CreatedById",
                table: "HSERecords",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSERecords_Users_ModifiedById",
                table: "HSERecords",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HSERecords_Users_SafetyOfficerId",
                table: "HSERecords",
                column: "SafetyOfficerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryBalances_Locations_LocationId",
                table: "InventoryBalances",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryBalances_Users_CreatedById",
                table: "InventoryBalances",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryBalances_Users_ModifiedById",
                table: "InventoryBalances",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryBalances_Warehouses_WarehouseId",
                table: "InventoryBalances",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Users_CreatedById",
                table: "Locations",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Users_ModifiedById",
                table: "Locations",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Warehouses_WarehouseEntityId",
                table: "Locations",
                column: "WarehouseEntityId",
                principalTable: "Warehouses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Warehouses_WarehouseId",
                table: "Locations",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_Users_CreatedById",
                table: "MaintenanceActivities",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivities_Users_ModifiedById",
                table: "MaintenanceActivities",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityAssignments_MaintenanceEventTypes_EventTypeId",
                table: "MaintenanceActivityAssignments",
                column: "EventTypeId",
                principalTable: "MaintenanceEventTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityAssignments_Users_CreatedById",
                table: "MaintenanceActivityAssignments",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityAssignments_Users_ModifiedById",
                table: "MaintenanceActivityAssignments",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_Users_CreatedById",
                table: "MaintenanceActivityResults",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_Users_ModifiedById",
                table: "MaintenanceActivityResults",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_Users_PerformedById",
                table: "MaintenanceActivityResults",
                column: "PerformedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_Users_VerifiedById",
                table: "MaintenanceActivityResults",
                column: "VerifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_MaintenanceChecklists_MaintenanceChecklistId",
                table: "MaintenanceChecklistAssignments",
                column: "MaintenanceChecklistId",
                principalTable: "MaintenanceChecklists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_Users_CreatedById",
                table: "MaintenanceChecklistAssignments",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistAssignments_Users_ModifiedById",
                table: "MaintenanceChecklistAssignments",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_MaintenanceChecklists_MaintenanceChecklistId",
                table: "MaintenanceChecklistResults",
                column: "MaintenanceChecklistId",
                principalTable: "MaintenanceChecklists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_Users_CreatedById",
                table: "MaintenanceChecklistResults",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_Users_ModifiedById",
                table: "MaintenanceChecklistResults",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklists_Users_CreatedById",
                table: "MaintenanceChecklists",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklists_Users_ModifiedById",
                table: "MaintenanceChecklists",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceEventTypes_SystemEnums_FailureCategoryId",
                table: "MaintenanceEventTypes",
                column: "FailureCategoryId",
                principalTable: "SystemEnums",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceEventTypes_SystemEnums_SeverityId",
                table: "MaintenanceEventTypes",
                column: "SeverityId",
                principalTable: "SystemEnums",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceEventTypes_Users_CreatedById",
                table: "MaintenanceEventTypes",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceEventTypes_Users_ModifiedById",
                table: "MaintenanceEventTypes",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenancePartUsages_Users_CreatedById",
                table: "MaintenancePartUsages",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenancePartUsages_Users_ModifiedById",
                table: "MaintenancePartUsages",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenancePartUsages_WorkOrders_WorkOrderId",
                table: "MaintenancePartUsages",
                column: "WorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenancePersonnelUsages_SystemEnums_RoleId",
                table: "MaintenancePersonnelUsages",
                column: "RoleId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenancePersonnelUsages_Users_CreatedById",
                table: "MaintenancePersonnelUsages",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenancePersonnelUsages_Users_ModifiedById",
                table: "MaintenancePersonnelUsages",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenancePersonnelUsages_Users_UserId",
                table: "MaintenancePersonnelUsages",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenancePersonnelUsages_WorkOrders_WorkOrderId",
                table: "MaintenancePersonnelUsages",
                column: "WorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequirements_SystemEnums_RequirementTypeId",
                table: "MaintenanceRequirements",
                column: "RequirementTypeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequirements_Users_CreatedById",
                table: "MaintenanceRequirements",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequirements_Users_ModifiedById",
                table: "MaintenanceRequirements",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitionItems_MaterialRequisitions_MaterialRequisitionId",
                table: "MaterialRequisitionItems",
                column: "MaterialRequisitionId",
                principalTable: "MaterialRequisitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitionItems_Users_CreatedById",
                table: "MaterialRequisitionItems",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitionItems_Users_ModifiedById",
                table: "MaterialRequisitionItems",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitions_OrganizationUnits_OwnerOrgUnitId",
                table: "MaterialRequisitions",
                column: "OwnerOrgUnitId",
                principalTable: "OrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitions_Users_ApprovedById",
                table: "MaterialRequisitions",
                column: "ApprovedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitions_Users_CreatedById",
                table: "MaterialRequisitions",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitions_Users_ModifiedById",
                table: "MaterialRequisitions",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitions_Users_RequesterId",
                table: "MaterialRequisitions",
                column: "RequesterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitions_Warehouses_WarehouseId",
                table: "MaterialRequisitions",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequisitionStockDocuments_StockDocuments_IssuedDocumentsId",
                table: "MaterialRequisitionStockDocuments",
                column: "IssuedDocumentsId",
                principalTable: "StockDocuments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_People_PeopleId",
                table: "Members",
                column: "PeopleId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Users_CreatedById",
                table: "Members",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Users_ModifiedById",
                table: "Members",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Warehouses_AssignedWarehouseId",
                table: "Members",
                column: "AssignedWarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OAuth2AuthorizationCodes_Users_CreatedById",
                table: "OAuth2AuthorizationCodes",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OAuth2AuthorizationCodes_Users_ModifiedById",
                table: "OAuth2AuthorizationCodes",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OAuth2Clients_Users_CreatedById",
                table: "OAuth2Clients",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OAuth2Clients_Users_ModifiedById",
                table: "OAuth2Clients",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OAuth2RefreshTokens_Users_CreatedById",
                table: "OAuth2RefreshTokens",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OAuth2RefreshTokens_Users_ModifiedById",
                table: "OAuth2RefreshTokens",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationUnits_Users_CreatedById",
                table: "OrganizationUnits",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationUnits_Users_ManagerUserId",
                table: "OrganizationUnits",
                column: "ManagerUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationUnits_Users_ModifiedById",
                table: "OrganizationUnits",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_People_Users_CreatedById",
                table: "People",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_People_Users_ModifiedById",
                table: "People",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_ActivityReportAttributes_AttributeId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReportAttributes_AttributeId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReports_ActivityReportTypes_ReportTypeId",
                table: "ActivityReports");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReportItems_Users_CreatedById",
                table: "ActivityReportItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReportItems_Users_ModifiedById",
                table: "ActivityReportItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReports_Users_ApprovedById",
                table: "ActivityReports");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReports_Users_CreatedById",
                table: "ActivityReports");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReports_Users_ModifiedById",
                table: "ActivityReports");

            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReports_Users_VisibilityChangedById",
                table: "ActivityReports");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Users_CreatedById",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Users_ModifiedById",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Users_VisibilityChangedById",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_Users_ChangedById",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_Users_CreatedById",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_Users_ModifiedById",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetTransactions_Users_CreatedById",
                table: "AssetTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetTransactions_Users_ModifiedById",
                table: "AssetTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_CatalogCategories_Users_CreatedById",
                table: "CatalogCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_CatalogCategories_Users_ModifiedById",
                table: "CatalogCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_Catalogs_Users_CreatedById",
                table: "Catalogs");

            migrationBuilder.DropForeignKey(
                name: "FK_Catalogs_Users_ModifiedById",
                table: "Catalogs");

            migrationBuilder.DropForeignKey(
                name: "FK_Catalogs_Users_VisibilityChangedById",
                table: "Catalogs");

            migrationBuilder.DropForeignKey(
                name: "FK_CostCenters_Users_CreatedById",
                table: "CostCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_CostCenters_Users_ManagerId",
                table: "CostCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_CostCenters_Users_ModifiedById",
                table: "CostCenters");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Users_CreatedById",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Users_ModifiedById",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_Users_CreatedById",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivities_Users_ModifiedById",
                table: "MaintenanceActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_Users_CreatedById",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_Users_ModifiedById",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_Users_PerformedById",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_Users_VerifiedById",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_Users_CreatedById",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_Members_Users_ModifiedById",
                table: "Members");

            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationUnits_Users_CreatedById",
                table: "OrganizationUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationUnits_Users_ManagerUserId",
                table: "OrganizationUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationUnits_Users_ModifiedById",
                table: "OrganizationUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_People_Users_CreatedById",
                table: "People");

            migrationBuilder.DropForeignKey(
                name: "FK_People_Users_ModifiedById",
                table: "People");

            migrationBuilder.DropForeignKey(
                name: "FK_Warehouses_Users_CreatedById",
                table: "Warehouses");

            migrationBuilder.DropForeignKey(
                name: "FK_Warehouses_Users_ModifiedById",
                table: "Warehouses");

            migrationBuilder.DropForeignKey(
                name: "FK_Warehouses_Users_VisibilityChangedById",
                table: "Warehouses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_Assets_AssetId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetTransactions_Assets_PhysicalAssetId",
                table: "AssetTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_Assets_AssetId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_MaintenanceActivities_MaintenanceActivityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_ActivityReportItems_ActivityReportItemId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReportItems_ActivityReportItemEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_ActivityReports_ActivityReportId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_ActivityReports_ActivityReportEntityId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_Warehouses_OrganizationUnits_OwnerOrgUnitId",
                table: "Warehouses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetTransactions_Members_IssuedById",
                table: "AssetTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetTransactions_Members_MemberId",
                table: "AssetTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetTransactions_Members_ReceivedById",
                table: "AssetTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_AssetTransactions_AssetTransactionEntityId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_MaintenanceActivityResults_SourceMaintenanceActivityResultId",
                table: "AssetStatuses");

            migrationBuilder.DropTable(
                name: "ActivityReportAttributeAssignments");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AssetAttributes");

            migrationBuilder.DropTable(
                name: "AssetComponents");

            migrationBuilder.DropTable(
                name: "AssetLocationHistories");

            migrationBuilder.DropTable(
                name: "AssetTaggings");

            migrationBuilder.DropTable(
                name: "Attachments");

            migrationBuilder.DropTable(
                name: "BorrowingPolicies");

            migrationBuilder.DropTable(
                name: "CatalogAttributeValues");

            migrationBuilder.DropTable(
                name: "Fines");

            migrationBuilder.DropTable(
                name: "HSEAssessments");

            migrationBuilder.DropTable(
                name: "HSEClearances");

            migrationBuilder.DropTable(
                name: "HSERecords");

            migrationBuilder.DropTable(
                name: "MaintenanceActivityAssignments");

            migrationBuilder.DropTable(
                name: "MaintenanceChecklistAssignments");

            migrationBuilder.DropTable(
                name: "MaintenanceChecklistResults");

            migrationBuilder.DropTable(
                name: "MaintenancePartUsages");

            migrationBuilder.DropTable(
                name: "MaintenancePersonnelUsages");

            migrationBuilder.DropTable(
                name: "MaterialRequisitionItems");

            migrationBuilder.DropTable(
                name: "MaterialRequisitionStockDocuments");

            migrationBuilder.DropTable(
                name: "OAuth2AuthorizationCodes");

            migrationBuilder.DropTable(
                name: "OAuth2Clients");

            migrationBuilder.DropTable(
                name: "OAuth2RefreshTokens");

            migrationBuilder.DropTable(
                name: "PhysicalInventoryItems");

            migrationBuilder.DropTable(
                name: "PurchaseMaterialRequisitions");

            migrationBuilder.DropTable(
                name: "PurchaseRequisitionItems");

            migrationBuilder.DropTable(
                name: "Renewals");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "RoleSystemClaims");

            migrationBuilder.DropTable(
                name: "StockDocumentItems");

            migrationBuilder.DropTable(
                name: "UserAccesses");

            migrationBuilder.DropTable(
                name: "UserOrganizationUnits");

            migrationBuilder.DropTable(
                name: "WorkflowActions");

            migrationBuilder.DropTable(
                name: "WorkflowTransitions");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Attributes");

            migrationBuilder.DropTable(
                name: "MaintenanceRequirements");

            migrationBuilder.DropTable(
                name: "MaintenanceEventTypes");

            migrationBuilder.DropTable(
                name: "ActivityReportAttributeValues");

            migrationBuilder.DropTable(
                name: "MaintenanceChecklists");

            migrationBuilder.DropTable(
                name: "PhysicalInventories");

            migrationBuilder.DropTable(
                name: "MaterialRequisitions");

            migrationBuilder.DropTable(
                name: "PurchaseRequisitions");

            migrationBuilder.DropTable(
                name: "InventoryBalances");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "WorkflowTasks");

            migrationBuilder.DropTable(
                name: "StockDocuments");

            migrationBuilder.DropTable(
                name: "WorkflowSteps");

            migrationBuilder.DropTable(
                name: "FiscalYears");

            migrationBuilder.DropTable(
                name: "WorkOrderTasks");

            migrationBuilder.DropTable(
                name: "WorkOrders");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "WorkflowInstances");

            migrationBuilder.DropTable(
                name: "WorkflowDefinitions");

            migrationBuilder.DropTable(
                name: "ActivityReportAttributes");

            migrationBuilder.DropTable(
                name: "ActivityReportTypes");

            migrationBuilder.DropTable(
                name: "SystemClaims");

            migrationBuilder.DropTable(
                name: "SystemEnums");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "Catalogs");

            migrationBuilder.DropTable(
                name: "CatalogCategories");

            migrationBuilder.DropTable(
                name: "MaintenanceActivities");

            migrationBuilder.DropTable(
                name: "ActivityReportItems");

            migrationBuilder.DropTable(
                name: "ActivityReports");

            migrationBuilder.DropTable(
                name: "OrganizationUnits");

            migrationBuilder.DropTable(
                name: "CostCenters");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "People");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropTable(
                name: "AssetTransactions");

            migrationBuilder.DropTable(
                name: "MaintenanceActivityResults");

            migrationBuilder.DropTable(
                name: "AssetStatuses");
        }
    }
}
