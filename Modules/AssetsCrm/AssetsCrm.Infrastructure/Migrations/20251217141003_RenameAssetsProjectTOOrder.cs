using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetsCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameAssetsProjectTOOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Companies_CompanyId",
                schema: "AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Locations_LocationId",
                schema: "AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Projects_ProjectId",
                schema: "AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetsOrders_Assets_AssetId",
                schema: "AssetsCRM",
                table: "AssetsOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetsOrders_Projects_AssetProjectId",
                schema: "AssetsCRM",
                table: "AssetsOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Studies_Assets_AssetId",
                schema: "AssetsCRM",
                table: "Studies");

            migrationBuilder.DropTable(
                name: "Projects",
                schema: "AssetsCRM");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Studies",
                schema: "AssetsCRM",
                table: "Studies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Locations",
                schema: "AssetsCRM",
                table: "Locations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Companies",
                schema: "AssetsCRM",
                table: "Companies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetsOrders",
                schema: "AssetsCRM",
                table: "AssetsOrders");

            migrationBuilder.EnsureSchema(
                name: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Tags",
                schema: "AssetsCRM",
                newName: "Tags",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Assets",
                schema: "AssetsCRM",
                newName: "Assets",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Studies",
                schema: "AssetsCRM",
                newName: "Study",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Locations",
                schema: "AssetsCRM",
                newName: "AssetLocation",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Companies",
                schema: "AssetsCRM",
                newName: "Company",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "AssetsOrders",
                schema: "AssetsCRM",
                newName: "OrderAssets",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameIndex(
                name: "IX_Studies_AssetId",
                schema: "AssetsCRM",
                table: "Study",
                newName: "IX_Study_AssetId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetsOrders_AssetProjectId",
                schema: "AssetsCRM",
                table: "OrderAssets",
                newName: "IX_OrderAssets_AssetProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_AssetsOrders_AssetId_AssetProjectId",
                schema: "AssetsCRM",
                table: "OrderAssets",
                newName: "IX_OrderAssets_AssetId_AssetProjectId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Study",
                schema: "AssetsCRM",
                table: "Study",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetLocation",
                schema: "AssetsCRM",
                table: "AssetLocation",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Company",
                schema: "AssetsCRM",
                table: "Company",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderAssets",
                schema: "AssetsCRM",
                table: "OrderAssets",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Order",
                schema: "AssetsCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name_Ar = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    Name_En = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    Requirements = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    RequestSource = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    QuotationWordLink = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OrderCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DownPayment = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DownPaymentDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstimatedDeadline = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    FinalPaymentDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Order_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "AssetsCRM",
                        principalTable: "Company",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Order_CompanyId",
                schema: "AssetsCRM",
                table: "Order",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_AssetLocation_LocationId",
                schema: "AssetsCRM",
                table: "Assets",
                column: "LocationId",
                principalSchema: "AssetsCRM",
                principalTable: "AssetLocation",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Company_CompanyId",
                schema: "AssetsCRM",
                table: "Assets",
                column: "CompanyId",
                principalSchema: "AssetsCRM",
                principalTable: "Company",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Order_ProjectId",
                schema: "AssetsCRM",
                table: "Assets",
                column: "ProjectId",
                principalSchema: "AssetsCRM",
                principalTable: "Order",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderAssets_Assets_AssetId",
                schema: "AssetsCRM",
                table: "OrderAssets",
                column: "AssetId",
                principalSchema: "AssetsCRM",
                principalTable: "Assets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderAssets_Order_AssetProjectId",
                schema: "AssetsCRM",
                table: "OrderAssets",
                column: "AssetProjectId",
                principalSchema: "AssetsCRM",
                principalTable: "Order",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Study_Assets_AssetId",
                schema: "AssetsCRM",
                table: "Study",
                column: "AssetId",
                principalSchema: "AssetsCRM",
                principalTable: "Assets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_AssetLocation_LocationId",
                schema: "AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Company_CompanyId",
                schema: "AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Order_ProjectId",
                schema: "AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderAssets_Assets_AssetId",
                schema: "AssetsCRM",
                table: "OrderAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderAssets_Order_AssetProjectId",
                schema: "AssetsCRM",
                table: "OrderAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_Study_Assets_AssetId",
                schema: "AssetsCRM",
                table: "Study");

            migrationBuilder.DropTable(
                name: "Order",
                schema: "AssetsCRM");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Study",
                schema: "AssetsCRM",
                table: "Study");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderAssets",
                schema: "AssetsCRM",
                table: "OrderAssets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Company",
                schema: "AssetsCRM",
                table: "Company");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetLocation",
                schema: "AssetsCRM",
                table: "AssetLocation");

            migrationBuilder.EnsureSchema(
                name: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Tags",
                schema: "AssetsCRM",
                newName: "Tags",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Assets",
                schema: "AssetsCRM",
                newName: "Assets",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Study",
                schema: "AssetsCRM",
                newName: "Studies",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "OrderAssets",
                schema: "AssetsCRM",
                newName: "AssetsOrders",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "Company",
                schema: "AssetsCRM",
                newName: "Companies",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameTable(
                name: "AssetLocation",
                schema: "AssetsCRM",
                newName: "Locations",
                newSchema: "AssetsCRM");

            migrationBuilder.RenameIndex(
                name: "IX_Study_AssetId",
                schema: "AssetsCRM",
                table: "Studies",
                newName: "IX_Studies_AssetId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderAssets_AssetProjectId",
                schema: "AssetsCRM",
                table: "AssetsOrders",
                newName: "IX_AssetsOrders_AssetProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderAssets_AssetId_AssetProjectId",
                schema: "AssetsCRM",
                table: "AssetsOrders",
                newName: "IX_AssetsOrders_AssetId_AssetProjectId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Studies",
                schema: "AssetsCRM",
                table: "Studies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetsOrders",
                schema: "AssetsCRM",
                table: "AssetsOrders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Companies",
                schema: "AssetsCRM",
                table: "Companies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Locations",
                schema: "AssetsCRM",
                table: "Locations",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Projects",
                schema: "AssetsCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    DownPayment = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DownPaymentDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstimatedDeadline = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    FinalPaymentDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    OrderCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QuotationWordLink = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RequestSource = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Requirements = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    Name_Ar = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    Name_En = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "AssetsCRM",
                        principalTable: "Companies",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CompanyId",
                schema: "AssetsCRM",
                table: "Projects",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Companies_CompanyId",
                schema: "AssetsCRM",
                table: "Assets",
                column: "CompanyId",
                principalSchema: "AssetsCRM",
                principalTable: "Companies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Locations_LocationId",
                schema: "AssetsCRM",
                table: "Assets",
                column: "LocationId",
                principalSchema: "AssetsCRM",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Projects_ProjectId",
                schema: "AssetsCRM",
                table: "Assets",
                column: "ProjectId",
                principalSchema: "AssetsCRM",
                principalTable: "Projects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetsOrders_Assets_AssetId",
                schema: "AssetsCRM",
                table: "AssetsOrders",
                column: "AssetId",
                principalSchema: "AssetsCRM",
                principalTable: "Assets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetsOrders_Projects_AssetProjectId",
                schema: "AssetsCRM",
                table: "AssetsOrders",
                column: "AssetProjectId",
                principalSchema: "AssetsCRM",
                principalTable: "Projects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Studies_Assets_AssetId",
                schema: "AssetsCRM",
                table: "Studies",
                column: "AssetId",
                principalSchema: "AssetsCRM",
                principalTable: "Assets",
                principalColumn: "Id");
        }
    }
}
