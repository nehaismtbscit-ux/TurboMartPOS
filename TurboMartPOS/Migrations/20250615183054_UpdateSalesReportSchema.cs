using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TurboMartPOS.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSalesReportSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalesReportDetails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesReportDetails",
                columns: table => new
                {
                    SalesReportId = table.Column<int>(type: "int", nullable: false),
                    SaleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesReportDetails", x => new { x.SalesReportId, x.SaleId });
                    table.ForeignKey(
                        name: "FK_SalesReportDetails_SalesReports_SalesReportId",
                        column: x => x.SalesReportId,
                        principalTable: "SalesReports",
                        principalColumn: "SalesReportId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SalesReportDetails_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "SaleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesReportDetails_SaleId",
                table: "SalesReportDetails",
                column: "SaleId");
        }
    }
}
