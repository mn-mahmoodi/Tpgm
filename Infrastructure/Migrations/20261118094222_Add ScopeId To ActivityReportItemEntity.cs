using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddScopeIdToActivityReportItemEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ScopeId",
                table: "ActivityReportItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityReportItems_ScopeId",
                table: "ActivityReportItems",
                column: "ScopeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityReportItems_SystemEnums_ScopeId",
                table: "ActivityReportItems",
                column: "ScopeId",
                principalTable: "SystemEnums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityReportItems_SystemEnums_ScopeId",
                table: "ActivityReportItems");

            migrationBuilder.DropIndex(
                name: "IX_ActivityReportItems_ScopeId",
                table: "ActivityReportItems");

            migrationBuilder.DropColumn(
                name: "ScopeId",
                table: "ActivityReportItems");
        }
    }
}
