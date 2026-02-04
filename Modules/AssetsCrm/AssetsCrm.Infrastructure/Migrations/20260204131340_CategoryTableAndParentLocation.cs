using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CategoryTableAndParentLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name_Ar",
                schema: "PropertyCRM",
                table: "Renter");

            migrationBuilder.DropColumn(
                name: "Name_En",
                schema: "PropertyCRM",
                table: "Renter");

            migrationBuilder.DropColumn(
                name: "Category",
                schema: "PropertyCRM",
                table: "Property");

            migrationBuilder.DropColumn(
                name: "stringLocation",
                schema: "PropertyCRM",
                table: "Property");

            migrationBuilder.DropColumn(
                name: "Name_Ar",
                schema: "PropertyCRM",
                table: "Owner");

            migrationBuilder.DropColumn(
                name: "Name_En",
                schema: "PropertyCRM",
                table: "Owner");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "PropertyCRM",
                table: "Renter",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                schema: "PropertyCRM",
                table: "Property",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "PropertyCRM",
                table: "Owner",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentLocationId",
                schema: "PropertyCRM",
                table: "Location",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Category",
                schema: "PropertyCRM",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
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
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Property_CategoryId",
                schema: "PropertyCRM",
                table: "Property",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Location_ParentLocationId",
                schema: "PropertyCRM",
                table: "Location",
                column: "ParentLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Location_Location_ParentLocationId",
                schema: "PropertyCRM",
                table: "Location",
                column: "ParentLocationId",
                principalSchema: "PropertyCRM",
                principalTable: "Location",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Property_Category_CategoryId",
                schema: "PropertyCRM",
                table: "Property",
                column: "CategoryId",
                principalSchema: "PropertyCRM",
                principalTable: "Category",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Location_Location_ParentLocationId",
                schema: "PropertyCRM",
                table: "Location");

            migrationBuilder.DropForeignKey(
                name: "FK_Property_Category_CategoryId",
                schema: "PropertyCRM",
                table: "Property");

            migrationBuilder.DropTable(
                name: "Category",
                schema: "PropertyCRM");

            migrationBuilder.DropIndex(
                name: "IX_Property_CategoryId",
                schema: "PropertyCRM",
                table: "Property");

            migrationBuilder.DropIndex(
                name: "IX_Location_ParentLocationId",
                schema: "PropertyCRM",
                table: "Location");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "PropertyCRM",
                table: "Renter");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                schema: "PropertyCRM",
                table: "Property");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "PropertyCRM",
                table: "Owner");

            migrationBuilder.DropColumn(
                name: "ParentLocationId",
                schema: "PropertyCRM",
                table: "Location");

            migrationBuilder.AddColumn<string>(
                name: "Name_Ar",
                schema: "PropertyCRM",
                table: "Renter",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name_En",
                schema: "PropertyCRM",
                table: "Renter",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Category",
                schema: "PropertyCRM",
                table: "Property",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "stringLocation",
                schema: "PropertyCRM",
                table: "Property",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name_Ar",
                schema: "PropertyCRM",
                table: "Owner",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name_En",
                schema: "PropertyCRM",
                table: "Owner",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }
    }
}
