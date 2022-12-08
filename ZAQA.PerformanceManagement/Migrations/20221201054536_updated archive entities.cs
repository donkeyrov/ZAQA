using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatedarchiveentities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Actual",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "Target",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "TemplateDetailArches");

            migrationBuilder.RenameColumn(
                name: "SubKeyPerformanceIndicatorId",
                table: "UserKpiArches",
                newName: "WeightedScoreSupervisor");

            migrationBuilder.AddColumn<string>(
                name: "CommentSelf",
                table: "UserKpiArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CommentSupervisor",
                table: "UserKpiArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateDelivered",
                table: "UserKpiArches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "KeyPerformanceIndicatorActivitiesId",
                table: "UserKpiArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Link1",
                table: "UserKpiArches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Link2",
                table: "UserKpiArches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupervisorId",
                table: "UserKpiArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WeightedScoreSelf",
                table: "UserKpiArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Question",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "CorrectiveAction",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeComment",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Formula",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewDate",
                table: "TemplateDetailArches",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubQuestion",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorComment",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "TemplateDetailArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Weakness",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommentSelf",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "CommentSupervisor",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "DateDelivered",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "KeyPerformanceIndicatorActivitiesId",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "Link1",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "Link2",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "SupervisorId",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "WeightedScoreSelf",
                table: "UserKpiArches");

            migrationBuilder.DropColumn(
                name: "CorrectiveAction",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "EmployeeComment",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "Formula",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "ReviewDate",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "SubQuestion",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "SupervisorComment",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "TemplateDetailArches");

            migrationBuilder.DropColumn(
                name: "Weakness",
                table: "TemplateDetailArches");

            migrationBuilder.RenameColumn(
                name: "WeightedScoreSupervisor",
                table: "UserKpiArches",
                newName: "SubKeyPerformanceIndicatorId");

            migrationBuilder.AddColumn<float>(
                name: "Actual",
                table: "UserKpiArches",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "Target",
                table: "UserKpiArches",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "Weight",
                table: "UserKpiArches",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AlterColumn<string>(
                name: "Question",
                table: "TemplateDetailArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Weight",
                table: "TemplateDetailArches",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
