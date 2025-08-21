using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TurboMartPOS.Models;
using Microsoft.EntityFrameworkCore;

namespace TurboMartPOS
{
    public partial class SalesReportForm : Form
    {
        private TurboMartContext context = new TurboMartContext();

        public SalesReportForm(string userRole)
        {
            InitializeComponent();

            // Only allow admin to see this form
            if (!string.Equals(userRole, "admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Access denied. Only admin can view sales reports.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            this.Load += SalesReportForm_Load;
        }

        private void SalesReportForm_Load(object sender, EventArgs e)
        {
            GenerateSalesReportForToday(); // <-- Add this line

            // Setup DataGridView columns and style
            dgvSalesReport.Columns.Clear();
            dgvSalesReport.Columns.Add("CustomerName", "Customer Name");
            dgvSalesReport.Columns.Add("ProductName", "Product Name");
            dgvSalesReport.Columns.Add("UnitPrice", "Unit Price");
            dgvSalesReport.Columns.Add("Quantity", "Quantity");
            dgvSalesReport.Columns.Add("SubTotal", "Sub Total");
            dgvSalesReport.Columns.Add("VAT", "Tax (13%)");
            dgvSalesReport.Columns.Add("Total", "Total");
            dgvSalesReport.Columns.Add("Payment", "Payment");
            dgvSalesReport.Columns.Add("Change", "Change");
            dgvSalesReport.Columns.Add("SaleDate", "Date");

            // Dark theme styling
            dgvSalesReport.EnableHeadersVisualStyles = false;
            dgvSalesReport.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvSalesReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSalesReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvSalesReport.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvSalesReport.DefaultCellStyle.ForeColor = Color.White;
            dgvSalesReport.DefaultCellStyle.SelectionBackColor = Color.DarkGoldenrod;
            dgvSalesReport.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvSalesReport.BackgroundColor = Color.Black;
            dgvSalesReport.GridColor = Color.Goldenrod;
            dgvSalesReport.RowHeadersVisible = false;
            dgvSalesReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSalesReport.MultiSelect = false;

            // Load data
            dgvSalesReport.Rows.Clear();
            var sales = context.Sales.Include(s => s.Product).ToList();
            decimal totalSales = 0;
            foreach (var sale in sales)
            {
                dgvSalesReport.Rows.Add(
                    sale.CustomerName,
                    sale.Product?.ProductName ?? "",
                    sale.UnitPrice.ToString("C2"),
                    sale.Quantity,
                    sale.SubTotal.ToString("C2"),
                    sale.VAT.ToString("C2"),
                    sale.Total.ToString("C2"),
                    sale.Payment.ToString("C2"),
                    sale.Change.ToString("C2"),
                    sale.SaleDate.ToString("yyyy-MM-dd HH:mm")
                );
                totalSales += sale.Total;
            }

            lblTotalSales.Text = $"Total Sales: {totalSales:C2}";

            MessageBox.Show(new TurboMartContext().Database.GetDbConnection().ConnectionString);
        }

        private void GenerateSalesReportForToday()
        {
            try
            {
                using (var context = new TurboMartContext())
                {
                    var today = DateTime.Today;
                    var tomorrow = today.AddDays(1);
                    var salesToday = context.Sales
                        .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow)
                        .ToList();

                    decimal totalSales = salesToday.Sum(s => s.Total);

                    var report = new SalesReport
                    {
                        GeneratedOn = DateTime.Now,
                        TotalSales = totalSales,
                        GeneratedBy = "admin"
                    };

                    context.SalesReports.Add(report);
                    context.SaveChanges();
                }
                MessageBox.Show("Report generated and saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            GenerateSalesReportForToday();
            MessageBox.Show("Sales report generated and saved to the database.");
        }

        private void SalesReportForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
