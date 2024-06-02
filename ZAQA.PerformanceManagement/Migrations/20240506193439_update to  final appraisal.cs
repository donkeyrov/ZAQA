using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatetofinalappraisal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CeoDate",
                table: "FinalAppraisals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CeoName",
                table: "FinalAppraisals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "HodDate",
                table: "FinalAppraisals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "HodName",
                table: "FinalAppraisals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "SupervisorDate",
                table: "FinalAppraisals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SupervisorName",
                table: "FinalAppraisals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CeoDate",
                table: "FinalAppraisalArches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CeoName",
                table: "FinalAppraisalArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "HodDate",
                table: "FinalAppraisalArches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "HodName",
                table: "FinalAppraisalArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "SupervisorDate",
                table: "FinalAppraisalArches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SupervisorName",
                table: "FinalAppraisalArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CeoDate",
                table: "FinalAppraisals");

            migrationBuilder.DropColumn(
                name: "CeoName",
                table: "FinalAppraisals");

            migrationBuilder.DropColumn(
                name: "HodDate",
                table: "FinalAppraisals");

            migrationBuilder.DropColumn(
                name: "HodName",
                table: "FinalAppraisals");

            migrationBuilder.DropColumn(
                name: "SupervisorDate",
                table: "FinalAppraisals");

            migrationBuilder.DropColumn(
                name: "SupervisorName",
                table: "FinalAppraisals");

            migrationBuilder.DropColumn(
                name: "CeoDate",
                table: "FinalAppraisalArches");

            migrationBuilder.DropColumn(
                name: "CeoName",
                table: "FinalAppraisalArches");

            migrationBuilder.DropColumn(
                name: "HodDate",
                table: "FinalAppraisalArches");

            migrationBuilder.DropColumn(
                name: "HodName",
                table: "FinalAppraisalArches");

            migrationBuilder.DropColumn(
                name: "SupervisorDate",
                table: "FinalAppraisalArches");

            migrationBuilder.DropColumn(
                name: "SupervisorName",
                table: "FinalAppraisalArches");
        }
    }
}
