using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenterDurationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RentalDurationId",
                schema: "PropertyCRM",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RentalDuration",
                schema: "PropertyCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Months = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_RentalDuration", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyRentalDuration",
                schema: "PropertyCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RentalDurationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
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
                    table.PrimaryKey("PK_PropertyRentalDuration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyRentalDuration_Property_PropertyId",
                        column: x => x.PropertyId,
                        principalSchema: "PropertyCRM",
                        principalTable: "Property",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PropertyRentalDuration_RentalDuration_RentalDurationId",
                        column: x => x.RentalDurationId,
                        principalSchema: "PropertyCRM",
                        principalTable: "RentalDuration",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_RentalDurationId",
                schema: "PropertyCRM",
                table: "Contracts",
                column: "RentalDurationId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRentalDuration_PropertyId_RentalDurationId",
                schema: "PropertyCRM",
                table: "PropertyRentalDuration",
                columns: new[] { "PropertyId", "RentalDurationId" },
                unique: true,
                filter: "[PropertyId] IS NOT NULL AND [RentalDurationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRentalDuration_RentalDurationId",
                schema: "PropertyCRM",
                table: "PropertyRentalDuration",
                column: "RentalDurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_RentalDuration_RentalDurationId",
                schema: "PropertyCRM",
                table: "Contracts",
                column: "RentalDurationId",
                principalSchema: "PropertyCRM",
                principalTable: "RentalDuration",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_RentalDuration_RentalDurationId",
                schema: "PropertyCRM",
                table: "Contracts");

            migrationBuilder.DropTable(
                name: "PropertyRentalDuration",
                schema: "PropertyCRM");

            migrationBuilder.DropTable(
                name: "RentalDuration",
                schema: "PropertyCRM");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_RentalDurationId",
                schema: "PropertyCRM",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "RentalDurationId",
                schema: "PropertyCRM",
                table: "Contracts");
        }
    }
}
