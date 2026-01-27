using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetsCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameToOrderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Projects_ProjectId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetsOrders_Projects_AssetProjectId",
                schema: " AssetsCRM",
                table: "AssetsOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Projects",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.RenameTable(
                name: "Projects",
                schema: " AssetsCRM",
                newName: "Orders",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameIndex(
                name: "IX_Projects_CompanyId",
                schema: " AssetsCRM",
                table: "Orders",
                newName: "IX_Orders_CompanyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Orders",
                schema: " AssetsCRM",
                table: "Orders",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Orders_ProjectId",
                schema: " AssetsCRM",
                table: "Assets",
                column: "ProjectId",
                principalSchema: " AssetsCRM",
                principalTable: "Orders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetsOrders_Orders_AssetProjectId",
                schema: " AssetsCRM",
                table: "AssetsOrders",
                column: "AssetProjectId",
                principalSchema: " AssetsCRM",
                principalTable: "Orders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Orders",
                column: "CompanyId",
                principalSchema: " AssetsCRM",
                principalTable: "Companies",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Orders_ProjectId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetsOrders_Orders_AssetProjectId",
                schema: " AssetsCRM",
                table: "AssetsOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Orders",
                schema: " AssetsCRM",
                table: "Orders");

            migrationBuilder.RenameTable(
                name: "Orders",
                schema: " AssetsCRM",
                newName: "Projects",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_CompanyId",
                schema: " AssetsCRM",
                table: "Projects",
                newName: "IX_Projects_CompanyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Projects",
                schema: " AssetsCRM",
                table: "Projects",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Projects_ProjectId",
                schema: " AssetsCRM",
                table: "Assets",
                column: "ProjectId",
                principalSchema: " AssetsCRM",
                principalTable: "Projects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetsOrders_Projects_AssetProjectId",
                schema: " AssetsCRM",
                table: "AssetsOrders",
                column: "AssetProjectId",
                principalSchema: " AssetsCRM",
                principalTable: "Projects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Projects",
                column: "CompanyId",
                principalSchema: " AssetsCRM",
                principalTable: "Companies",
                principalColumn: "Id");
        }
    }
}
