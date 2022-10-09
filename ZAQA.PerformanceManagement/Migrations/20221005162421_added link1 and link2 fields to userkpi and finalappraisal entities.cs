using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class addedlink1andlink2fieldstouserkpiandfinalappraisalentities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Link1",
                table: "UserKpis",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Link2",
                table: "UserKpis",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Link1",
                table: "FinalAppraisals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Link2",
                table: "FinalAppraisals",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Link1",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "Link2",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "Link1",
                table: "FinalAppraisals");

            migrationBuilder.DropColumn(
                name: "Link2",
                table: "FinalAppraisals");
        }
    }
}
