using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TurboMartPOS.Migrations
{
    /// <inheritdoc />
    public partial class AddGeneratedByToSalesReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GeneratedBy",
                table: "SalesReports",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GeneratedBy",
                table: "SalesReports");
        }
    }
}
