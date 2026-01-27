using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetsCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadeCycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Locations_LocationId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Projects_ProjectId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.AddColumn<decimal>(
                name: "DownPayment",
                schema: " AssetsCRM",
                table: "Projects",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DownPaymentDate",
                schema: " AssetsCRM",
                table: "Projects",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EstimatedDeadline",
                schema: " AssetsCRM",
                table: "Projects",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FinalPaymentDate",
                schema: " AssetsCRM",
                table: "Projects",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalPrice",
                schema: " AssetsCRM",
                table: "Projects",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: " AssetsCRM",
                table: "Projects",
                type: "nvarchar(1500)",
                maxLength: 1500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderCode",
                schema: " AssetsCRM",
                table: "Projects",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuotationWordLink",
                schema: " AssetsCRM",
                table: "Projects",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestSource",
                schema: " AssetsCRM",
                table: "Projects",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Requirements",
                schema: " AssetsCRM",
                table: "Projects",
                type: "nvarchar(1500)",
                maxLength: 1500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: " AssetsCRM",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                schema: " AssetsCRM",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name_En",
                schema: " AssetsCRM",
                table: "Locations",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(70)",
                oldMaxLength: 70,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name_Ar",
                schema: " AssetsCRM",
                table: "Locations",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(70)",
                oldMaxLength: 70,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                schema: " AssetsCRM",
                table: "Locations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Logo",
                schema: " AssetsCRM",
                table: "Companies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CommercialRegister",
                schema: " AssetsCRM",
                table: "Companies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Mail",
                schema: " AssetsCRM",
                table: "Companies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: " AssetsCRM",
                table: "Companies",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                schema: " AssetsCRM",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxCard",
                schema: " AssetsCRM",
                table: "Companies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxNumber",
                schema: " AssetsCRM",
                table: "Companies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                schema: " AssetsCRM",
                table: "Assets",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastStudyId",
                schema: " AssetsCRM",
                table: "Assets",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                schema: " AssetsCRM",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AssetsOrders",
                schema: " AssetsCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssetProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetsOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetsOrders_Assets_AssetId",
                        column: x => x.AssetId,
                        principalSchema: " AssetsCRM",
                        principalTable: "Assets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetsOrders_Projects_AssetProjectId",
                        column: x => x.AssetProjectId,
                        principalSchema: " AssetsCRM",
                        principalTable: "Projects",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Studies",
                schema: " AssetsCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name_Ar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Name_En = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Date = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EvaluatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EvaluatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RenatlValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FinalReport = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IRR = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AssetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    AssetReports = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Studies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Studies_Assets_AssetId",
                        column: x => x.AssetId,
                        principalSchema: " AssetsCRM",
                        principalTable: "Assets",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                schema: " AssetsCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name_Ar = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Name_En = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Assets_CompanyId",
                schema: " AssetsCRM",
                table: "Assets",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetsOrders_AssetId_AssetProjectId",
                schema: " AssetsCRM",
                table: "AssetsOrders",
                columns: new[] { "AssetId", "AssetProjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssetsOrders_AssetProjectId",
                schema: " AssetsCRM",
                table: "AssetsOrders",
                column: "AssetProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Studies_AssetId",
                schema: " AssetsCRM",
                table: "Studies",
                column: "AssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Assets",
                column: "CompanyId",
                principalSchema: " AssetsCRM",
                principalTable: "Companies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Locations_LocationId",
                schema: " AssetsCRM",
                table: "Assets",
                column: "LocationId",
                principalSchema: " AssetsCRM",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Projects_ProjectId",
                schema: " AssetsCRM",
                table: "Assets",
                column: "ProjectId",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Locations_LocationId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Assets_Projects_ProjectId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropTable(
                name: "AssetsOrders",
                schema: " AssetsCRM");

            migrationBuilder.DropTable(
                name: "Studies",
                schema: " AssetsCRM");

            migrationBuilder.DropTable(
                name: "Tags",
                schema: " AssetsCRM");

            migrationBuilder.DropIndex(
                name: "IX_Assets_CompanyId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "DownPayment",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "DownPaymentDate",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "EstimatedDeadline",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "FinalPaymentDate",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "FinalPrice",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "OrderCode",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "QuotationWordLink",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "RequestSource",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Requirements",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Tags",
                schema: " AssetsCRM",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Tags",
                schema: " AssetsCRM",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "CommercialRegister",
                schema: " AssetsCRM",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "Mail",
                schema: " AssetsCRM",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: " AssetsCRM",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "Tags",
                schema: " AssetsCRM",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TaxCard",
                schema: " AssetsCRM",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TaxNumber",
                schema: " AssetsCRM",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "LastStudyId",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "Tags",
                schema: " AssetsCRM",
                table: "Assets");

            migrationBuilder.AlterColumn<string>(
                name: "Name_En",
                schema: " AssetsCRM",
                table: "Locations",
                type: "nvarchar(70)",
                maxLength: 70,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name_Ar",
                schema: " AssetsCRM",
                table: "Locations",
                type: "nvarchar(70)",
                maxLength: 70,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Logo",
                schema: " AssetsCRM",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Locations_LocationId",
                schema: " AssetsCRM",
                table: "Assets",
                column: "LocationId",
                principalSchema: " AssetsCRM",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assets_Projects_ProjectId",
                schema: " AssetsCRM",
                table: "Assets",
                column: "ProjectId",
                principalSchema: " AssetsCRM",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Companies_CompanyId",
                schema: " AssetsCRM",
                table: "Projects",
                column: "CompanyId",
                principalSchema: " AssetsCRM",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
