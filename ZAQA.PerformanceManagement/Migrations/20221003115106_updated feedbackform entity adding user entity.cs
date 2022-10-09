using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatedfeedbackformentityaddinguserentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_FeedbackRequests_UserId",
                table: "FeedbackRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedbackForms_UserId",
                table: "FeedbackForms",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackForms_Users_UserId",
                table: "FeedbackForms",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FeedbackRequests_Users_UserId",
                table: "FeedbackRequests",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackForms_Users_UserId",
                table: "FeedbackForms");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedbackRequests_Users_UserId",
                table: "FeedbackRequests");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackRequests_UserId",
                table: "FeedbackRequests");

            migrationBuilder.DropIndex(
                name: "IX_FeedbackForms_UserId",
                table: "FeedbackForms");
        }
    }
}
