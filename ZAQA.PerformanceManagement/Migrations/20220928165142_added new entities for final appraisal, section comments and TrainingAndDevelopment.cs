using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class addednewentitiesforfinalappraisalsectioncommentsandTrainingAndDevelopment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserKpis_KeyPerformanceIndicators_SubKeyPerformanceIndicatorId",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "Actual",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "Target",
                table: "UserKpis");

            migrationBuilder.RenameColumn(
                name: "Weight",
                table: "UserKpis",
                newName: "WeightedScore");

            migrationBuilder.RenameColumn(
                name: "SubKeyPerformanceIndicatorId",
                table: "UserKpis",
                newName: "KeyPerformanceIndicatorActivitiesId");

            migrationBuilder.RenameIndex(
                name: "IX_UserKpis_SubKeyPerformanceIndicatorId",
                table: "UserKpis",
                newName: "IX_UserKpis_KeyPerformanceIndicatorActivitiesId");

            migrationBuilder.AddColumn<string>(
                name: "Comments",
                table: "UserKpis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDelivered",
                table: "UserKpis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_UserKpis_UserId",
                table: "UserKpis",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserKpis_KeyPerformanceIndicatorActivities_KeyPerformanceIndicatorActivitiesId",
                table: "UserKpis",
                column: "KeyPerformanceIndicatorActivitiesId",
                principalTable: "KeyPerformanceIndicatorActivities",
                principalColumn: "KeyPerformanceIndicatorActivitiesId",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_UserKpis_Users_UserId",
                table: "UserKpis",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserKpis_KeyPerformanceIndicatorActivities_KeyPerformanceIndicatorActivitiesId",
                table: "UserKpis");

            migrationBuilder.DropForeignKey(
                name: "FK_UserKpis_Users_UserId",
                table: "UserKpis");

            migrationBuilder.DropIndex(
                name: "IX_UserKpis_UserId",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "Comments",
                table: "UserKpis");

            migrationBuilder.DropColumn(
                name: "DateDelivered",
                table: "UserKpis");

            migrationBuilder.RenameColumn(
                name: "WeightedScore",
                table: "UserKpis",
                newName: "Weight");

            migrationBuilder.RenameColumn(
                name: "KeyPerformanceIndicatorActivitiesId",
                table: "UserKpis",
                newName: "SubKeyPerformanceIndicatorId");

            migrationBuilder.RenameIndex(
                name: "IX_UserKpis_KeyPerformanceIndicatorActivitiesId",
                table: "UserKpis",
                newName: "IX_UserKpis_SubKeyPerformanceIndicatorId");

            migrationBuilder.AddColumn<float>(
                name: "Actual",
                table: "UserKpis",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "Target",
                table: "UserKpis",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddForeignKey(
                name: "FK_UserKpis_KeyPerformanceIndicators_SubKeyPerformanceIndicatorId",
                table: "UserKpis",
                column: "SubKeyPerformanceIndicatorId",
                principalTable: "KeyPerformanceIndicators",
                principalColumn: "KeyPerformanceIndicatorId",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
