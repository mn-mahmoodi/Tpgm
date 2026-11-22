using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifyMaintenanceActivityFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ActivityType",
                table: "MaintenanceActivities",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "ActivityCode",
                table: "MaintenanceActivities",
                newName: "Code");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "MaintenanceActivities",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "MaintenanceActivities");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "MaintenanceActivities",
                newName: "ActivityType");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "MaintenanceActivities",
                newName: "ActivityCode");
        }
    }
}
