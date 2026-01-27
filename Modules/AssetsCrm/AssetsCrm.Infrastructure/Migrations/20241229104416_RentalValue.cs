using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetsCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RentalValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RentalValue",
                schema: " AssetsCRM",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RentalValue",
                schema: " AssetsCRM",
                table: "Assets");
        }
    }
}
