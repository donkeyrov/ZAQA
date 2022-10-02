using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updateduserKpientitychangedweightedscorefronfloattoint : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "WeightedScore",
                table: "UserKpis",
                type: "int",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "WeightedScore",
                table: "UserKpis",
                type: "real",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
