using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyCrm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorContractEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MonthlyRentAmount",
                schema: "PropertyCRM",
                table: "Contracts",
                newName: "Insurance");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                schema: "PropertyCRM",
                table: "Contracts",
                newName: "ContractSignDate");

            migrationBuilder.RenameColumn(
                name: "DailyRentAmount",
                schema: "PropertyCRM",
                table: "Contracts",
                newName: "ContractCost");

            migrationBuilder.AddColumn<int>(
                name: "AnnualIncreament",
                schema: "PropertyCRM",
                table: "Contracts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Duration",
                schema: "PropertyCRM",
                table: "Contracts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnnualIncreament",
                schema: "PropertyCRM",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "Duration",
                schema: "PropertyCRM",
                table: "Contracts");

            migrationBuilder.RenameColumn(
                name: "Insurance",
                schema: "PropertyCRM",
                table: "Contracts",
                newName: "MonthlyRentAmount");

            migrationBuilder.RenameColumn(
                name: "ContractSignDate",
                schema: "PropertyCRM",
                table: "Contracts",
                newName: "EndDate");

            migrationBuilder.RenameColumn(
                name: "ContractCost",
                schema: "PropertyCRM",
                table: "Contracts",
                newName: "DailyRentAmount");
        }
    }
}
