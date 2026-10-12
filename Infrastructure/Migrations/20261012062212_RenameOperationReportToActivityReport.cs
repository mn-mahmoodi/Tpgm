using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <summary>
    /// تغییر نام جداول، ستون‌ها، ایندکس‌ها و کلیدهای خارجی مربوط به OperationReport به ActivityReport
    /// (فقط تغییر نام — بدون تغییر ساختار یا از دست رفتن داده)
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261012062212_RenameOperationReportToActivityReport")]
    public partial class RenameOperationReportToActivityReport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ===== 1) ستون‌ها (با نام فعلی جدول) =====
            string[,] columns =
            {
                { "AssetStatuses", "OperationReportId", "ActivityReportId" },
                { "AssetStatuses", "OperationReportItemId", "ActivityReportItemId" },
                { "Attachments", "OperationReportEntityId", "ActivityReportEntityId" },
                { "MaintenanceActivityResults", "OperationReportEntityId", "ActivityReportEntityId" },
                { "MaintenanceActivityResults", "OperationReportItemEntityId", "ActivityReportItemEntityId" },
                { "OperationReportAttributeValues", "OperationReportId", "ActivityReportId" },
                { "OperationReportAttributeValues", "OperationReportItemId", "ActivityReportItemId" },
                { "OperationReportItems", "OperationReportId", "ActivityReportId" }
            };
            for (int i = 0; i < columns.GetLength(0); i++)
            {
                migrationBuilder.Sql($"EXEC sp_rename N'{columns[i, 0]}.{columns[i, 1]}', N'{columns[i, 2]}', N'COLUMN';");
            }

            // ===== 2) جدول‌ها =====
            string[,] tables =
            {
                { "OperationReports", "ActivityReports" },
                { "OperationReportItems", "ActivityReportItems" },
                { "OperationReportAttributes", "ActivityReportAttributes" },
                { "OperationReportAttributeValues", "ActivityReportAttributeValues" },
                { "OperationReportAttributeAssignments", "ActivityReportAttributeAssignments" },
                { "OperationReportTypes", "ActivityReportTypes" }
            };
            for (int i = 0; i < tables.GetLength(0); i++)
            {
                migrationBuilder.Sql($"EXEC sp_rename N'{tables[i, 0]}', N'{tables[i, 1]}';");
            }

            // ===== 3) ایندکس‌ها و PK ها =====
            string[,] indexes =
            {
                { "ActivityReports", "PK_OperationReports", "PK_ActivityReports" },
                { "ActivityReports", "IX_OperationReports_ApprovedById", "IX_ActivityReports_ApprovedById" },
                { "ActivityReports", "IX_OperationReports_DepartmentId", "IX_ActivityReports_DepartmentId" },
                { "ActivityReports", "IX_OperationReports_IsApproved", "IX_ActivityReports_IsApproved" },
                { "ActivityReports", "IX_OperationReports_ReportDate", "IX_ActivityReports_ReportDate" },
                { "ActivityReports", "IX_OperationReports_ReportTypeId", "IX_ActivityReports_ReportTypeId" },
                { "ActivityReports", "IX_OperationReports_ShiftEngineerId", "IX_ActivityReports_ShiftEngineerId" },
                { "ActivityReports", "IX_OperationReports_ShiftId", "IX_ActivityReports_ShiftId" },
                { "ActivityReports", "IX_OperationReports_ShiftTypeId", "IX_ActivityReports_ShiftTypeId" },
                { "ActivityReportItems", "PK_OperationReportItems", "PK_ActivityReportItems" },
                { "ActivityReportItems", "IX_OperationReportItems_DepartmentId", "IX_ActivityReportItems_DepartmentId" },
                { "ActivityReportItems", "IX_OperationReportItems_UnitNumber", "IX_ActivityReportItems_UnitNumber" },
                { "ActivityReportAttributes", "PK_OperationReportAttributes", "PK_ActivityReportAttributes" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_AllowedStatusId", "IX_ActivityReportAttributes_AllowedStatusId" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_AssetId", "IX_ActivityReportAttributes_AssetId" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_AttributeKey", "IX_ActivityReportAttributes_AttributeKey" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_DepartmentId", "IX_ActivityReportAttributes_DepartmentId" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_FieldTypeId", "IX_ActivityReportAttributes_FieldTypeId" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_MaintenanceActivityId", "IX_ActivityReportAttributes_MaintenanceActivityId" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_RequirementTypeId", "IX_ActivityReportAttributes_RequirementTypeId" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_UnitNumber", "IX_ActivityReportAttributes_UnitNumber" },
                { "ActivityReportAttributes", "IX_OperationReportAttributes_VisitTypeId", "IX_ActivityReportAttributes_VisitTypeId" },
                { "ActivityReportAttributeValues", "PK_OperationReportAttributeValues", "PK_ActivityReportAttributeValues" },
                { "ActivityReportAttributeValues", "IX_OperationReportAttributeValues_AttributeId", "IX_ActivityReportAttributeValues_AttributeId" },
                { "ActivityReportAttributeValues", "IX_OperationReportAttributeValues_OperationReportId_AttributeId", "IX_ActivityReportAttributeValues_ActivityReportId_AttributeId" },
                { "ActivityReportAttributeValues", "IX_OperationReportAttributeValues_OperationReportItemId_AttributeId", "IX_ActivityReportAttributeValues_ActivityReportItemId_AttributeId" },
                { "ActivityReportAttributeAssignments", "PK_OperationReportAttributeAssignments", "PK_ActivityReportAttributeAssignments" },
                { "ActivityReportAttributeAssignments", "IX_OperationReportAttributeAssignments_AttributeId", "IX_ActivityReportAttributeAssignments_AttributeId" },
                { "ActivityReportAttributeAssignments", "IX_OperationReportAttributeAssignments_AttributeId_ReportTypeId_ScopeId", "IX_ActivityReportAttributeAssignments_AttributeId_ReportTypeId_ScopeId" },
                { "ActivityReportAttributeAssignments", "IX_OperationReportAttributeAssignments_ReportTypeId", "IX_ActivityReportAttributeAssignments_ReportTypeId" },
                { "ActivityReportAttributeAssignments", "IX_OperationReportAttributeAssignments_ScopeId", "IX_ActivityReportAttributeAssignments_ScopeId" },
                { "ActivityReportTypes", "PK_OperationReportTypes", "PK_ActivityReportTypes" },
                { "ActivityReportTypes", "IX_OperationReportTypes_DepartmentId", "IX_ActivityReportTypes_DepartmentId" },
                { "ActivityReportTypes", "IX_OperationReportTypes_PermissionId", "IX_ActivityReportTypes_PermissionId" },
                { "ActivityReportTypes", "IX_OperationReportTypes_TypeKey", "IX_ActivityReportTypes_TypeKey" },
                { "AssetStatuses", "IX_AssetStatuses_OperationReportId", "IX_AssetStatuses_ActivityReportId" },
                { "AssetStatuses", "IX_AssetStatuses_OperationReportItemId", "IX_AssetStatuses_ActivityReportItemId" },
                { "Attachments", "IX_Attachments_OperationReportEntityId", "IX_Attachments_ActivityReportEntityId" },
                { "MaintenanceActivityResults", "IX_MaintenanceActivityResults_OperationReportEntityId", "IX_MaintenanceActivityResults_ActivityReportEntityId" },
                { "MaintenanceActivityResults", "IX_MaintenanceActivityResults_OperationReportItemEntityId", "IX_MaintenanceActivityResults_ActivityReportItemEntityId" }
            };
            for (int i = 0; i < indexes.GetLength(0); i++)
            {
                migrationBuilder.Sql($"EXEC sp_rename N'{indexes[i, 0]}.{indexes[i, 1]}', N'{indexes[i, 2]}', N'INDEX';");
            }

            // ===== 4) کلیدهای خارجی =====
            string[,] foreignKeys =
            {
                { "FK_AssetStatuses_OperationReportAttributes_AttributeId", "FK_AssetStatuses_ActivityReportAttributes_AttributeId" },
                { "FK_AssetStatuses_OperationReportItems_OperationReportItemId", "FK_AssetStatuses_ActivityReportItems_ActivityReportItemId" },
                { "FK_AssetStatuses_OperationReports_OperationReportId", "FK_AssetStatuses_ActivityReports_ActivityReportId" },
                { "FK_Attachments_OperationReports_OperationReportEntityId", "FK_Attachments_ActivityReports_ActivityReportEntityId" },
                { "FK_MaintenanceActivityResults_OperationReportAttributes_AttributeId", "FK_MaintenanceActivityResults_ActivityReportAttributes_AttributeId" },
                { "FK_MaintenanceActivityResults_OperationReportItems_OperationReportItemEntityId", "FK_MaintenanceActivityResults_ActivityReportItems_ActivityReportItemEntityId" },
                { "FK_MaintenanceActivityResults_OperationReports_OperationReportEntityId", "FK_MaintenanceActivityResults_ActivityReports_ActivityReportEntityId" },
                { "FK_OperationReportAttributeAssignments_OperationReportAttributes_AttributeId", "FK_ActivityReportAttributeAssignments_ActivityReportAttributes_AttributeId" },
                { "FK_OperationReportAttributeAssignments_OperationReportTypes_ReportTypeId", "FK_ActivityReportAttributeAssignments_ActivityReportTypes_ReportTypeId" },
                { "FK_OperationReportAttributeAssignments_SystemEnums_ScopeId", "FK_ActivityReportAttributeAssignments_SystemEnums_ScopeId" },
                { "FK_OperationReportAttributes_Assets_AssetId", "FK_ActivityReportAttributes_Assets_AssetId" },
                { "FK_OperationReportAttributes_MaintenanceActivities_MaintenanceActivityId", "FK_ActivityReportAttributes_MaintenanceActivities_MaintenanceActivityId" },
                { "FK_OperationReportAttributes_SystemEnums_AllowedStatusId", "FK_ActivityReportAttributes_SystemEnums_AllowedStatusId" },
                { "FK_OperationReportAttributes_SystemEnums_DepartmentId", "FK_ActivityReportAttributes_SystemEnums_DepartmentId" },
                { "FK_OperationReportAttributes_SystemEnums_FieldTypeId", "FK_ActivityReportAttributes_SystemEnums_FieldTypeId" },
                { "FK_OperationReportAttributes_SystemEnums_RequirementTypeId", "FK_ActivityReportAttributes_SystemEnums_RequirementTypeId" },
                { "FK_OperationReportAttributes_SystemEnums_VisitTypeId", "FK_ActivityReportAttributes_SystemEnums_VisitTypeId" },
                { "FK_OperationReportAttributeValues_OperationReportAttributes_AttributeId", "FK_ActivityReportAttributeValues_ActivityReportAttributes_AttributeId" },
                { "FK_OperationReportAttributeValues_OperationReportItems_OperationReportItemId", "FK_ActivityReportAttributeValues_ActivityReportItems_ActivityReportItemId" },
                { "FK_OperationReportAttributeValues_OperationReports_OperationReportId", "FK_ActivityReportAttributeValues_ActivityReports_ActivityReportId" },
                { "FK_OperationReportItems_SystemEnums_DepartmentId", "FK_ActivityReportItems_SystemEnums_DepartmentId" },
                { "FK_OperationReports_OperationReportTypes_ReportTypeId", "FK_ActivityReports_ActivityReportTypes_ReportTypeId" },
                { "FK_OperationReports_SystemEnums_DepartmentId", "FK_ActivityReports_SystemEnums_DepartmentId" },
                { "FK_OperationReports_SystemEnums_ShiftId", "FK_ActivityReports_SystemEnums_ShiftId" },
                { "FK_OperationReports_SystemEnums_ShiftTypeId", "FK_ActivityReports_SystemEnums_ShiftTypeId" },
                { "FK_OperationReports_Users_ApprovedById", "FK_ActivityReports_Users_ApprovedById" },
                { "FK_OperationReports_Users_ShiftEngineerId", "FK_ActivityReports_Users_ShiftEngineerId" },
                { "FK_OperationReportTypes_SystemClaims_PermissionId", "FK_ActivityReportTypes_SystemClaims_PermissionId" },
                { "FK_OperationReportTypes_SystemEnums_DepartmentId", "FK_ActivityReportTypes_SystemEnums_DepartmentId" }
            };
            for (int i = 0; i < foreignKeys.GetLength(0); i++)
            {
                migrationBuilder.Sql($"EXEC sp_rename N'{foreignKeys[i, 0]}', N'{foreignKeys[i, 1]}', N'OBJECT';");
            }
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ===== 4) FK ها (بازگردانی) =====
            string[,] foreignKeys =
            {
                { "FK_AssetStatuses_ActivityReportAttributes_AttributeId", "FK_AssetStatuses_OperationReportAttributes_AttributeId" },
                { "FK_AssetStatuses_ActivityReportItems_ActivityReportItemId", "FK_AssetStatuses_OperationReportItems_OperationReportItemId" },
                { "FK_AssetStatuses_ActivityReports_ActivityReportId", "FK_AssetStatuses_OperationReports_OperationReportId" },
                { "FK_Attachments_ActivityReports_ActivityReportEntityId", "FK_Attachments_OperationReports_OperationReportEntityId" },
                { "FK_MaintenanceActivityResults_ActivityReportAttributes_AttributeId", "FK_MaintenanceActivityResults_OperationReportAttributes_AttributeId" },
                { "FK_MaintenanceActivityResults_ActivityReportItems_ActivityReportItemEntityId", "FK_MaintenanceActivityResults_OperationReportItems_OperationReportItemEntityId" },
                { "FK_MaintenanceActivityResults_ActivityReports_ActivityReportEntityId", "FK_MaintenanceActivityResults_OperationReports_OperationReportEntityId" },
                { "FK_ActivityReportAttributeAssignments_ActivityReportAttributes_AttributeId", "FK_OperationReportAttributeAssignments_OperationReportAttributes_AttributeId" },
                { "FK_ActivityReportAttributeAssignments_ActivityReportTypes_ReportTypeId", "FK_OperationReportAttributeAssignments_OperationReportTypes_ReportTypeId" },
                { "FK_ActivityReportAttributeAssignments_SystemEnums_ScopeId", "FK_OperationReportAttributeAssignments_SystemEnums_ScopeId" },
                { "FK_ActivityReportAttributes_Assets_AssetId", "FK_OperationReportAttributes_Assets_AssetId" },
                { "FK_ActivityReportAttributes_MaintenanceActivities_MaintenanceActivityId", "FK_OperationReportAttributes_MaintenanceActivities_MaintenanceActivityId" },
                { "FK_ActivityReportAttributes_SystemEnums_AllowedStatusId", "FK_OperationReportAttributes_SystemEnums_AllowedStatusId" },
                { "FK_ActivityReportAttributes_SystemEnums_DepartmentId", "FK_OperationReportAttributes_SystemEnums_DepartmentId" },
                { "FK_ActivityReportAttributes_SystemEnums_FieldTypeId", "FK_OperationReportAttributes_SystemEnums_FieldTypeId" },
                { "FK_ActivityReportAttributes_SystemEnums_RequirementTypeId", "FK_OperationReportAttributes_SystemEnums_RequirementTypeId" },
                { "FK_ActivityReportAttributes_SystemEnums_VisitTypeId", "FK_OperationReportAttributes_SystemEnums_VisitTypeId" },
                { "FK_ActivityReportAttributeValues_ActivityReportAttributes_AttributeId", "FK_OperationReportAttributeValues_OperationReportAttributes_AttributeId" },
                { "FK_ActivityReportAttributeValues_ActivityReportItems_ActivityReportItemId", "FK_OperationReportAttributeValues_OperationReportItems_OperationReportItemId" },
                { "FK_ActivityReportAttributeValues_ActivityReports_ActivityReportId", "FK_OperationReportAttributeValues_OperationReports_OperationReportId" },
                { "FK_ActivityReportItems_SystemEnums_DepartmentId", "FK_OperationReportItems_SystemEnums_DepartmentId" },
                { "FK_ActivityReports_ActivityReportTypes_ReportTypeId", "FK_OperationReports_OperationReportTypes_ReportTypeId" },
                { "FK_ActivityReports_SystemEnums_DepartmentId", "FK_OperationReports_SystemEnums_DepartmentId" },
                { "FK_ActivityReports_SystemEnums_ShiftId", "FK_OperationReports_SystemEnums_ShiftId" },
                { "FK_ActivityReports_SystemEnums_ShiftTypeId", "FK_OperationReports_SystemEnums_ShiftTypeId" },
                { "FK_ActivityReports_Users_ApprovedById", "FK_OperationReports_Users_ApprovedById" },
                { "FK_ActivityReports_Users_ShiftEngineerId", "FK_OperationReports_Users_ShiftEngineerId" },
                { "FK_ActivityReportTypes_SystemClaims_PermissionId", "FK_OperationReportTypes_SystemClaims_PermissionId" },
                { "FK_ActivityReportTypes_SystemEnums_DepartmentId", "FK_OperationReportTypes_SystemEnums_DepartmentId" }
            };
            for (int i = 0; i < foreignKeys.GetLength(0); i++)
            {
                migrationBuilder.Sql($"EXEC sp_rename N'{foreignKeys[i, 0]}', N'{foreignKeys[i, 1]}', N'OBJECT';");
            }

            // ===== 3) ایندکس‌ها (بازگردانی) =====
            string[,] indexes =
            {
                { "ActivityReports", "PK_ActivityReports", "PK_OperationReports" },
                { "ActivityReports", "IX_ActivityReports_ApprovedById", "IX_OperationReports_ApprovedById" },
                { "ActivityReports", "IX_ActivityReports_DepartmentId", "IX_OperationReports_DepartmentId" },
                { "ActivityReports", "IX_ActivityReports_IsApproved", "IX_OperationReports_IsApproved" },
                { "ActivityReports", "IX_ActivityReports_ReportDate", "IX_OperationReports_ReportDate" },
                { "ActivityReports", "IX_ActivityReports_ReportTypeId", "IX_OperationReports_ReportTypeId" },
                { "ActivityReports", "IX_ActivityReports_ShiftEngineerId", "IX_OperationReports_ShiftEngineerId" },
                { "ActivityReports", "IX_ActivityReports_ShiftId", "IX_OperationReports_ShiftId" },
                { "ActivityReports", "IX_ActivityReports_ShiftTypeId", "IX_OperationReports_ShiftTypeId" },
                { "ActivityReportItems", "PK_ActivityReportItems", "PK_OperationReportItems" },
                { "ActivityReportItems", "IX_ActivityReportItems_DepartmentId", "IX_OperationReportItems_DepartmentId" },
                { "ActivityReportItems", "IX_ActivityReportItems_UnitNumber", "IX_OperationReportItems_UnitNumber" },
                { "ActivityReportAttributes", "PK_ActivityReportAttributes", "PK_OperationReportAttributes" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_AllowedStatusId", "IX_OperationReportAttributes_AllowedStatusId" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_AssetId", "IX_OperationReportAttributes_AssetId" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_AttributeKey", "IX_OperationReportAttributes_AttributeKey" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_DepartmentId", "IX_OperationReportAttributes_DepartmentId" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_FieldTypeId", "IX_OperationReportAttributes_FieldTypeId" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_MaintenanceActivityId", "IX_OperationReportAttributes_MaintenanceActivityId" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_RequirementTypeId", "IX_OperationReportAttributes_RequirementTypeId" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_UnitNumber", "IX_OperationReportAttributes_UnitNumber" },
                { "ActivityReportAttributes", "IX_ActivityReportAttributes_VisitTypeId", "IX_OperationReportAttributes_VisitTypeId" },
                { "ActivityReportAttributeValues", "PK_ActivityReportAttributeValues", "PK_OperationReportAttributeValues" },
                { "ActivityReportAttributeValues", "IX_ActivityReportAttributeValues_AttributeId", "IX_OperationReportAttributeValues_AttributeId" },
                { "ActivityReportAttributeValues", "IX_ActivityReportAttributeValues_ActivityReportId_AttributeId", "IX_OperationReportAttributeValues_OperationReportId_AttributeId" },
                { "ActivityReportAttributeValues", "IX_ActivityReportAttributeValues_ActivityReportItemId_AttributeId", "IX_OperationReportAttributeValues_OperationReportItemId_AttributeId" },
                { "ActivityReportAttributeAssignments", "PK_ActivityReportAttributeAssignments", "PK_OperationReportAttributeAssignments" },
                { "ActivityReportAttributeAssignments", "IX_ActivityReportAttributeAssignments_AttributeId", "IX_OperationReportAttributeAssignments_AttributeId" },
                { "ActivityReportAttributeAssignments", "IX_ActivityReportAttributeAssignments_AttributeId_ReportTypeId_ScopeId", "IX_OperationReportAttributeAssignments_AttributeId_ReportTypeId_ScopeId" },
                { "ActivityReportAttributeAssignments", "IX_ActivityReportAttributeAssignments_ReportTypeId", "IX_OperationReportAttributeAssignments_ReportTypeId" },
                { "ActivityReportAttributeAssignments", "IX_ActivityReportAttributeAssignments_ScopeId", "IX_OperationReportAttributeAssignments_ScopeId" },
                { "ActivityReportTypes", "PK_ActivityReportTypes", "PK_OperationReportTypes" },
                { "ActivityReportTypes", "IX_ActivityReportTypes_DepartmentId", "IX_OperationReportTypes_DepartmentId" },
                { "ActivityReportTypes", "IX_ActivityReportTypes_PermissionId", "IX_OperationReportTypes_PermissionId" },
                { "ActivityReportTypes", "IX_ActivityReportTypes_TypeKey", "IX_OperationReportTypes_TypeKey" },
                { "AssetStatuses", "IX_AssetStatuses_ActivityReportId", "IX_AssetStatuses_OperationReportId" },
                { "AssetStatuses", "IX_AssetStatuses_ActivityReportItemId", "IX_AssetStatuses_OperationReportItemId" },
                { "Attachments", "IX_Attachments_ActivityReportEntityId", "IX_Attachments_OperationReportEntityId" },
                { "MaintenanceActivityResults", "IX_MaintenanceActivityResults_ActivityReportEntityId", "IX_MaintenanceActivityResults_OperationReportEntityId" },
                { "MaintenanceActivityResults", "IX_MaintenanceActivityResults_ActivityReportItemEntityId", "IX_MaintenanceActivityResults_OperationReportItemEntityId" }
            };
            for (int i = 0; i < indexes.GetLength(0); i++)
            {
                migrationBuilder.Sql($"EXEC sp_rename N'{indexes[i, 0]}.{indexes[i, 1]}', N'{indexes[i, 2]}', N'INDEX';");
            }

            // ===== 2) جدول‌ها (بازگردانی) =====
            string[,] tables =
            {
                { "ActivityReports", "OperationReports" },
                { "ActivityReportItems", "OperationReportItems" },
                { "ActivityReportAttributes", "OperationReportAttributes" },
                { "ActivityReportAttributeValues", "OperationReportAttributeValues" },
                { "ActivityReportAttributeAssignments", "OperationReportAttributeAssignments" },
                { "ActivityReportTypes", "OperationReportTypes" }
            };
            for (int i = 0; i < tables.GetLength(0); i++)
            {
                migrationBuilder.Sql($"EXEC sp_rename N'{tables[i, 0]}', N'{tables[i, 1]}';");
            }

            // ===== 1) ستون‌ها (بازگردانی) =====
            string[,] columns =
            {
                { "AssetStatuses", "ActivityReportId", "OperationReportId" },
                { "AssetStatuses", "ActivityReportItemId", "OperationReportItemId" },
                { "Attachments", "ActivityReportEntityId", "OperationReportEntityId" },
                { "MaintenanceActivityResults", "ActivityReportEntityId", "OperationReportEntityId" },
                { "MaintenanceActivityResults", "ActivityReportItemEntityId", "OperationReportItemEntityId" },
                { "ActivityReportAttributeValues", "ActivityReportId", "OperationReportId" },
                { "ActivityReportAttributeValues", "ActivityReportItemId", "OperationReportItemId" },
                { "ActivityReportItems", "ActivityReportId", "OperationReportId" }
            };
            for (int i = 0; i < columns.GetLength(0); i++)
            {
                migrationBuilder.Sql($"EXEC sp_rename N'{columns[i, 0]}.{columns[i, 1]}', N'{columns[i, 2]}', N'COLUMN';");
            }
        }
    }
}
