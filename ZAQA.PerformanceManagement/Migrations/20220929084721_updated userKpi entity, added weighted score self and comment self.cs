using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updateduserKpientityaddedweightedscoreselfandcommentself : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WeightedScore",
                table: "UserKpis",
                newName: "CommentSupervisor");

            migrationBuilder.RenameColumn(
                name: "Comments",
                table: "UserKpis",
                newName: "CommentSelf");

            migrationBuilder.AddColumn<int>(
                name: "WeightedScoreSelf",
                table: "UserKpis",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WeightedScoreSupervisor",
                table: "UserKpis",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WeightedScoreSelf",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "WeightedScoreSupervisor",
                table: "UserKpis");

            migrationBuilder.RenameColumn(
                name: "CommentSupervisor",
                table: "UserKpis",
                newName: "WeightedScore");

            migrationBuilder.RenameColumn(
                name: "CommentSelf",
                table: "UserKpis",
                newName: "Comments");
        }
    }
}
