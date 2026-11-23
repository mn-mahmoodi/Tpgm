using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifyWarehouseEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockDocuments_OrganizationUnits_OwnerOrgUnitId",
                table: "StockDocuments");

            migrationBuilder.DropIndex(
                name: "IX_StockDocuments_DocumentNumber",
                table: "StockDocuments");

            migrationBuilder.DropIndex(
                name: "IX_StockDocuments_OwnerOrgUnitId",
                table: "StockDocuments");

            migrationBuilder.DropColumn(
                name: "AssignedToEntity",
                table: "Warehouses");

            migrationBuilder.DropColumn(
                name: "DocumentNumber",
                table: "StockDocuments");

            migrationBuilder.DropColumn(
                name: "OwnerOrgUnitId",
                table: "StockDocuments");

            migrationBuilder.RenameColumn(
                name: "WarehouseType",
                table: "Warehouses",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "DocumentType",
                table: "StockDocuments",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "DocumentDate",
                table: "StockDocuments",
                newName: "Date");

            migrationBuilder.RenameIndex(
                name: "IX_StockDocuments_DocumentType",
                table: "StockDocuments",
                newName: "IX_StockDocuments_Type");

            migrationBuilder.AlterColumn<int>(
                name: "ReferenceType",
                table: "StockDocuments",
                type: "int",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ReferenceId",
                table: "StockDocuments",
                type: "int",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Code",
                table: "StockDocuments",
                type: "int",
                maxLength: 50,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_Code",
                table: "StockDocuments",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StockDocuments_Code",
                table: "StockDocuments");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "StockDocuments");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Warehouses",
                newName: "WarehouseType");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "StockDocuments",
                newName: "DocumentType");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "StockDocuments",
                newName: "DocumentDate");

            migrationBuilder.RenameIndex(
                name: "IX_StockDocuments_Type",
                table: "StockDocuments",
                newName: "IX_StockDocuments_DocumentType");

            migrationBuilder.AddColumn<string>(
                name: "AssignedToEntity",
                table: "Warehouses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceType",
                table: "StockDocuments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceId",
                table: "StockDocuments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                table: "StockDocuments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "OwnerOrgUnitId",
                table: "StockDocuments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_DocumentNumber",
                table: "StockDocuments",
                column: "DocumentNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockDocuments_OwnerOrgUnitId",
                table: "StockDocuments",
                column: "OwnerOrgUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockDocuments_OrganizationUnits_OwnerOrgUnitId",
                table: "StockDocuments",
                column: "OwnerOrgUnitId",
                principalTable: "OrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
