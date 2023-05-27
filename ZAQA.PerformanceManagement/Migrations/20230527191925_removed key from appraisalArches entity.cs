using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZAQA.PerformanceManagement.Migrations
{
    public partial class removedkeyfromappraisalArchesentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AppraisalArches",
                table: "AppraisalArches");

            migrationBuilder.DropColumn(
                name: "AppraisalId",
                table: "AppraisalArches");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppraisalId",
                table: "AppraisalArches",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppraisalArches",
                table: "AppraisalArches",
                column: "AppraisalId");
        }
    }
}
