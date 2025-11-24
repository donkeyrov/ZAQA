using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class adddappraisalperiodidtoarchivetable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "UserKpiArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "UserAppraisalArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "TrainingAndDevelopmentArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "TemplateDetailArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "TemplateCategoryArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "TemplateArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "SectionCommentsArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "MailArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "KeyPerformanceIndicatorArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "KeyPerformanceIndicatorActivities_Arches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "FeedbackRequestArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "FeedbackFormsArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalPeriodId",
                table: "CommentArches",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "UserAppraisalArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "TrainingAndDevelopmentArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "TemplateCategoryArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "TemplateArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "SectionCommentsArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "MailArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "KeyPerformanceIndicatorActivities_Arches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "FeedbackFormsArches");

            migrationBuilder.DropColumn(
                name: "AppraisalPeriodId",
                table: "CommentArches");
        }
    }
}
