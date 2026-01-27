using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetsCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatingStudy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StudyExcelURL",
                schema: "AssetsCRM",
                table: "Studies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudyWordURL",
                schema: "AssetsCRM",
                table: "Studies",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudyExcelURL",
                schema: "AssetsCRM",
                table: "Studies");

            migrationBuilder.DropColumn(
                name: "StudyWordURL",
                schema: "AssetsCRM",
                table: "Studies");
        }
    }
}
