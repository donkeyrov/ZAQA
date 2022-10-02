using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class addednewentitiesforfeedabckrequestandactualfeedback : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactEmail",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "ContactName",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "Link",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "MessageFeedback",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "MessageRequest",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "Replied",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "RequestGuid",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "ContactEmail",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "ContactName",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "Link",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "MessageFeedback",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "MessageRequest",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "Replied",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "RequestGuid",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "FeedbackRequestArches");

            migrationBuilder.RenameColumn(
                name: "KpiId",
                table: "FeedbackRequests",
                newName: "SupervisorId");

            migrationBuilder.RenameColumn(
                name: "DateReplied",
                table: "FeedbackRequests",
                newName: "SupervisorApproveDate");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "FeedbackRequests",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "AppraisalPeriodId",
                table: "FeedbackRequests",
                newName: "SeniorNomineeId");

            migrationBuilder.RenameColumn(
                name: "KpiId",
                table: "FeedbackRequestArches",
                newName: "SupervisorId");

            migrationBuilder.RenameColumn(
                name: "DateReplied",
                table: "FeedbackRequestArches",
                newName: "SupervisorApproveDate");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "FeedbackRequestArches",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "AppraisalPeriodId",
                table: "FeedbackRequestArches",
                newName: "SeniorNomineeId");

            migrationBuilder.AddColumn<int>(
                name: "AppraisalId",
                table: "FeedbackRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DirectorApproveDate",
                table: "FeedbackRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DirectorId",
                table: "FeedbackRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "JuniorNomineeId",
                table: "FeedbackRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PeerNomineeId",
                table: "FeedbackRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AppraisalId",
                table: "FeedbackRequestArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DirectorApproveDate",
                table: "FeedbackRequestArches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "DirectorId",
                table: "FeedbackRequestArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "JuniorNomineeId",
                table: "FeedbackRequestArches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PeerNomineeId",
                table: "FeedbackRequestArches",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppraisalId",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "DirectorApproveDate",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "DirectorId",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "JuniorNomineeId",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "PeerNomineeId",
                table: "FeedbackRequests");

            migrationBuilder.DropColumn(
                name: "AppraisalId",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "DirectorApproveDate",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "DirectorId",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "JuniorNomineeId",
                table: "FeedbackRequestArches");

            migrationBuilder.DropColumn(
                name: "PeerNomineeId",
                table: "FeedbackRequestArches");

            migrationBuilder.RenameColumn(
                name: "SupervisorId",
                table: "FeedbackRequests",
                newName: "KpiId");

            migrationBuilder.RenameColumn(
                name: "SupervisorApproveDate",
                table: "FeedbackRequests",
                newName: "DateReplied");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "FeedbackRequests",
                newName: "CategoryId");

            migrationBuilder.RenameColumn(
                name: "SeniorNomineeId",
                table: "FeedbackRequests",
                newName: "AppraisalPeriodId");

            migrationBuilder.RenameColumn(
                name: "SupervisorId",
                table: "FeedbackRequestArches",
                newName: "KpiId");

            migrationBuilder.RenameColumn(
                name: "SupervisorApproveDate",
                table: "FeedbackRequestArches",
                newName: "DateReplied");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "FeedbackRequestArches",
                newName: "CategoryId");

            migrationBuilder.RenameColumn(
                name: "SeniorNomineeId",
                table: "FeedbackRequestArches",
                newName: "AppraisalPeriodId");

            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                table: "FeedbackRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactName",
                table: "FeedbackRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Link",
                table: "FeedbackRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MessageFeedback",
                table: "FeedbackRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MessageRequest",
                table: "FeedbackRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "Replied",
                table: "FeedbackRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RequestGuid",
                table: "FeedbackRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "FeedbackRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                table: "FeedbackRequestArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactName",
                table: "FeedbackRequestArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Link",
                table: "FeedbackRequestArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MessageFeedback",
                table: "FeedbackRequestArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MessageRequest",
                table: "FeedbackRequestArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "Replied",
                table: "FeedbackRequestArches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RequestGuid",
                table: "FeedbackRequestArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "FeedbackRequestArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
