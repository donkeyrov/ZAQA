using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatedperformanceindicatorentityremovedunneccessaryfields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
           
            migrationBuilder.DropColumn(
                name: "Description",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropColumn(
                name: "IsGeneric",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropColumn(
                name: "KeyPerformanceAreaId",
                table: "KeyPerformanceIndicators");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropColumn(
                name: "IsGeneric",
                table: "KeyPerformanceIndicatorArches");

            migrationBuilder.DropColumn(
                name: "KeyPerformanceAreaId",
                table: "KeyPerformanceIndicatorArches");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "KeyPerformanceIndicators",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsGeneric",
                table: "KeyPerformanceIndicators",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "KeyPerformanceAreaId",
                table: "KeyPerformanceIndicators",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "KeyPerformanceIndicatorArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsGeneric",
                table: "KeyPerformanceIndicatorArches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "KeyPerformanceAreaId",
                table: "KeyPerformanceIndicatorArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "KeyPerformanceAreaArches",
                columns: table => new
                {
                    AppraisalPeriodId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KeyPerformanceAreaId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "KeyPerformanceAreas",
                columns: table => new
                {
                    KeyPerformanceAreaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppraisalPeriodId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeyPerformanceAreas", x => x.KeyPerformanceAreaId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KeyPerformanceIndicators_KeyPerformanceAreaId",
                table: "KeyPerformanceIndicators",
                column: "KeyPerformanceAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_KeyPerformanceIndicators_KeyPerformanceAreas_KeyPerformanceAreaId",
                table: "KeyPerformanceIndicators",
                column: "KeyPerformanceAreaId",
                principalTable: "KeyPerformanceAreas",
                principalColumn: "KeyPerformanceAreaId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
