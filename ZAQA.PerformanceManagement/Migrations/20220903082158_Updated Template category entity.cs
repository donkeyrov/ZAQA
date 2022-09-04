using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class UpdatedTemplatecategoryentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TemplateCategories_TemplateId",
                table: "TemplateCategories",
                column: "TemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_TemplateCategories_Templates_TemplateId",
                table: "TemplateCategories",
                column: "TemplateId",
                principalTable: "Templates",
                principalColumn: "TemplateId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TemplateCategories_Templates_TemplateId",
                table: "TemplateCategories");

            migrationBuilder.DropIndex(
                name: "IX_TemplateCategories_TemplateId",
                table: "TemplateCategories");
        }
    }
}
