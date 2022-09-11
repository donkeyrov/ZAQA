using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatedKPIEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "KeyPerformanceIndicators",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "KeyPerformanceIndicators",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "KeyPerformanceIndicatorArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "KeyPerformanceIndicatorArches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicators_BranchId",
                table: "KeyPerformanceIndicators",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicators_DepartmentId",
                table: "KeyPerformanceIndicators",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicators_KeyPerformanceAreaId",
                table: "KeyPerformanceIndicators",
                column: "KeyPerformanceAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicators_PositionId",
                table: "KeyPerformanceIndicators",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicators_SectionId",
                table: "KeyPerformanceIndicators",
                column: "SectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_Branches_BranchId",
                table: "KeyPerformanceIndicators",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "BranchId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_Departments_DepartmentId",
                table: "KeyPerformanceIndicators",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_KeyPerformanceAreas_KeyPerformanceAreaId",
                table: "KeyPerformanceIndicators",
                column: "KeyPerformanceAreaId",
                principalTable: "KeyPerformanceAreas",
                principalColumn: "KeyPerformanceAreaId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_Positions_PositionId",
                table: "KeyPerformanceIndicators",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "PositionId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_Sections_SectionId",
                table: "KeyPerformanceIndicators",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "SectionId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_Branches_BranchId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_Departments_DepartmentId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_KeyPerformanceAreas_KeyPerformanceAreaId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_Positions_PositionId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropForeignKey(
                name: "FK_KeyPerformanceIndicators_Sections_SectionId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicators_BranchId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicators_DepartmentId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicators_KeyPerformanceAreaId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicators_PositionId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropIndex(
                name: "IX_KeyPerformanceIndicators_SectionId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "KeyPerformanceIndicatorArches");
        }
    }
}
