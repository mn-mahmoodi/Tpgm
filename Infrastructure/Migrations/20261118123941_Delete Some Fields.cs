using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteSomeFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetLocationHistories_Users_ChangedById",
                table: "AssetLocationHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_ActivityReportAttributes_AttributeId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_ActivityReportItems_ActivityReportItemId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_ActivityReports_ActivityReportId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_AssetTransactions_AssetTransactionEntityId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_Assets_AssetId",
                table: "AssetStatuses");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatuses_MaintenanceActivityResults_SourceMaintenanceActivityResultId",
                table: "AssetStatuses");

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
                name: "FK_MaintenanceActivityResults_AssetStatuses_AssetStatusHistoryId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResults_AssetStatuses_AssetStatusHistoryId",
                table: "MaintenanceChecklistResults");

            migrationBuilder.DropIndex(
                name: "IX_AssetLocationHistories_ChangedById",
                table: "AssetLocationHistories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetStatuses",
                table: "AssetStatuses");

            migrationBuilder.DropIndex(
                name: "IX_AssetStatuses_ActivityReportId",
                table: "AssetStatuses");

            migrationBuilder.DropIndex(
                name: "IX_AssetStatuses_ActivityReportItemId",
                table: "AssetStatuses");

            migrationBuilder.DropColumn(
                name: "ChangedById",
                table: "AssetLocationHistories");

            migrationBuilder.DropColumn(
                name: "ActivityReportId",
                table: "AssetStatuses");

            migrationBuilder.DropColumn(
                name: "ActivityReportItemId",
                table: "AssetStatuses");

            migrationBuilder.DropColumn(
                name: "ChangedAt",
                table: "AssetStatuses");

            migrationBuilder.RenameTable(
                name: "AssetStatuses",
                newName: "AssetStatusHistories");

            migrationBuilder.RenameColumn(
                name: "SourceMaintenanceActivityResultId",
                table: "AssetStatusHistories",
                newName: "ActivityReportItemEntityId");

            migrationBuilder.RenameColumn(
                name: "ChangedById",
                table: "AssetStatusHistories",
                newName: "ActivityReportEntityId");

            migrationBuilder.RenameColumn(
                name: "AttributeId",
                table: "AssetStatusHistories",
                newName: "ActivityReportAttributeEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatuses_SourceMaintenanceActivityResultId",
                table: "AssetStatusHistories",
                newName: "IX_AssetStatusHistories_ActivityReportItemEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatuses_ModifiedById",
                table: "AssetStatusHistories",
                newName: "IX_AssetStatusHistories_ModifiedById");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatuses_CreatedById",
                table: "AssetStatusHistories",
                newName: "IX_AssetStatusHistories_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatuses_ChangeSourceType_SourceId",
                table: "AssetStatusHistories",
                newName: "IX_AssetStatusHistories_ChangeSourceType_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatuses_ChangedById",
                table: "AssetStatusHistories",
                newName: "IX_AssetStatusHistories_ActivityReportEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatuses_AttributeId",
                table: "AssetStatusHistories",
                newName: "IX_AssetStatusHistories_ActivityReportAttributeEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatuses_AssetTransactionEntityId",
                table: "AssetStatusHistories",
                newName: "IX_AssetStatusHistories_AssetTransactionEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatuses_AssetId",
                table: "AssetStatusHistories",
                newName: "IX_AssetStatusHistories_AssetId");

            migrationBuilder.AddColumn<short>(
                name: "ChangeSourceType",
                table: "MaintenanceChecklistResults",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<int>(
                name: "SourceId",
                table: "MaintenanceChecklistResults",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ReportTypeId",
                table: "ActivityReports",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetStatusHistories",
                table: "AssetStatusHistories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatusHistories_ActivityReportAttributes_ActivityReportAttributeEntityId",
                table: "AssetStatusHistories",
                column: "ActivityReportAttributeEntityId",
                principalTable: "ActivityReportAttributes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatusHistories_ActivityReportItems_ActivityReportItemEntityId",
                table: "AssetStatusHistories",
                column: "ActivityReportItemEntityId",
                principalTable: "ActivityReportItems",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatusHistories_ActivityReports_ActivityReportEntityId",
                table: "AssetStatusHistories",
                column: "ActivityReportEntityId",
                principalTable: "ActivityReports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatusHistories_AssetTransactions_AssetTransactionEntityId",
                table: "AssetStatusHistories",
                column: "AssetTransactionEntityId",
                principalTable: "AssetTransactions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatusHistories_Assets_AssetId",
                table: "AssetStatusHistories",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatusHistories_Users_CreatedById",
                table: "AssetStatusHistories",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatusHistories_Users_ModifiedById",
                table: "AssetStatusHistories",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActivityResults_AssetStatusHistories_AssetStatusHistoryId",
                table: "MaintenanceActivityResults",
                column: "AssetStatusHistoryId",
                principalTable: "AssetStatusHistories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_AssetStatusHistories_AssetStatusHistoryId",
                table: "MaintenanceChecklistResults",
                column: "AssetStatusHistoryId",
                principalTable: "AssetStatusHistories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatusHistories_ActivityReportAttributes_ActivityReportAttributeEntityId",
                table: "AssetStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatusHistories_ActivityReportItems_ActivityReportItemEntityId",
                table: "AssetStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatusHistories_ActivityReports_ActivityReportEntityId",
                table: "AssetStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatusHistories_AssetTransactions_AssetTransactionEntityId",
                table: "AssetStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatusHistories_Assets_AssetId",
                table: "AssetStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatusHistories_Users_CreatedById",
                table: "AssetStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetStatusHistories_Users_ModifiedById",
                table: "AssetStatusHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActivityResults_AssetStatusHistories_AssetStatusHistoryId",
                table: "MaintenanceActivityResults");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceChecklistResults_AssetStatusHistories_AssetStatusHistoryId",
                table: "MaintenanceChecklistResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetStatusHistories",
                table: "AssetStatusHistories");

            migrationBuilder.DropColumn(
                name: "ChangeSourceType",
                table: "MaintenanceChecklistResults");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "MaintenanceChecklistResults");

            migrationBuilder.RenameTable(
                name: "AssetStatusHistories",
                newName: "AssetStatuses");

            migrationBuilder.RenameColumn(
                name: "ActivityReportItemEntityId",
                table: "AssetStatuses",
                newName: "SourceMaintenanceActivityResultId");

            migrationBuilder.RenameColumn(
                name: "ActivityReportEntityId",
                table: "AssetStatuses",
                newName: "ChangedById");

            migrationBuilder.RenameColumn(
                name: "ActivityReportAttributeEntityId",
                table: "AssetStatuses",
                newName: "AttributeId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatusHistories_ModifiedById",
                table: "AssetStatuses",
                newName: "IX_AssetStatuses_ModifiedById");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatusHistories_CreatedById",
                table: "AssetStatuses",
                newName: "IX_AssetStatuses_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatusHistories_ChangeSourceType_SourceId",
                table: "AssetStatuses",
                newName: "IX_AssetStatuses_ChangeSourceType_SourceId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatusHistories_AssetTransactionEntityId",
                table: "AssetStatuses",
                newName: "IX_AssetStatuses_AssetTransactionEntityId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatusHistories_AssetId",
                table: "AssetStatuses",
                newName: "IX_AssetStatuses_AssetId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatusHistories_ActivityReportItemEntityId",
                table: "AssetStatuses",
                newName: "IX_AssetStatuses_SourceMaintenanceActivityResultId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatusHistories_ActivityReportEntityId",
                table: "AssetStatuses",
                newName: "IX_AssetStatuses_ChangedById");

            migrationBuilder.RenameIndex(
                name: "IX_AssetStatusHistories_ActivityReportAttributeEntityId",
                table: "AssetStatuses",
                newName: "IX_AssetStatuses_AttributeId");

            migrationBuilder.AddColumn<int>(
                name: "ChangedById",
                table: "AssetLocationHistories",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ReportTypeId",
                table: "ActivityReports",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ActivityReportId",
                table: "AssetStatuses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ActivityReportItemId",
                table: "AssetStatuses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ChangedAt",
                table: "AssetStatuses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetStatuses",
                table: "AssetStatuses",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLocationHistories_ChangedById",
                table: "AssetLocationHistories",
                column: "ChangedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ActivityReportId",
                table: "AssetStatuses",
                column: "ActivityReportId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetStatuses_ActivityReportItemId",
                table: "AssetStatuses",
                column: "ActivityReportItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetLocationHistories_Users_ChangedById",
                table: "AssetLocationHistories",
                column: "ChangedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_ActivityReportAttributes_AttributeId",
                table: "AssetStatuses",
                column: "AttributeId",
                principalTable: "ActivityReportAttributes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_ActivityReportItems_ActivityReportItemId",
                table: "AssetStatuses",
                column: "ActivityReportItemId",
                principalTable: "ActivityReportItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_ActivityReports_ActivityReportId",
                table: "AssetStatuses",
                column: "ActivityReportId",
                principalTable: "ActivityReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_AssetTransactions_AssetTransactionEntityId",
                table: "AssetStatuses",
                column: "AssetTransactionEntityId",
                principalTable: "AssetTransactions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetStatuses_Assets_AssetId",
                table: "AssetStatuses",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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
                name: "FK_MaintenanceActivityResults_AssetStatuses_AssetStatusHistoryId",
                table: "MaintenanceActivityResults",
                column: "AssetStatusHistoryId",
                principalTable: "AssetStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceChecklistResults_AssetStatuses_AssetStatusHistoryId",
                table: "MaintenanceChecklistResults",
                column: "AssetStatusHistoryId",
                principalTable: "AssetStatuses",
                principalColumn: "Id");
        }
    }
}
