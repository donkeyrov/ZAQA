using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class eniditeduserkpientity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "UserKpis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "UserKpis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "UserKpis",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "UserKpiArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "UserKpiArches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "UserKpiArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserKpis_KeyPerformanceIndicatorId",
                table: "UserKpis",
                column: "KeyPerformanceIndicatorId");

            migrationBuilder.CreateIndex(
                name: "IX_UserKpis_SubKeyPerformanceIndicatorId",
                table: "UserKpis",
                column: "SubKeyPerformanceIndicatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserKpis_KeyPerformanceIndicators_KeyPerformanceIndicatorId",
                table: "UserKpis",
                column: "KeyPerformanceIndicatorId",
                principalTable: "KeyPerformanceIndicators",
                principalColumn: "KeyPerformanceIndicatorId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_UserKpis_KeyPerformanceIndicators_SubKeyPerformanceIndicatorId",
                table: "UserKpis",
                column: "SubKeyPerformanceIndicatorId",
                principalTable: "KeyPerformanceIndicators",
                principalColumn: "KeyPerformanceIndicatorId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserKpis_KeyPerformanceIndicators_KeyPerformanceIndicatorId",
                table: "UserKpis");

            migrationBuilder.DropForeignKey(
                name: "FK_UserKpis_KeyPerformanceIndicators_SubKeyPerformanceIndicatorId",
                table: "UserKpis");

            migrationBuilder.DropIndex(
                name: "IX_UserKpis_KeyPerformanceIndicatorId",
                table: "UserKpis");

            migrationBuilder.DropIndex(
                name: "IX_UserKpis_SubKeyPerformanceIndicatorId",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "UserKpiArches");
        }
    }
}
