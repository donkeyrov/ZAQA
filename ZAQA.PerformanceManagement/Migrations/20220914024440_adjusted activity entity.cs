using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class adjustedactivityentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicatorActivities_KeyPerformanceIndicatorId",
                table: "KeyPerformanceIndicatorActivities",
                column: "KeyPerformanceIndicatorId");

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicatorActivities_UserId",
                table: "KeyPerformanceIndicatorActivities",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicatorActivities_KeyPerformanceIndicators_KeyPerformanceIndicatorId",
                table: "KeyPerformanceIndicatorActivities",
                column: "KeyPerformanceIndicatorId",
                principalTable: "KeyPerformanceIndicators",
                principalColumn: "KeyPerformanceIndicatorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicatorActivities_Users_UserId",
                table: "KeyPerformanceIndicatorActivities",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicatorActivities_KeyPerformanceIndicators_KeyPerformanceIndicatorId",
                table: "KeyPerformanceIndicatorActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicatorActivities_Users_UserId",
                table: "KeyPerformanceIndicatorActivities");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicatorActivities_KeyPerformanceIndicatorId",
                table: "KeyPerformanceIndicatorActivities");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicatorActivities_UserId",
                table: "KeyPerformanceIndicatorActivities");
        }
    }
}
