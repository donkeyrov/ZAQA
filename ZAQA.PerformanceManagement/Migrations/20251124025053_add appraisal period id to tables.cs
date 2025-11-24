using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class addappraisalperiodidtotables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "UserKpis",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "UserAppraisals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "TrainingAndDevelopments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "SectionComments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "KeyPerformanceIndicators",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "KeyPerformanceIndicatorActivities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "FeedbackRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "FeedbackForms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "Comments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "UserAppraisals");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "TrainingAndDevelopments");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "SectionComments");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "KeyPerformanceIndicatorActivities");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "FeedbackForms");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "Comments");
        }
    }
}
