using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class dbupdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicatorArches_BranchId",
                table: "KeyPerformanceIndicatorArches",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicatorArches_DepartmentId",
                table: "KeyPerformanceIndicatorArches",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicatorArches_PositionId",
                table: "KeyPerformanceIndicatorArches",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicatorArches_SectionId",
                table: "KeyPerformanceIndicatorArches",
                column: "SectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicatorArches_Branches_BranchId",
                table: "KeyPerformanceIndicatorArches",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "BranchId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicatorArches_Departments_DepartmentId",
                table: "KeyPerformanceIndicatorArches",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicatorArches_Positions_PositionId",
                table: "KeyPerformanceIndicatorArches",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "PositionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicatorArches_Sections_SectionId",
                table: "KeyPerformanceIndicatorArches",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "SectionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicatorArches_Branches_BranchId",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicatorArches_Departments_DepartmentId",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicatorArches_Positions_PositionId",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicatorArches_Sections_SectionId",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicatorArches_BranchId",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicatorArches_DepartmentId",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicatorArches_PositionId",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicatorArches_SectionId",
                table: "KeyPerformanceIndicatorArches");
        }
    }
}
