using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class updatedtemplatecategoryarchiveentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Details",
                table: "TemplateCategoryArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "FeedBack",
                table: "TemplateCategoryArches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "FeedbackTitle",
                table: "TemplateCategoryArches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Details",
                table: "TemplateCategoryArches");

            migrationBuilder.DropColumn(
                name: "FeedBack",
                table: "TemplateCategoryArches");

            migrationBuilder.DropColumn(
                name: "FeedbackTitle",
                table: "TemplateCategoryArches");
        }
    }
}
