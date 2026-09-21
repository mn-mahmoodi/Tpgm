using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FiscalYears", x => x.Id);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OAuth2RefreshTokens", x => x.Id);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemClaims", x => x.Id);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                name: "RoleSystemClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    SystemClaimId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    DataTypeId = table.Column<int>(type: "int", nullable: false),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attributes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attributes_SystemEnums_DataTypeId",
                        column: x => x.DataTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HSEAssessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HSEAssessments_People_PeopleId",
                        column: x => x.PeopleId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEAssessments_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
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
                    WarehouseTypeId = table.Column<int>(type: "int", nullable: false),
                    ParentWarehouseId = table.Column<int>(type: "int", nullable: true),
                    AssignedToEntity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Warehouses_SystemEnums_WarehouseTypeId",
                        column: x => x.WarehouseTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DefaultPriority = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowDefinitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowDefinitions_SystemEnums_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HSERecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HSERecords_People_PeopleId",
                        column: x => x.PeopleId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSERecords_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSERecords_Users_ApprovedByManagerId",
                        column: x => x.ApprovedByManagerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSERecords_Users_SafetyOfficerId",
                        column: x => x.SafetyOfficerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OperationReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShiftId = table.Column<int>(type: "int", nullable: false),
                    ShiftTypeId = table.Column<int>(type: "int", nullable: true),
                    ShiftEngineerId = table.Column<int>(type: "int", nullable: false),
                    ReportDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WorkReport = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    NextShiftRemarks = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    MealCount = table.Column<int>(type: "int", nullable: true),
                    OutsideCalls = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationReports_SystemEnums_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationReports_SystemEnums_ShiftTypeId",
                        column: x => x.ShiftTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationReports_Users_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationReports_Users_ShiftEngineerId",
                        column: x => x.ShiftEngineerId,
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
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_UserAccesses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserSystemClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SystemClaimId = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSystemClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSystemClaims_SystemClaims_SystemClaimId",
                        column: x => x.SystemClaimId,
                        principalTable: "SystemClaims",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserSystemClaims_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Catalogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntryTypeId = table.Column<int>(type: "int", nullable: false),
                    CirculationModeId = table.Column<int>(type: "int", nullable: false),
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
                    ExtendedMetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_Catalogs_SystemEnums_CirculationModeId",
                        column: x => x.CirculationModeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Catalogs_SystemEnums_EntryTypeId",
                        column: x => x.EntryTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Catalogs_Warehouses_PrimaryWarehouseId",
                        column: x => x.PrimaryWarehouseId,
                        principalTable: "Warehouses",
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
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Capacity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    UsedCapacity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WarehouseEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_Locations_SystemEnums_TypeId",
                        column: x => x.TypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Locations_Warehouses_WarehouseEntityId",
                        column: x => x.WarehouseEntityId,
                        principalTable: "Warehouses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Locations_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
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
                    MemberTypeId = table.Column<int>(type: "int", nullable: false),
                    MembershipStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MembershipEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    MaxBorrowLimit = table.Column<int>(type: "int", nullable: false),
                    CurrentBorrowedCount = table.Column<int>(type: "int", nullable: false),
                    HasOverdueItems = table.Column<bool>(type: "bit", nullable: false),
                    HasFines = table.Column<bool>(type: "bit", nullable: false),
                    TotalFinesBalance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PIN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RFID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NotificationPreferencesId = table.Column<int>(type: "int", nullable: false),
                    PreferredLanguage = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Members_People_PeopleId",
                        column: x => x.PeopleId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Members_SystemEnums_MemberTypeId",
                        column: x => x.MemberTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Members_SystemEnums_NotificationPreferencesId",
                        column: x => x.NotificationPreferencesId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Members_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Members_Warehouses_AssignedWarehouseId",
                        column: x => x.AssignedWarehouseId,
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
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StartedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ParentWorkflowInstanceId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowInstances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowInstances_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                name: "OperationReportItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    UnitNumber = table.Column<int>(type: "int", nullable: false),
                    ProductionMW = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FuelTypeId = table.Column<int>(type: "int", nullable: false),
                    IsCommonSteamActive = table.Column<bool>(type: "bit", nullable: false),
                    SootBlowerFurnaceDone = table.Column<bool>(type: "bit", nullable: false),
                    SootBlowerAirHeaterDone = table.Column<bool>(type: "bit", nullable: false),
                    SootBlowerNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GeneralNote = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationReportItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationReportItems_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationReportItems_SystemEnums_FuelTypeId",
                        column: x => x.FuelTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_CatalogAttributeValues_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MaintenanceTypeId = table.Column<int>(type: "int", nullable: false),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    ScheduleTypeId = table.Column<int>(type: "int", nullable: false),
                    IntervalValue = table.Column<int>(type: "int", nullable: true),
                    IntervalUnit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DayOfMonth = table.Column<int>(type: "int", nullable: true),
                    MonthOfYear = table.Column<int>(type: "int", nullable: true),
                    FixedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LeadTimeDays = table.Column<int>(type: "int", nullable: true),
                    SourceScheduleId = table.Column<int>(type: "int", nullable: true),
                    IsInherited = table.Column<bool>(type: "bit", nullable: false),
                    IsOverridden = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceSchedules_CatalogCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceSchedules_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceSchedules_MaintenanceSchedules_SourceScheduleId",
                        column: x => x.SourceScheduleId,
                        principalTable: "MaintenanceSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceSchedules_SystemEnums_MaintenanceTypeId",
                        column: x => x.MaintenanceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceSchedules_SystemEnums_ScheduleTypeId",
                        column: x => x.ScheduleTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SubStoreWarehouseId = table.Column<int>(type: "int", nullable: true),
                    ParentCostCenterId = table.Column<int>(type: "int", nullable: true),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    LocationEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_CostCenters_Locations_LocationEntityId",
                        column: x => x.LocationEntityId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CostCenters_SystemEnums_TypeId",
                        column: x => x.TypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CostCenters_Users_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CostCenters_Warehouses_SubStoreWarehouseId",
                        column: x => x.SubStoreWarehouseId,
                        principalTable: "Warehouses",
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
                    CountTypeId = table.Column<int>(type: "int", nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FiscalYearId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_PhysicalInventories_SystemEnums_CountTypeId",
                        column: x => x.CountTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventories_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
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
                name: "Assets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    AssetNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Barcode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RFID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QRCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    CurrentHolderId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ConditionId = table.Column<int>(type: "int", nullable: false),
                    AcquisitionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcquisitionCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Supplier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PurchaseOrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CallNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DeweyDecimal = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Edition = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Volume = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CopyNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsReferenceCopy = table.Column<bool>(type: "bit", nullable: false),
                    LastInventoryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastMaintenanceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextMaintenanceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaintenanceNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WarrantyExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TechnicalSpecs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastServiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextScheduledServiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OperatingHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OperatingCycles = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ServiceCounter = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assets_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_Members_CurrentHolderId",
                        column: x => x.CurrentHolderId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_SystemEnums_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assets_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BorrowingPolicies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogItemId = table.Column<int>(type: "int", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    MemberTypeId = table.Column<int>(type: "int", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowingPolicies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BorrowingPolicies_CatalogCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BorrowingPolicies_Catalogs_CatalogItemId",
                        column: x => x.CatalogItemId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BorrowingPolicies_Members_MemberEntityId",
                        column: x => x.MemberEntityId,
                        principalTable: "Members",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BorrowingPolicies_SystemEnums_MemberTypeId",
                        column: x => x.MemberTypeId,
                        principalTable: "SystemEnums",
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
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StartedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    RequiredRoleId = table.Column<int>(type: "int", nullable: true),
                    ActionById = table.Column<int>(type: "int", nullable: true),
                    ActionTypeId = table.Column<int>(type: "int", nullable: true),
                    ActionComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ParentTaskId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_SystemEnums_ActionTypeId",
                        column: x => x.ActionTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_SystemEnums_RequiredRoleId",
                        column: x => x.RequiredRoleId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowTasks_SystemEnums_StatusId",
                        column: x => x.StatusId,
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowTransitions", x => x.Id);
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
                name: "OperationVisits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    VisitTypeId = table.Column<int>(type: "int", nullable: false),
                    IsPerformed = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationVisits_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationVisits_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationVisits_SystemEnums_VisitTypeId",
                        column: x => x.VisitTypeId,
                        principalTable: "SystemEnums",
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
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PriorityId = table.Column<int>(type: "int", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: true),
                    DeliveryAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequiredDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_MaterialRequisitions_SystemEnums_PriorityId",
                        column: x => x.PriorityId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequisitions_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequisitions_Users_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequisitions_Users_RequesterId",
                        column: x => x.RequesterId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequisitions_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetAttributes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetAttributes_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetAttributes_SystemEnums_AttributeTypeId",
                        column: x => x.AttributeTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetAttributes_SystemEnums_AttributeValueId",
                        column: x => x.AttributeValueId,
                        principalTable: "SystemEnums",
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
                    TagTypeId = table.Column<int>(type: "int", nullable: false),
                    TagValue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TaggingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TaggedById = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VerifiedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_AssetTaggings_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetTaggings_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetTaggings_SystemEnums_TagTypeId",
                        column: x => x.TagTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetTaggings_Users_TaggedById",
                        column: x => x.TaggedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetTaggings_Users_VerifiedById",
                        column: x => x.VerifiedById,
                        principalTable: "Users",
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
                    TransactionTypeId = table.Column<int>(type: "int", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    RenewalCount = table.Column<int>(type: "int", nullable: false),
                    CheckOutConditionId = table.Column<int>(type: "int", nullable: true),
                    CheckInConditionId = table.Column<int>(type: "int", nullable: true),
                    CheckOutNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CheckInNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LateFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DamageFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ProcessingFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    FeesPaid = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_AssetTransactions_Members_IssuedById",
                        column: x => x.IssuedById,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetTransactions_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetTransactions_Members_ReceivedById",
                        column: x => x.ReceivedById,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssetTransactions_SystemEnums_CheckInConditionId",
                        column: x => x.CheckInConditionId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetTransactions_SystemEnums_CheckOutConditionId",
                        column: x => x.CheckOutConditionId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetTransactions_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetTransactions_SystemEnums_TransactionTypeId",
                        column: x => x.TransactionTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OperationReportId = table.Column<int>(type: "int", nullable: false),
                    OperationReportItemId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    EquipmentStatusId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentStatus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentStatus_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentStatus_OperationReportItems_OperationReportItemId",
                        column: x => x.OperationReportItemId,
                        principalTable: "OperationReportItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentStatus_OperationReports_OperationReportId",
                        column: x => x.OperationReportId,
                        principalTable: "OperationReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentStatus_SystemEnums_EquipmentStatusId",
                        column: x => x.EquipmentStatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryBalances_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InventoryBalances_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryBalances_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryBalances_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceActivities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceScheduleId = table.Column<int>(type: "int", nullable: true),
                    CatalogCategoryId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ActivityCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedDurationMinutes = table.Column<int>(type: "int", nullable: true),
                    RequiredSkillLevelId = table.Column<int>(type: "int", nullable: true),
                    ExecutionLevelId = table.Column<int>(type: "int", nullable: true),
                    CrewSize = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    ActivityTypeId = table.Column<int>(type: "int", nullable: true),
                    TaskTypeId = table.Column<int>(type: "int", nullable: true),
                    CriticalityId = table.Column<int>(type: "int", nullable: true),
                    TriggerTypeId = table.Column<int>(type: "int", nullable: true),
                    IntervalHours = table.Column<int>(type: "int", nullable: true),
                    IntervalDays = table.Column<int>(type: "int", nullable: true),
                    IntervalMonths = table.Column<int>(type: "int", nullable: true),
                    IntervalCycles = table.Column<int>(type: "int", nullable: true),
                    ConditionCriteria = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiresElectricalIsolation = table.Column<bool>(type: "bit", nullable: false),
                    RequiresMechanicalIsolation = table.Column<bool>(type: "bit", nullable: false),
                    RequiresProcessIsolation = table.Column<bool>(type: "bit", nullable: false),
                    RequiresSimulation = table.Column<bool>(type: "bit", nullable: false),
                    IsolationNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RequiresHotWorkPermit = table.Column<bool>(type: "bit", nullable: false),
                    RequiresConfinedSpacePermit = table.Column<bool>(type: "bit", nullable: false),
                    RequiresHeightPermit = table.Column<bool>(type: "bit", nullable: false),
                    RequiresExcavationPermit = table.Column<bool>(type: "bit", nullable: false),
                    RequiresRadiographyPermit = table.Column<bool>(type: "bit", nullable: false),
                    RequiresLiftingPermit = table.Column<bool>(type: "bit", nullable: false),
                    RequiresElectricalIsolationPermit = table.Column<bool>(type: "bit", nullable: false),
                    RequiresGasTesting = table.Column<bool>(type: "bit", nullable: false),
                    RequiresFireWatch = table.Column<bool>(type: "bit", nullable: false),
                    RequiresStandbyPerson = table.Column<bool>(type: "bit", nullable: false),
                    RequiresRescuePlan = table.Column<bool>(type: "bit", nullable: false),
                    RequiresJSA = table.Column<bool>(type: "bit", nullable: false),
                    RiskLevelId = table.Column<int>(type: "int", nullable: true),
                    HSENotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RequiredTools = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SpecialTools = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeasuringInstruments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiredPPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceActivities", x => x.Id);
                    table.CheckConstraint("CK_MaintenanceActivity_OneOwner", "(CASE WHEN MaintenanceScheduleId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogCategoryId IS NULL THEN 0 ELSE 1 END +  CASE WHEN CatalogId IS NULL THEN 0 ELSE 1 END +  CASE WHEN AssetId IS NULL THEN 0 ELSE 1 END) <= 1");
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_CatalogCategories_CatalogCategoryId",
                        column: x => x.CatalogCategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_MaintenanceActivities_SourceActivityId",
                        column: x => x.SourceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_MaintenanceSchedules_MaintenanceScheduleId",
                        column: x => x.MaintenanceScheduleId,
                        principalTable: "MaintenanceSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_SystemEnums_ActivityTypeId",
                        column: x => x.ActivityTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_SystemEnums_CriticalityId",
                        column: x => x.CriticalityId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_SystemEnums_ExecutionLevelId",
                        column: x => x.ExecutionLevelId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_SystemEnums_RequiredSkillLevelId",
                        column: x => x.RequiredSkillLevelId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_SystemEnums_RiskLevelId",
                        column: x => x.RiskLevelId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_SystemEnums_TaskTypeId",
                        column: x => x.TaskTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceActivities_SystemEnums_TriggerTypeId",
                        column: x => x.TriggerTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceScheduleAssets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceScheduleId = table.Column<int>(type: "int", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    LastServiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastOperatingHours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NextServiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCustomized = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceScheduleAssets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceScheduleAssets_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceScheduleAssets_MaintenanceSchedules_MaintenanceScheduleId",
                        column: x => x.MaintenanceScheduleId,
                        principalTable: "MaintenanceSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OperationReportAttributes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequirementTypeId = table.Column<int>(type: "int", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    VisitTypeId = table.Column<int>(type: "int", nullable: true),
                    UnitNumber = table.Column<int>(type: "int", nullable: true),
                    AllowedStatusId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationReportAttributes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributes_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributes_SystemEnums_AllowedStatusId",
                        column: x => x.AllowedStatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributes_SystemEnums_RequirementTypeId",
                        column: x => x.RequirementTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OperationReportAttributes_SystemEnums_VisitTypeId",
                        column: x => x.VisitTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id");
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
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PositionInQueue = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NotificationSent = table.Column<bool>(type: "bit", nullable: false),
                    NotificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NotificationMethodId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_Reservations_SystemEnums_NotificationMethodId",
                        column: x => x.NotificationMethodId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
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
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    PriorityId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WorkOrderId = table.Column<int>(type: "int", nullable: true),
                    Resolution = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<int>(type: "int", nullable: true),
                    WorkflowInstanceId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_Tickets_SystemEnums_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_SystemEnums_PriorityId",
                        column: x => x.PriorityId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Users_AssignedToId",
                        column: x => x.AssignedToId,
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
                name: "WorkflowActions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkflowTaskId = table.Column<int>(type: "int", nullable: false),
                    ActionTypeId = table.Column<int>(type: "int", nullable: false),
                    ActionById = table.Column<int>(type: "int", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Metadata = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowActions_SystemEnums_ActionTypeId",
                        column: x => x.ActionTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowActions_Users_ActionById",
                        column: x => x.ActionById,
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_MaterialRequisitionItems_MaterialRequisitions_MaterialRequisitionId",
                        column: x => x.MaterialRequisitionId,
                        principalTable: "MaterialRequisitions",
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
                    FineTypeId = table.Column<int>(type: "int", nullable: false),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_Fines_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Fines_Members_WaivedById",
                        column: x => x.WaivedById,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Fines_SystemEnums_FineTypeId",
                        column: x => x.FineTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceChecklistItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ExpectedValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceChecklistItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistItems_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceHSERequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceTypeId = table.Column<int>(type: "int", nullable: false),
                    RequiresHSEClearance = table.Column<bool>(type: "bit", nullable: false),
                    HSEInformationRequired = table.Column<bool>(type: "bit", nullable: false),
                    HSEClearanceTypeId = table.Column<int>(type: "int", nullable: true),
                    DefaultExpiryHours = table.Column<int>(type: "int", nullable: true),
                    ConditionsDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceHSERequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceHSERequirements_CatalogCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "CatalogCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceHSERequirements_Catalogs_CatalogId",
                        column: x => x.CatalogId,
                        principalTable: "Catalogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceHSERequirements_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceHSERequirements_SystemEnums_HSEClearanceTypeId",
                        column: x => x.HSEClearanceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceHSERequirements_SystemEnums_MaintenanceTypeId",
                        column: x => x.MaintenanceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenancePermitRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaintenanceActivityId = table.Column<int>(type: "int", nullable: false),
                    PermitTypeId = table.Column<int>(type: "int", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ValidityHours = table.Column<int>(type: "int", nullable: true),
                    RequiresGasTest = table.Column<bool>(type: "bit", nullable: false),
                    RequiresFireWatch = table.Column<bool>(type: "bit", nullable: false),
                    RequiresStandbyPerson = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenancePermitRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenancePermitRequirements_MaintenanceActivities_MaintenanceActivityId",
                        column: x => x.MaintenanceActivityId,
                        principalTable: "MaintenanceActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaintenancePermitRequirements_SystemEnums_PermitTypeId",
                        column: x => x.PermitTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceTypeId = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    HasAttachments = table.Column<bool>(type: "bit", nullable: false),
                    IsInternal = table.Column<bool>(type: "bit", nullable: false),
                    IsWorkflowAction = table.Column<bool>(type: "bit", nullable: false),
                    MetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TicketEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_SystemEnums_ReferenceTypeId",
                        column: x => x.ReferenceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Tickets_TicketEntityId",
                        column: x => x.TicketEntityId,
                        principalTable: "Tickets",
                        principalColumn: "Id");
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
                    WorkOrderReasonId = table.Column<int>(type: "int", nullable: false),
                    MaintenanceTypeId = table.Column<int>(type: "int", nullable: true),
                    TicketId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    CatalogId = table.Column<int>(type: "int", nullable: true),
                    MaintenanceScheduleId = table.Column<int>(type: "int", nullable: true),
                    PriorityId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ScheduledStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ScheduledEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConditionBeforeId = table.Column<int>(type: "int", nullable: true),
                    ConditionAfterId = table.Column<int>(type: "int", nullable: true),
                    IssuesFound = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    WorkPerformed = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SupervisorId = table.Column<int>(type: "int", nullable: true),
                    WorkflowInstanceId = table.Column<int>(type: "int", nullable: true),
                    AssetEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_WorkOrders_MaintenanceSchedules_MaintenanceScheduleId",
                        column: x => x.MaintenanceScheduleId,
                        principalTable: "MaintenanceSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_SystemEnums_ConditionAfterId",
                        column: x => x.ConditionAfterId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_SystemEnums_ConditionBeforeId",
                        column: x => x.ConditionBeforeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_SystemEnums_MaintenanceTypeId",
                        column: x => x.MaintenanceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_SystemEnums_PriorityId",
                        column: x => x.PriorityId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_SystemEnums_WorkOrderReasonId",
                        column: x => x.WorkOrderReasonId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrders_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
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
                name: "Attachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceTypeId = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<int>(type: "int", nullable: false),
                    AttachmentTypeId = table.Column<int>(type: "int", nullable: false),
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
                    CatalogEntityId = table.Column<int>(type: "int", nullable: true),
                    CommentEntityId = table.Column<int>(type: "int", nullable: true),
                    OperationReportEntityId = table.Column<int>(type: "int", nullable: true),
                    TicketEntityId = table.Column<int>(type: "int", nullable: true),
                    WorkOrderEntityId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attachments_Catalogs_CatalogEntityId",
                        column: x => x.CatalogEntityId,
                        principalTable: "Catalogs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachments_Comments_CommentEntityId",
                        column: x => x.CommentEntityId,
                        principalTable: "Comments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachments_OperationReports_OperationReportEntityId",
                        column: x => x.OperationReportEntityId,
                        principalTable: "OperationReports",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachments_SystemEnums_AttachmentTypeId",
                        column: x => x.AttachmentTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Attachments_SystemEnums_ReferenceTypeId",
                        column: x => x.ReferenceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Attachments_Tickets_TicketEntityId",
                        column: x => x.TicketEntityId,
                        principalTable: "Tickets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachments_WorkOrders_WorkOrderEntityId",
                        column: x => x.WorkOrderEntityId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "IsolationCertificates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    CertificateNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsolationTypeId = table.Column<int>(type: "int", nullable: false),
                    IsolationPoint = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsolationMethod = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsolatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeIsolatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    RequestedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedById = table.Column<int>(type: "int", nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IsolationCertificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_SystemEnums_IsolationTypeId",
                        column: x => x.IsolationTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_Users_RequestedById",
                        column: x => x.RequestedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_Users_VerifiedById",
                        column: x => x.VerifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsolationCertificates_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkOrderParts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    CatalogId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    HoursWorked = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "WorkOrderTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    AssignedToId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ScheduledStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ScheduledEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletionNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkOrderTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkOrderTasks_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkOrderTasks_Users_AssignedToId",
                        column: x => x.AssignedToId,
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
                name: "HSEClearances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    ClearanceTypeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HSEClearances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HSEClearances_IsolationCertificates_IsolationCertificateId",
                        column: x => x.IsolationCertificateId,
                        principalTable: "IsolationCertificates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEClearances_MaintenancePermitRequirements_PermitRequirementId",
                        column: x => x.PermitRequirementId,
                        principalTable: "MaintenancePermitRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEClearances_SystemEnums_ClearanceTypeId",
                        column: x => x.ClearanceTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEClearances_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEClearances_Users_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEClearances_Users_FireWatchPersonId",
                        column: x => x.FireWatchPersonId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEClearances_Users_RequestedById",
                        column: x => x.RequestedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEClearances_Users_StandbyPersonId",
                        column: x => x.StandbyPersonId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HSEClearances_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceChecklistResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    WorkOrderTaskId = table.Column<int>(type: "int", nullable: true),
                    ChecklistItemId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CheckedById = table.Column<int>(type: "int", nullable: true),
                    CheckedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceChecklistResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResults_MaintenanceChecklistItems_ChecklistItemId",
                        column: x => x.ChecklistItemId,
                        principalTable: "MaintenanceChecklistItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResults_Users_CheckedById",
                        column: x => x.CheckedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResults_WorkOrderTasks_WorkOrderTaskId",
                        column: x => x.WorkOrderTaskId,
                        principalTable: "WorkOrderTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceChecklistResults_WorkOrders_WorkOrderId",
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
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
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
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GLAccountCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AttachmentIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CostCenterId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                        name: "FK_StockDocuments_SystemEnums_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockDocuments_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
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
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialRequisitionStockDocuments_StockDocuments_IssuedDocumentsId",
                        column: x => x.IssuedDocumentsId,
                        principalTable: "StockDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                    VarianceResolutionId = table.Column<int>(type: "int", nullable: true),
                    VarianceExplanation = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RequiresApproval = table.Column<bool>(type: "bit", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    AdjustmentCreated = table.Column<bool>(type: "bit", nullable: false),
                    StockAdjustmentDocumentId = table.Column<int>(type: "int", nullable: true),
                    CountedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CountedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifiedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ItemConditionId = table.Column<int>(type: "int", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_SystemEnums_ItemConditionId",
                        column: x => x.ItemConditionId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhysicalInventoryItems_SystemEnums_VarianceResolutionId",
                        column: x => x.VarianceResolutionId,
                        principalTable: "SystemEnums",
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
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PriorityId = table.Column<int>(type: "int", nullable: false),
                    PurposeId = table.Column<int>(type: "int", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: true),
                    Justification = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RequiredDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedById = table.Column<int>(type: "int", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReceivedDocumentId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRequisitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_StockDocuments_ReceivedDocumentId",
                        column: x => x.ReceivedDocumentId,
                        principalTable: "StockDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_SystemEnums_PriorityId",
                        column: x => x.PriorityId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_SystemEnums_PurposeId",
                        column: x => x.PurposeId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_SystemEnums_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemEnums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseRequisitions_Users_ApprovedById",
                        column: x => x.ApprovedById,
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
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
                });

            migrationBuilder.InsertData(
                table: "SystemEnums",
                columns: new[] { "Id", "BadgeColor", "Code", "Color", "CreateDate", "CreatedBy", "Description", "DisplayOrder", "Icon", "IsActive", "IsDeleted", "IsSystem", "LocalizationKey", "Metadata", "ModifiedBy", "ModifyDate", "Name", "ParentId", "Title" },
                values: new object[,]
                {
                    { 5001, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 500, null, true, false, true, null, null, null, null, "PermitType", null, "نوع پرمیت" },
                    { 5201, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 501, null, true, false, true, null, null, null, null, "RiskLevel", null, "سطح ریسک" },
                    { 5301, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 502, null, true, false, true, null, null, null, null, "IsolationType", null, "نوع ایزولاسیون" },
                    { 5401, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 503, null, true, false, true, null, null, null, null, "IsolationStatus", null, "وضعیت ایزولاسیون" },
                    { 5501, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 504, null, true, false, true, null, null, null, null, "GasTestType", null, "نوع تست گاز" },
                    { 5601, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 505, null, true, false, true, null, null, null, null, "MaintenanceActivityType", null, "نوع فعالیت نگهداری" },
                    { 5701, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 506, null, true, false, true, null, null, null, null, "MaintenanceTriggerType", null, "نوع محرک نگهداری" },
                    { 5801, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 507, null, true, false, true, null, null, null, null, "MaintenanceCriticality", null, "اهمیت نگهداری" },
                    { 5901, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 508, null, true, false, true, null, null, null, null, "MaintenanceExecutionLevel", null, "سطح اجرای نگهداری" },
                    { 5920, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 509, null, true, false, true, null, null, null, null, "MaintenanceTaskType", null, "نوع کار اجرایی" },
                    { 5101, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "HotWork", 5001, "پرمیت کار گرم" },
                    { 5102, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "ColdWork", 5001, "پرمیت کار سرد" },
                    { 5103, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "ConfinedSpace", 5001, "ورود به فضای بسته" },
                    { 5104, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "WorkingAtHeight", 5001, "کار در ارتفاع" },
                    { 5105, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "ElectricalIsolation", 5001, "ایزوله الکتریکی" },
                    { 5106, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "Radiography", 5001, "پرتونگاری صنعتی" },
                    { 5107, null, 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 7, null, true, false, true, null, null, null, null, "Excavation", 5001, "حفاری" },
                    { 5108, null, 8, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 8, null, true, false, true, null, null, null, null, "Lifting", 5001, "باربرداری" },
                    { 5211, null, 1, "#28a745", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Low", 5201, "کم" },
                    { 5212, null, 2, "#ffc107", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Medium", 5201, "متوسط" },
                    { 5213, null, 3, "#fd7e14", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "High", 5201, "بالا" },
                    { 5214, null, 4, "#dc3545", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Critical", 5201, "بحرانی" },
                    { 5311, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Electrical", 5301, "ایزوله الکتریکی" },
                    { 5312, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Mechanical", 5301, "ایزوله مکانیکی" },
                    { 5313, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Process", 5301, "ایزوله فرآیندی" },
                    { 5411, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Requested", 5401, "درخواست‌شده" },
                    { 5412, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Applied", 5401, "اعمال‌شده" },
                    { 5413, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Verified", 5401, "تأییدشده" },
                    { 5414, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Removed", 5401, "رفع‌شده" },
                    { 5511, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "O2", 5501, "اکسیژن" },
                    { 5512, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "LEL", 5501, "حد پایین انفجار" },
                    { 5513, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "H2S", 5501, "سولفید هیدروژن" },
                    { 5514, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "CO", 5501, "مونوکسید کربن" },
                    { 5611, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "PM", 5601, "نگهداری پیشگیرانه" },
                    { 5612, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "CBM", 5601, "نگهداری مبتنی بر وضعیت" },
                    { 5613, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Inspection", 5601, "بازرسی" },
                    { 5614, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Overhaul", 5601, "اورهال" },
                    { 5615, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "Calibration", 5601, "کالیبراسیون" },
                    { 5616, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "Predictive", 5601, "پیشگویانه" },
                    { 5711, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Time", 5701, "زمانی" },
                    { 5712, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "OperatingHours", 5701, "ساعت کارکرد" },
                    { 5713, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Cycles", 5701, "تعداد سیکل" },
                    { 5714, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Condition", 5701, "شرطی" },
                    { 5715, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "Event", 5701, "رویدادی" },
                    { 5811, null, 1, "#dc3545", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Critical", 5801, "بحرانی" },
                    { 5812, null, 2, "#fd7e14", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Important", 5801, "مهم" },
                    { 5813, null, 3, "#28a745", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Normal", 5801, "عادی" },
                    { 5814, null, 4, "#6c757d", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Low", 5801, "کم" },
                    { 5911, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "Operator", 5901, "اپراتور" },
                    { 5912, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "Technician", 5901, "تکنسین" },
                    { 5913, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Specialist", 5901, "متخصص" },
                    { 5914, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "OEM", 5901, "سازنده" },
                    { 5921, null, 1, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 1, null, true, false, true, null, null, null, null, "VisualInspection", 5920, "بازرسی بصری" },
                    { 5922, null, 2, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 2, null, true, false, true, null, null, null, null, "OilChange", 5920, "تعویض روغن" },
                    { 5923, null, 3, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 3, null, true, false, true, null, null, null, null, "Greasing", 5920, "روغن‌کاری" },
                    { 5924, null, 4, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 4, null, true, false, true, null, null, null, null, "Cleaning", 5920, "تمیزکاری" },
                    { 5925, null, 5, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 5, null, true, false, true, null, null, null, null, "FilterReplacement", 5920, "تعویض فیلتر" },
                    { 5926, null, 6, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 6, null, true, false, true, null, null, null, null, "BeltReplacement", 5920, "تعویض تسمه" },
                    { 5927, null, 7, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 7, null, true, false, true, null, null, null, null, "Calibration", 5920, "کالیبراسیون" },
                    { 5928, null, 8, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 8, null, true, false, true, null, null, null, null, "Alignment", 5920, "بالانس و تراز" },
                    { 5929, null, 9, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 9, null, true, false, true, null, null, null, null, "Tightening", 5920, "سفت‌کاری" },
                    { 5930, null, 10, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 10, null, true, false, true, null, null, null, null, "LeakTest", 5920, "تست نشتی" },
                    { 5931, null, 11, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 11, null, true, false, true, null, null, null, null, "Sampling", 5920, "نمونه‌برداری" },
                    { 5932, null, 12, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, null, 12, null, true, false, true, null, null, null, null, "Overhaul", 5920, "اورهال" }
                });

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
                name: "IX_Assets_ConditionId",
                table: "Assets",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_CurrentHolderId",
                table: "Assets",
                column: "CurrentHolderId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_LocationId",
                table: "Assets",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_RFID",
                table: "Assets",
                column: "RFID");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_SerialNumber",
                table: "Assets",
                column: "SerialNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_StatusId",
                table: "Assets",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_AssetId",
                table: "AssetTaggings",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_LocationId",
                table: "AssetTaggings",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_StatusId",
                table: "AssetTaggings",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_TaggedById",
                table: "AssetTaggings",
                column: "TaggedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_TagTypeId",
                table: "AssetTaggings",
                column: "TagTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_TagValue",
                table: "AssetTaggings",
                column: "TagValue");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTaggings_VerifiedById",
                table: "AssetTaggings",
                column: "VerifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_CheckInConditionId",
                table: "AssetTransactions",
                column: "CheckInConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_CheckOutConditionId",
                table: "AssetTransactions",
                column: "CheckOutConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_IssuedById",
                table: "AssetTransactions",
                column: "IssuedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_MemberId",
                table: "AssetTransactions",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_PhysicalAssetId",
                table: "AssetTransactions",
                column: "PhysicalAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_ReceivedById",
                table: "AssetTransactions",
                column: "ReceivedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_StatusId",
                table: "AssetTransactions",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetTransactions_TransactionTypeId",
                table: "AssetTransactions",
                column: "TransactionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_AttachmentTypeId",
                table: "Attachments",
                column: "AttachmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_CatalogEntityId",
                table: "Attachments",
                column: "CatalogEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_CommentEntityId",
                table: "Attachments",
                column: "CommentEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_IsPrimary",
                table: "Attachments",
                column: "IsPrimary");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_OperationReportEntityId",
                table: "Attachments",
                column: "OperationReportEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_ReferenceId",
                table: "Attachments",
                column: "ReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_ReferenceTypeId",
                table: "Attachments",
                column: "ReferenceTypeId");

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
                name: "IX_Attributes_DataTypeId",
                table: "Attributes",
                column: "DataTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_CatalogItemId",
                table: "BorrowingPolicies",
                column: "CatalogItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_CategoryId",
                table: "BorrowingPolicies",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_MemberEntityId",
                table: "BorrowingPolicies",
                column: "MemberEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowingPolicies_MemberTypeId",
                table: "BorrowingPolicies",
                column: "MemberTypeId");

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
                name: "IX_CatalogCategories_Code",
                table: "CatalogCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CatalogCategories_ParentId",
                table: "CatalogCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_CategoryId",
                table: "Catalogs",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_CirculationModeId",
                table: "Catalogs",
                column: "CirculationModeId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_Code",
                table: "Catalogs",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_EntryTypeId",
                table: "Catalogs",
                column: "EntryTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_PrimaryWarehouseId",
                table: "Catalogs",
                column: "PrimaryWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_SubCategoryId",
                table: "Catalogs",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_IsInternal",
                table: "Comments",
                column: "IsInternal");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ReferenceTypeId",
                table: "Comments",
                column: "ReferenceTypeId");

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
                name: "IX_CostCenters_LocationEntityId",
                table: "CostCenters",
                column: "LocationEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_ManagerId",
                table: "CostCenters",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_ParentCostCenterId",
                table: "CostCenters",
                column: "ParentCostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_SubStoreWarehouseId",
                table: "CostCenters",
                column: "SubStoreWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_CostCenters_TypeId",
                table: "CostCenters",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentStatus_AssetId",
                table: "EquipmentStatus",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentStatus_EquipmentStatusId",
                table: "EquipmentStatus",
                column: "EquipmentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentStatus_OperationReportId",
                table: "EquipmentStatus",
                column: "OperationReportId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentStatus_OperationReportItemId",
                table: "EquipmentStatus",
                column: "OperationReportItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_FineTypeId",
                table: "Fines",
                column: "FineTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_MemberId",
                table: "Fines",
                column: "MemberId");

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
                name: "IX_FiscalYears_Year",
                table: "FiscalYears",
                column: "Year",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HSEAssessments_AssessmentMonth",
                table: "HSEAssessments",
                column: "AssessmentMonth");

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
                name: "IX_HSEClearances_ClearanceTypeId",
                table: "HSEClearances",
                column: "ClearanceTypeId");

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
                name: "IX_HSEClearances_StatusId",
                table: "HSEClearances",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_WorkOrderId",
                table: "HSEClearances",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_HSEClearances_WorkOrderId_StatusId",
                table: "HSEClearances",
                columns: new[] { "WorkOrderId", "StatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_HSERecords_ApprovedByManagerId",
                table: "HSERecords",
                column: "ApprovedByManagerId");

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
                name: "IX_InventoryBalances_LocationId",
                table: "InventoryBalances",
                column: "LocationId");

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
                name: "IX_IsolationCertificates_CertificateNumber",
                table: "IsolationCertificates",
                column: "CertificateNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_IsolationTypeId",
                table: "IsolationCertificates",
                column: "IsolationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_RequestedById",
                table: "IsolationCertificates",
                column: "RequestedById");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_StatusId",
                table: "IsolationCertificates",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_VerifiedById",
                table: "IsolationCertificates",
                column: "VerifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_WorkOrderId",
                table: "IsolationCertificates",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_IsolationCertificates_WorkOrderId_StatusId",
                table: "IsolationCertificates",
                columns: new[] { "WorkOrderId", "StatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_Locations_ParentId",
                table: "Locations",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Locations_TypeId",
                table: "Locations",
                column: "TypeId");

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
                name: "IX_MaintenanceActivities_ActivityTypeId",
                table: "MaintenanceActivities",
                column: "ActivityTypeId");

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
                name: "IX_MaintenanceActivities_CriticalityId",
                table: "MaintenanceActivities",
                column: "CriticalityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_ExecutionLevelId",
                table: "MaintenanceActivities",
                column: "ExecutionLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_IsActive",
                table: "MaintenanceActivities",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_MaintenanceScheduleId_IsActive",
                table: "MaintenanceActivities",
                columns: new[] { "MaintenanceScheduleId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_RequiredSkillLevelId",
                table: "MaintenanceActivities",
                column: "RequiredSkillLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_RiskLevelId",
                table: "MaintenanceActivities",
                column: "RiskLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_SourceActivityId",
                table: "MaintenanceActivities",
                column: "SourceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_TaskTypeId",
                table: "MaintenanceActivities",
                column: "TaskTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceActivities_TriggerTypeId",
                table: "MaintenanceActivities",
                column: "TriggerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistItems_MaintenanceActivityId",
                table: "MaintenanceChecklistItems",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistItems_SortOrder",
                table: "MaintenanceChecklistItems",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_CheckedById",
                table: "MaintenanceChecklistResults",
                column: "CheckedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_ChecklistItemId",
                table: "MaintenanceChecklistResults",
                column: "ChecklistItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_IsPassed",
                table: "MaintenanceChecklistResults",
                column: "IsPassed");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_WorkOrderId",
                table: "MaintenanceChecklistResults",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceChecklistResults_WorkOrderTaskId",
                table: "MaintenanceChecklistResults",
                column: "WorkOrderTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHSERequirements_CatalogId",
                table: "MaintenanceHSERequirements",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHSERequirements_CategoryId",
                table: "MaintenanceHSERequirements",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHSERequirements_HSEClearanceTypeId",
                table: "MaintenanceHSERequirements",
                column: "HSEClearanceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHSERequirements_MaintenanceActivityId",
                table: "MaintenanceHSERequirements",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHSERequirements_MaintenanceTypeId",
                table: "MaintenanceHSERequirements",
                column: "MaintenanceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHSERequirements_Priority",
                table: "MaintenanceHSERequirements",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePermitRequirements_MaintenanceActivityId",
                table: "MaintenancePermitRequirements",
                column: "MaintenanceActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenancePermitRequirements_PermitTypeId",
                table: "MaintenancePermitRequirements",
                column: "PermitTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceScheduleAssets_AssetId",
                table: "MaintenanceScheduleAssets",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceScheduleAssets_LastServiceDate",
                table: "MaintenanceScheduleAssets",
                column: "LastServiceDate");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceScheduleAssets_MaintenanceScheduleId_AssetId",
                table: "MaintenanceScheduleAssets",
                columns: new[] { "MaintenanceScheduleId", "AssetId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceScheduleAssets_NextServiceDate",
                table: "MaintenanceScheduleAssets",
                column: "NextServiceDate");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceSchedules_CatalogId",
                table: "MaintenanceSchedules",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceSchedules_CategoryId",
                table: "MaintenanceSchedules",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceSchedules_IsActive",
                table: "MaintenanceSchedules",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceSchedules_MaintenanceTypeId",
                table: "MaintenanceSchedules",
                column: "MaintenanceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceSchedules_Name",
                table: "MaintenanceSchedules",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceSchedules_ScheduleTypeId",
                table: "MaintenanceSchedules",
                column: "ScheduleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceSchedules_SourceScheduleId",
                table: "MaintenanceSchedules",
                column: "SourceScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitionItems_CatalogId",
                table: "MaterialRequisitionItems",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitionItems_MaterialRequisitionId",
                table: "MaterialRequisitionItems",
                column: "MaterialRequisitionId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_ApprovedById",
                table: "MaterialRequisitions",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_CostCenterId",
                table: "MaterialRequisitions",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequisitions_PriorityId",
                table: "MaterialRequisitions",
                column: "PriorityId");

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
                name: "IX_MaterialRequisitions_StatusId",
                table: "MaterialRequisitions",
                column: "StatusId");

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
                name: "IX_Members_MemberNumber",
                table: "Members",
                column: "MemberNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_MemberTypeId",
                table: "Members",
                column: "MemberTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_NotificationPreferencesId",
                table: "Members",
                column: "NotificationPreferencesId");

            migrationBuilder.CreateIndex(
                name: "IX_Members_PeopleId",
                table: "Members",
                column: "PeopleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_StatusId",
                table: "Members",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2AuthorizationCodes_Code",
                table: "OAuth2AuthorizationCodes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2Clients_ClientId",
                table: "OAuth2Clients",
                column: "ClientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OAuth2RefreshTokens_TokenHash",
                table: "OAuth2RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_AllowedStatusId",
                table: "OperationReportAttributes",
                column: "AllowedStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_AssetId",
                table: "OperationReportAttributes",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_RequirementTypeId",
                table: "OperationReportAttributes",
                column: "RequirementTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_UnitNumber",
                table: "OperationReportAttributes",
                column: "UnitNumber");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportAttributes_VisitTypeId",
                table: "OperationReportAttributes",
                column: "VisitTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportItems_FuelTypeId",
                table: "OperationReportItems",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportItems_OperationReportId",
                table: "OperationReportItems",
                column: "OperationReportId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReportItems_UnitNumber",
                table: "OperationReportItems",
                column: "UnitNumber");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_ApprovedById",
                table: "OperationReports",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_IsApproved",
                table: "OperationReports",
                column: "IsApproved");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_ReportDate",
                table: "OperationReports",
                column: "ReportDate");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_ShiftEngineerId",
                table: "OperationReports",
                column: "ShiftEngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_ShiftId",
                table: "OperationReports",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationReports_ShiftTypeId",
                table: "OperationReports",
                column: "ShiftTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationVisits_OperationReportId",
                table: "OperationVisits",
                column: "OperationReportId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationVisits_OperationReportItemId",
                table: "OperationVisits",
                column: "OperationReportItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationVisits_VisitTypeId",
                table: "OperationVisits",
                column: "VisitTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_CountNumber",
                table: "PhysicalInventories",
                column: "CountNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_CountTypeId",
                table: "PhysicalInventories",
                column: "CountTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_FiscalYearId",
                table: "PhysicalInventories",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_LocationId",
                table: "PhysicalInventories",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_StatusId",
                table: "PhysicalInventories",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventories_WarehouseId",
                table: "PhysicalInventories",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_CatalogId",
                table: "PhysicalInventoryItems",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_InventoryBalanceId",
                table: "PhysicalInventoryItems",
                column: "InventoryBalanceId");

            migrationBuilder.CreateIndex(
                name: "IX_PhysicalInventoryItems_ItemConditionId",
                table: "PhysicalInventoryItems",
                column: "ItemConditionId");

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
                name: "IX_PhysicalInventoryItems_VarianceResolutionId",
                table: "PhysicalInventoryItems",
                column: "VarianceResolutionId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseMaterialRequisitions_MaterialRequisitionId",
                table: "PurchaseMaterialRequisitions",
                column: "MaterialRequisitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseMaterialRequisitions_PurchaseRequisitionId",
                table: "PurchaseMaterialRequisitions",
                column: "PurchaseRequisitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitionItems_CatalogId",
                table: "PurchaseRequisitionItems",
                column: "CatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitionItems_PurchaseRequisitionId",
                table: "PurchaseRequisitionItems",
                column: "PurchaseRequisitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_ApprovedById",
                table: "PurchaseRequisitions",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_PriorityId",
                table: "PurchaseRequisitions",
                column: "PriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_PurchaseRequisitionNumber",
                table: "PurchaseRequisitions",
                column: "PurchaseRequisitionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_PurposeId",
                table: "PurchaseRequisitions",
                column: "PurposeId");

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
                name: "IX_PurchaseRequisitions_StatusId",
                table: "PurchaseRequisitions",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequisitions_WarehouseId",
                table: "PurchaseRequisitions",
                column: "WarehouseId");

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
                name: "IX_Reservations_MemberId",
                table: "Reservations",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_NotificationMethodId",
                table: "Reservations",
                column: "NotificationMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_PhysicalAssetId",
                table: "Reservations",
                column: "PhysicalAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_StatusId",
                table: "Reservations",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Roles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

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
                name: "IX_StockDocuments_DocumentNumber",
                table: "StockDocuments",
                column: "DocumentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_DocumentTypeId",
                table: "StockDocuments",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_FiscalYearId",
                table: "StockDocuments",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_StatusId",
                table: "StockDocuments",
                column: "StatusId");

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
                name: "IX_SystemClaims_Name",
                table: "SystemClaims",
                column: "Name",
                unique: true);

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
                name: "IX_Tickets_CategoryId",
                table: "Tickets",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CreatedById",
                table: "Tickets",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_PriorityId",
                table: "Tickets",
                column: "PriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_StatusId",
                table: "Tickets",
                column: "StatusId");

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
                name: "IX_UserSystemClaims_SystemClaimId",
                table: "UserSystemClaims",
                column: "SystemClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSystemClaims_UserId",
                table: "UserSystemClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSystemClaims_UserId_SystemClaimId",
                table: "UserSystemClaims",
                columns: new[] { "UserId", "SystemClaimId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Code",
                table: "Warehouses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_ParentWarehouseId",
                table: "Warehouses",
                column: "ParentWarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_WarehouseTypeId",
                table: "Warehouses",
                column: "WarehouseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowActions_ActionById",
                table: "WorkflowActions",
                column: "ActionById");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowActions_ActionTypeId",
                table: "WorkflowActions",
                column: "ActionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowActions_WorkflowTaskId",
                table: "WorkflowActions",
                column: "WorkflowTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowDefinitions_DocumentTypeId",
                table: "WorkflowDefinitions",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowDefinitions_IsActive",
                table: "WorkflowDefinitions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowDefinitions_Name",
                table: "WorkflowDefinitions",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_DocumentId",
                table: "WorkflowInstances",
                column: "DocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_DocumentTypeId",
                table: "WorkflowInstances",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_ParentWorkflowInstanceId",
                table: "WorkflowInstances",
                column: "ParentWorkflowInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_StatusId",
                table: "WorkflowInstances",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInstances_WorkflowDefinitionId",
                table: "WorkflowInstances",
                column: "WorkflowDefinitionId");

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
                name: "IX_WorkflowTasks_ActionTypeId",
                table: "WorkflowTasks",
                column: "ActionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_AssignedToId",
                table: "WorkflowTasks",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_ParentTaskId",
                table: "WorkflowTasks",
                column: "ParentTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_RequiredRoleId",
                table: "WorkflowTasks",
                column: "RequiredRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_StatusId",
                table: "WorkflowTasks",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_WorkflowInstanceId",
                table: "WorkflowTasks",
                column: "WorkflowInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTasks_WorkflowStepId",
                table: "WorkflowTasks",
                column: "WorkflowStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_FromStepId",
                table: "WorkflowTransitions",
                column: "FromStepId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_Priority",
                table: "WorkflowTransitions",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTransitions_ToStepId",
                table: "WorkflowTransitions",
                column: "ToStepId");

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
                name: "IX_WorkOrders_ConditionAfterId",
                table: "WorkOrders",
                column: "ConditionAfterId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_ConditionBeforeId",
                table: "WorkOrders",
                column: "ConditionBeforeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_MaintenanceScheduleId",
                table: "WorkOrders",
                column: "MaintenanceScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_MaintenanceTypeId",
                table: "WorkOrders",
                column: "MaintenanceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_PriorityId",
                table: "WorkOrders",
                column: "PriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_StatusId",
                table: "WorkOrders",
                column: "StatusId");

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
                name: "IX_WorkOrders_WorkOrderReasonId",
                table: "WorkOrders",
                column: "WorkOrderReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_AssignedToId",
                table: "WorkOrderTasks",
                column: "AssignedToId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_StatusId",
                table: "WorkOrderTasks",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrderTasks_WorkOrderId",
                table: "WorkOrderTasks",
                column: "WorkOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AssetAttributes");

            migrationBuilder.DropTable(
                name: "AssetTaggings");

            migrationBuilder.DropTable(
                name: "Attachments");

            migrationBuilder.DropTable(
                name: "BorrowingPolicies");

            migrationBuilder.DropTable(
                name: "CatalogAttributeValues");

            migrationBuilder.DropTable(
                name: "EquipmentStatus");

            migrationBuilder.DropTable(
                name: "Fines");

            migrationBuilder.DropTable(
                name: "HSEAssessments");

            migrationBuilder.DropTable(
                name: "HSEClearances");

            migrationBuilder.DropTable(
                name: "HSERecords");

            migrationBuilder.DropTable(
                name: "MaintenanceChecklistResults");

            migrationBuilder.DropTable(
                name: "MaintenanceHSERequirements");

            migrationBuilder.DropTable(
                name: "MaintenanceScheduleAssets");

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
                name: "OperationReportAttributes");

            migrationBuilder.DropTable(
                name: "OperationVisits");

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
                name: "UserSystemClaims");

            migrationBuilder.DropTable(
                name: "WorkflowActions");

            migrationBuilder.DropTable(
                name: "WorkflowTransitions");

            migrationBuilder.DropTable(
                name: "WorkOrderParts");

            migrationBuilder.DropTable(
                name: "WorkOrderPersonnel");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Attributes");

            migrationBuilder.DropTable(
                name: "IsolationCertificates");

            migrationBuilder.DropTable(
                name: "MaintenancePermitRequirements");

            migrationBuilder.DropTable(
                name: "MaintenanceChecklistItems");

            migrationBuilder.DropTable(
                name: "OperationReportItems");

            migrationBuilder.DropTable(
                name: "PhysicalInventories");

            migrationBuilder.DropTable(
                name: "MaterialRequisitions");

            migrationBuilder.DropTable(
                name: "PurchaseRequisitions");

            migrationBuilder.DropTable(
                name: "AssetTransactions");

            migrationBuilder.DropTable(
                name: "InventoryBalances");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "SystemClaims");

            migrationBuilder.DropTable(
                name: "WorkflowTasks");

            migrationBuilder.DropTable(
                name: "MaintenanceActivities");

            migrationBuilder.DropTable(
                name: "OperationReports");

            migrationBuilder.DropTable(
                name: "StockDocuments");

            migrationBuilder.DropTable(
                name: "WorkflowSteps");

            migrationBuilder.DropTable(
                name: "CostCenters");

            migrationBuilder.DropTable(
                name: "FiscalYears");

            migrationBuilder.DropTable(
                name: "WorkOrderTasks");

            migrationBuilder.DropTable(
                name: "WorkOrders");

            migrationBuilder.DropTable(
                name: "MaintenanceSchedules");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "WorkflowInstances");

            migrationBuilder.DropTable(
                name: "Catalogs");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "WorkflowDefinitions");

            migrationBuilder.DropTable(
                name: "CatalogCategories");

            migrationBuilder.DropTable(
                name: "People");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropTable(
                name: "SystemEnums");
        }
    }
}
