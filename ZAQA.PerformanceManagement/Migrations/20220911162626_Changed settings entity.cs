using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class Changedsettingsentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NoAppraisals",
                table: "Settings",
                newName: "MinKPIs");

            migrationBuilder.AddColumn<bool>(
                name: "AllowDiscussions",
                table: "Settings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AllowNotifications",
                table: "Settings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MaxKPIs",
                table: "Settings",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowDiscussions",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "AllowNotifications",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "MaxKPIs",
                table: "Settings");

            migrationBuilder.RenameColumn(
                name: "MinKPIs",
                table: "Settings",
                newName: "NoAppraisals");
        }
    }
}
