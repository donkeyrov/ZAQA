using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatedkpientitymakingdepartmentandsectionoptional : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_Departments_DepartmentId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_Sections_SectionId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.AlterColumn<int>(
                name: "SectionId",
                table: "KeyPerformanceIndicators",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "KeyPerformanceIndicators",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_Departments_DepartmentId",
                table: "KeyPerformanceIndicators",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_Sections_SectionId",
                table: "KeyPerformanceIndicators",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "SectionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_Departments_DepartmentId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_Sections_SectionId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.AlterColumn<int>(
                name: "SectionId",
                table: "KeyPerformanceIndicators",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "KeyPerformanceIndicators",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_Departments_DepartmentId",
                table: "KeyPerformanceIndicators",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_Sections_SectionId",
                table: "KeyPerformanceIndicators",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "SectionId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
