using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetsCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Refactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Date",
                schema: " AssetsCRM",
                table: "Studies");

            migrationBuilder.DropColumn(
                name: "IRR",
                schema: " AssetsCRM",
                table: "Studies");

            migrationBuilder.DropColumn(
                name: "RentalValue",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "Value",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "Values",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.EnsureSchema(
                name: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Tags",
                schema: " AssetsCRM",
                newName: "Tags",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Studies",
                schema: " AssetsCRM",
                newName: "Studies",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Orders",
                schema: " AssetsCRM",
                newName: "Orders",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Locations",
                schema: " AssetsCRM",
                newName: "Locations",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Companies",
                schema: " AssetsCRM",
                newName: "Companies",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "AssetsOrders",
                schema: " AssetsCRM",
                newName: "AssetsOrders",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Assets",
                schema: " AssetsCRM",
                newName: "Assets",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameColumn(
                name: "Value",
                schema: "AssetsCRM",
                table: "Studies",
                newName: "RentalValue");

            migrationBuilder.RenameColumn(
                name: "RenatlValue",
                schema: "AssetsCRM",
                table: "Studies",
                newName: "MarketValue");

            migrationBuilder.RenameColumn(
                name: "AssetReports",
                schema: "AssetsCRM",
                table: "Studies",
                newName: "values");

            migrationBuilder.RenameColumn(
                name: "CompanyId",
                schema: "AssetsCRM",
                table: "Orders",
                newName: "companyId");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_CompanyId",
                schema: "AssetsCRM",
                table: "Orders",
                newName: "IX_Orders_companyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Companies_companyId",
                schema: "AssetsCRM",
                table: "Orders",
                column: "companyId",
                principalSchema: "AssetsCRM",
                principalTable: "Companies",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Companies_companyId",
                schema: "AssetsCRM",
                table: "Orders");

            migrationBuilder.EnsureSchema(
                name: " AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Tags",
                schema: "AssetsCRM",
                newName: "Tags",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Studies",
                schema: "AssetsCRM",
                newName: "Studies",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Orders",
                schema: "AssetsCRM",
                newName: "Orders",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Locations",
                schema: "AssetsCRM",
                newName: "Locations",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Companies",
                schema: "AssetsCRM",
                newName: "Companies",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameTable(
                name: "AssetsOrders",
                schema: "AssetsCRM",
                newName: "AssetsOrders",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Assets",
                schema: "AssetsCRM",
                newName: "Assets",
                newSchema: " AssetsCRM");

            migrationBuilder.RenameColumn(
                name: "values",
                schema: " AssetsCRM",
                table: "Studies",
                newName: "AssetReports");

            migrationBuilder.RenameColumn(
                name: "RentalValue",
                schema: " AssetsCRM",
                table: "Studies",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "MarketValue",
                schema: " AssetsCRM",
                table: "Studies",
                newName: "RenatlValue");

            migrationBuilder.RenameColumn(
                name: "companyId",
                schema: " AssetsCRM",
                table: "Orders",
                newName: "CompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_companyId",
                schema: " AssetsCRM",
                table: "Orders",
                newName: "IX_Orders_CompanyId");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "Date",
                schema: " AssetsCRM",
                table: "Studies",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<decimal>(
                name: "IRR",
                schema: " AssetsCRM",
                table: "Studies",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RentalValue",
                schema: " AssetsCRM",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Value",
                schema: " AssetsCRM",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Values",
                schema: " AssetsCRM",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Orders",
                column: "CompanyId",
                principalSchema: " AssetsCRM",
                principalTable: "Companies",
                principalColumn: "Id");
        }
    }
}
