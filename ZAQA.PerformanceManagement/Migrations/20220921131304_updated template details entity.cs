using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatedtemplatedetailsentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Weight",
                table: "TemplateDetails");

            migrationBuilder.AlterColumn<string>(
                name: "Question",
                table: "TemplateDetails",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "CorrectiveAction",
                table: "TemplateDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "TemplateDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeComment",
                table: "TemplateDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Formula",
                table: "TemplateDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewDate",
                table: "TemplateDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupervisorComment",
                table: "TemplateDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "TemplateDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Weakness",
                table: "TemplateDetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorrectiveAction",
                table: "TemplateDetails");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "TemplateDetails");

            migrationBuilder.DropColumn(
                name: "EmployeeComment",
                table: "TemplateDetails");

            migrationBuilder.DropColumn(
                name: "Formula",
                table: "TemplateDetails");

            migrationBuilder.DropColumn(
                name: "ReviewDate",
                table: "TemplateDetails");

            migrationBuilder.DropColumn(
                name: "SupervisorComment",
                table: "TemplateDetails");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "TemplateDetails");

            migrationBuilder.DropColumn(
                name: "Weakness",
                table: "TemplateDetails");

            migrationBuilder.AlterColumn<string>(
                name: "Question",
                table: "TemplateDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<float>(
                name: "Weight",
                table: "TemplateDetails",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
