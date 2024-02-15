using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class addfieldfeddbackrequestidtoentityfeedbackform : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FeedbackRequestId",
                table: "FeedbackFormsArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FeedbackRequestId",
                table: "FeedbackForms",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FeedbackRequestId",
                table: "FeedbackFormsArches");

            migrationBuilder.DropColumn(
                name: "FeedbackRequestId",
                table: "FeedbackForms");
        }
    }
}
