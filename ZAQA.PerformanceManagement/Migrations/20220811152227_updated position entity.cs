using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatedpositionentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Positions",
                newName: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_JobGradeId",
                table: "Positions",
                column: "JobGradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_JobTitleId",
                table: "Positions",
                column: "JobTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_Positions_StatusId",
                table: "Positions",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Positions_JobGrades_JobGradeId",
                table: "Positions",
                column: "JobGradeId",
                principalTable: "JobGrades",
                principalColumn: "JobGradeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Positions_JobTitles_JobTitleId",
                table: "Positions",
                column: "JobTitleId",
                principalTable: "JobTitles",
                principalColumn: "JobTitleId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Positions_Statuses_StatusId",
                table: "Positions",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Positions_JobGrades_JobGradeId",
                table: "Positions");

            migrationBuilder.DropForeignKey(
                name: "FK_Positions_JobTitles_JobTitleId",
                table: "Positions");

            migrationBuilder.DropForeignKey(
                name: "FK_Positions_Statuses_StatusId",
                table: "Positions");

            migrationBuilder.DropIndex(
                name: "IX_Positions_JobGradeId",
                table: "Positions");

            migrationBuilder.DropIndex(
                name: "IX_Positions_JobTitleId",
                table: "Positions");

            migrationBuilder.DropIndex(
                name: "IX_Positions_StatusId",
                table: "Positions");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Positions",
                newName: "Status");
        }
    }
}
