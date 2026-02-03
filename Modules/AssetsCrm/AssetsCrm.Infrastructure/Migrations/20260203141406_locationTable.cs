using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class locationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Location",
                schema: "PropertyCRM",
                table: "Property",
                newName: "stringLocation");

            migrationBuilder.AddColumn<Guid>(
                name: "LocationId",
                schema: "PropertyCRM",
                table: "Property",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Location",
                schema: "PropertyCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name_Ar = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    Name_En = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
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
                    table.PrimaryKey("PK_Location", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Property_LocationId",
                schema: "PropertyCRM",
                table: "Property",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Property_Location_LocationId",
                schema: "PropertyCRM",
                table: "Property",
                column: "LocationId",
                principalSchema: "PropertyCRM",
                principalTable: "Location",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Property_Location_LocationId",
                schema: "PropertyCRM",
                table: "Property");

            migrationBuilder.DropTable(
                name: "Location",
                schema: "PropertyCRM");

            migrationBuilder.DropIndex(
                name: "IX_Property_LocationId",
                schema: "PropertyCRM",
                table: "Property");

            migrationBuilder.DropColumn(
                name: "LocationId",
                schema: "PropertyCRM",
                table: "Property");

            migrationBuilder.RenameColumn(
                name: "stringLocation",
                schema: "PropertyCRM",
                table: "Property",
                newName: "Location");
        }
    }
}
