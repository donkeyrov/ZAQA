using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class addednewentitiesforfeedbackform : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FeedbackForms",
                columns: table => new
                {
                    FeedbackFormId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppraisalId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    UserFeedbackId = table.Column<int>(type: "int", nullable: false),
                    FeedbackDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    QualityComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QualityScore = table.Column<int>(type: "int", nullable: false),
                    FlexibleComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FlexibleScore = table.Column<int>(type: "int", nullable: false),
                    InitiativeComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InitiativeScore = table.Column<int>(type: "int", nullable: false),
                    DependableComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DependableScore = table.Column<int>(type: "int", nullable: false),
                    InterpersonalComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InterpersonalScore = table.Column<int>(type: "int", nullable: false),
                    DifficultComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DifficultScore = table.Column<int>(type: "int", nullable: false),
                    IntegrityComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IntergrityScore = table.Column<int>(type: "int", nullable: false),
                    TeamworkComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeamworkScore = table.Column<int>(type: "int", nullable: false),
                    ExcellenceComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExcellenceScore = table.Column<int>(type: "int", nullable: false),
                    ConfidentialityComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConfidentialityScore = table.Column<int>(type: "int", nullable: false),
                    CommitmentComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CommitmentScore = table.Column<int>(type: "int", nullable: false),
                    CommunicationComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CommunicationScore = table.Column<int>(type: "int", nullable: false),
                    ChangeComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChangeScore = table.Column<int>(type: "int", nullable: false),
                    UtilisationComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UtilisationScore = table.Column<int>(type: "int", nullable: false),
                    DevelopedComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DevelopedScore = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeedbackForms", x => x.FeedbackFormId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeedbackForms");
        }
    }
}
