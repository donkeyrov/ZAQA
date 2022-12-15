using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class addedsupervisorseniorpeerandjuniorbitfieldstotemplatecategoryandarchive : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Junior",
                table: "TemplateCategoryArches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Peer",
                table: "TemplateCategoryArches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Senior",
                table: "TemplateCategoryArches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Supervisor",
                table: "TemplateCategoryArches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Junior",
                table: "TemplateCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Peer",
                table: "TemplateCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Senior",
                table: "TemplateCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Supervisor",
                table: "TemplateCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Junior",
                table: "TemplateCategoryArches");

            migrationBuilder.DropColumn(
                name: "Peer",
                table: "TemplateCategoryArches");

            migrationBuilder.DropColumn(
                name: "Senior",
                table: "TemplateCategoryArches");

            migrationBuilder.DropColumn(
                name: "Supervisor",
                table: "TemplateCategoryArches");

            migrationBuilder.DropColumn(
                name: "Junior",
                table: "TemplateCategories");

            migrationBuilder.DropColumn(
                name: "Peer",
                table: "TemplateCategories");

            migrationBuilder.DropColumn(
                name: "Senior",
                table: "TemplateCategories");

            migrationBuilder.DropColumn(
                name: "Supervisor",
                table: "TemplateCategories");
        }
    }
}
