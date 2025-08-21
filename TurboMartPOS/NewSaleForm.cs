using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TurboMartPOS.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using System.Globalization;

namespace TurboMartPOS
{
   

    public partial class NewSaleForm : Form
    {
        private TurboMartContext context = new TurboMartContext();
        private readonly CultureInfo usCulture = new CultureInfo("en-US");



        // Helper struct for parsed quantity
        private struct ParsedQuantity
        {
            public decimal Value;
            public string Unit;
        }

        public NewSaleForm()
        {
            InitializeComponent();
            cmbProductName.SelectedIndexChanged += cmbProductName_SelectedIndexChanged;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void NewSaleForm_Load(object sender, EventArgs e)
        {
            dgvSales.Columns.Clear();
            dgvSales.Columns.Add("CustomerName", "Customer Name");
            dgvSales.Columns.Add("ProductName", "Product Name");
            dgvSales.Columns.Add("UnitPrice", "Unit Price");
            dgvSales.Columns.Add("Quantity", "Quantity");
            dgvSales.Columns.Add("SubTotal", "Sub Total");
            dgvSales.Columns.Add("VAT", "Tax (13%)");
            dgvSales.Columns.Add("Total", "Total");
            dgvSales.Columns.Add("Payment", "Payment");
            dgvSales.Columns.Add("Change", "Change");

            // Optional styling (dark theme)
            dgvSales.EnableHeadersVisualStyles = false;
            dgvSales.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvSales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSales.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvSales.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvSales.DefaultCellStyle.ForeColor = Color.White;
            dgvSales.DefaultCellStyle.SelectionBackColor = Color.DarkGoldenrod;
            dgvSales.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvSales.BackgroundColor = Color.Black;
            dgvSales.GridColor = Color.Goldenrod;
            dgvSales.RowHeadersVisible = false;

            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.MultiSelect = false;

            // Load product combo box
            using (var context = new TurboMartContext())
            {
                var products = context.Products.ToList();
                cmbProductName.DataSource = products;
                cmbProductName.DisplayMember = "ProductName";
                cmbProductName.ValueMember = "ProductId";
                cmbProductName.SelectedIndex = -1;
            }
            LoadSalesFromDatabase(); // Show past sales from DB

        }

        private void LoadSalesFromDatabase()
        {
            try
            {
                dgvSales.Rows.Clear();
                var sales = context.Sales.Include(s => s.Product).ToList();
                foreach (var sale in sales)
                {
                    dgvSales.Rows.Add(
                        sale.CustomerName,
                        sale.Product?.ProductName ?? "",
                       sale.UnitPrice.ToString("C2", usCulture),
                        sale.Quantity.ToString(), // Now a string with value and unit
                        sale.SubTotal.ToString("C2", usCulture),
                        sale.VAT.ToString("C2", usCulture),
                        (sale.SubTotal + sale.VAT).ToString("C2"),
                        (sale.SubTotal + sale.VAT).ToString("C2", usCulture),
                        "",  // Payment column placeholder
                        ""   // Change column placeholder
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales: " + ex.Message);
            }
        }

        private void cmbProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProductName.SelectedItem is Product selectedProduct)
            {
                // Fetch the latest product info from the database (optional, for up-to-date data)
                var product = context.Products
                    .FirstOrDefault(p => p.ProductId == selectedProduct.ProductId);

                if (product != null)
                {
                    // Determine the product's base unit (e.g., "kg", "l", "bottle", "bar")
                    string baseUnit = GetProductBaseUnit(product.Quantity);

                    // Parse the product's quantity to get the numeric value and unit
                    var parsed = ParseToBaseUnit(product.Quantity);

                    // Calculate price per base unit (e.g., per kg, per l, per bottle, per bar)
                    decimal pricePerBaseUnit = 0;
                    if (parsed.Value > 0)
                    {
                        pricePerBaseUnit = product.Price / parsed.Value;
                    }

                    txtUnitPrice.Text = pricePerBaseUnit.ToString("F2");
                }
                else
                {
                    txtUnitPrice.Text = "";
                }
            }
            else
            {
                txtUnitPrice.Text = "";
            }
            txtQuantity.Text = string.Empty;
        }

        // Generalized quantity parser
        private ParsedQuantity ParseToBaseUnit(string input)
        {
            input = input.ToLower().Replace(" ", "");
            var match = Regex.Match(input, @"^([\d\.]+)([a-z]*)$");
            if (!match.Success)
                throw new Exception("Invalid unit format");

            decimal number = decimal.Parse(match.Groups[1].Value);
            string unit = match.Groups[2].Value;

            // Normalize units
            if (unit == "kg" || unit == "g" || unit == "gm")
            {
                if (unit == "kg")
                    return new ParsedQuantity { Value = number, Unit = "kg" };
                if (unit == "g" || unit == "gm")
                    return new ParsedQuantity { Value = number / 1000m, Unit = "kg" }; // convert to kg
            }
            else if (unit == "l" || unit == "ml")
            {
                if (unit == "l")
                    return new ParsedQuantity { Value = number, Unit = "l" };
                if (unit == "ml")
                    return new ParsedQuantity { Value = number / 1000m, Unit = "l" }; // convert to l
            }
            else if (unit == "bottle" || unit == "bottles")
            {
                return new ParsedQuantity { Value = number, Unit = "bottle" };
            }
            else if (unit == "bar" || unit == "bars")
            {
                return new ParsedQuantity { Value = number, Unit = "bar" };
            }
            else if (unit == "dozen" || unit == "dozens")
            {
                return new ParsedQuantity { Value = number, Unit = "dozen" };
            }
            else if (unit == "packet" || unit == "packets")
            {
                return new ParsedQuantity { Value = number, Unit = "packet" };
            }
            else if (string.IsNullOrEmpty(unit))
            {
                // If no unit, treat as count (e.g., 1, 2, 3)
                return new ParsedQuantity { Value = number, Unit = "pcs" };
            }

            throw new Exception("Unsupported or invalid unit");
        }

        // Helper to get the base unit from a product's quantity string
        private string GetProductBaseUnit(string quantity)
        {
            quantity = quantity.ToLower().Trim();
            if (quantity.Contains("kg") || quantity.Contains("g") || quantity.Contains("gm"))
                return "kg";
            if (quantity.Contains("l") || quantity.Contains("ml"))
                return "l";
            if (quantity.Contains("bottle"))
                return "bottle";
            if (quantity.Contains("bar"))
                return "bar";
            return "pcs";
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            var selectedProduct = cmbProductName.SelectedItem as Product;

            if (selectedProduct == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
                return;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter the customer name.", "Input Error");
                return;
            }
            if (cmbProductName.SelectedItem is not Product selectedProduct ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please select a product and enter quantity.", "Input Error");
                return;
            }

            try
            {
                // 1. Get unit price from product (already in txtUnitPrice)
                if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out decimal unitPrice))
                {
                    MessageBox.Show("Unit price is not valid.", "Input Error");
                    return;
                }

                // 2. Parse product's base unit
                string productBaseUnit = GetProductBaseUnit(selectedProduct.Quantity);

                // 3. Parse entered quantity (e.g., "2kg", "3l", "1bottle", "5bar", "2")
                ParsedQuantity enteredQty;
                try
                {
                    enteredQty = ParseToBaseUnit(txtQuantity.Text.Trim());
                    if (enteredQty.Value <= 0)
                    {
                        MessageBox.Show("Please enter a valid quantity (e.g., 2kg, 1l, 3bottle, 5bar, 2).", "Input Error");
                        return;
                    }
                }
                catch
                {
                    MessageBox.Show("Please enter a valid quantity (e.g., 2kg, 1l, 3bottle, 5bar, 2).", "Input Error");
                    return;
                }

                // 4. Validate unit matches product's base unit
                if (enteredQty.Unit != productBaseUnit)
                {
                    MessageBox.Show($"Please enter quantity in {productBaseUnit} (e.g., 2{productBaseUnit}).", "Input Error");
                    return;
                }

                // 5. Calculate subtotal, tax, total
                decimal subTotal = unitPrice * enteredQty.Value;
                decimal tax = subTotal * 0.13m;
                decimal total = subTotal + tax;

                // 6. Get payment from user
                if (!decimal.TryParse(txtPayment.Text.Trim(), out decimal payment) || payment < total)
                {
                    MessageBox.Show("Please enter a valid payment amount (must be >= total).", "Input Error");
                    return;
                }
                decimal change = payment - total;

                // 7. Add to DataGridView (show quantity with unit)
                dgvSales.Rows.Add(
                     txtCustomerName.Text.Trim(),
                     selectedProduct.ProductName,
                     unitPrice.ToString("C2", usCulture),
                     $"{enteredQty.Value} {enteredQty.Unit}",
                     subTotal.ToString("C2", usCulture),
                     tax.ToString("C2", usCulture),
                     total.ToString("C2", usCulture),
                     payment.ToString("C2", usCulture),
                     change.ToString("C2", usCulture)               // Change
                );

                // 8. Save to database (store value and unit as string)
                var sale = new Sale
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    ProductId = selectedProduct.ProductId, // Use ProductId, not ProductName
                    UnitPrice = unitPrice,
                    Quantity = $"{enteredQty.Value} {enteredQty.Unit}", // Store as string
                    SubTotal = subTotal,
                    VAT = tax,
                    Total = total,
                    Payment = payment,
                    Change = change,
                    SaleDate = DateTime.Now
                };

                context.Sales.Add(sale);
                context.SaveChanges();

                MessageBox.Show("Sale saved to database!", "Success");

                // Optionally clear inputs
                txtQuantity.Clear();
                txtPayment.Clear();
                cmbProductName.SelectedIndex = -1;
                txtUnitPrice.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input.\n" + ex.Message, "Format Error");
            }
        }

        private void btnProcessSale_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvSales.Rows)
                {
                    if (row.IsNewRow) continue; // Skip the new row placeholder

                    var customerName = row.Cells["CustomerName"].Value?.ToString();
                    var productName = row.Cells["ProductName"].Value?.ToString();
                    var quantityStr = row.Cells["Quantity"].Value?.ToString();
                    var unitPriceStr = row.Cells["UnitPrice"].Value?.ToString();
                    var subTotalStr = row.Cells["SubTotal"].Value?.ToString();
                    var vatStr = row.Cells["VAT"].Value?.ToString();
                    var totalStr = row.Cells["Total"].Value?.ToString();

                    var product = context.Products.FirstOrDefault(p => p.ProductName == productName);
                    if (product == null) continue;

                    var sale = new Sale
                    {
                        CustomerName = customerName,
                        ProductId = product.ProductId,
                        Quantity = quantityStr, // Store as string with value and unit
                        UnitPrice = decimal.Parse(unitPriceStr),
                        SubTotal = decimal.Parse(subTotalStr),
                        VAT = decimal.Parse(vatStr),
                        Total = decimal.Parse(totalStr)
                    };

                    context.Sales.Add(sale);
                    context.SaveChanges();
                    MessageBox.Show("All sales saved to database!");

                    LoadSalesFromDatabase(); // 🔁 Refresh dgvSales with DB data
                    context.SaveChanges();
                    MessageBox.Show("All sales saved to database!");

                    txtCustomerName.Clear();
                    txtQuantity.Clear();
                    dgvSales.Rows.Clear();         // Optional if not calling LoadSalesFromDatabase
                    LoadSalesFromDatabase();       // ✅ Show database entries
                }

                context.SaveChanges();
                MessageBox.Show("All sales saved to database!");
                dgvSales.Rows.Clear();
                txtCustomerName.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing sale: " + ex.Message);
            }
        }

        private void dgvSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvSales_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {

        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            PrintSelectedCustomerReceipt();
        }

        private void ShowReceiptInBox()
        {
            if (dgvSales.Rows.Count == 0)
            {
                MessageBox.Show("No sales to print.");
                return;
            }

            StringBuilder receiptBuilder = new StringBuilder();
            receiptBuilder.AppendLine("TurboMart POS");
            receiptBuilder.AppendLine("-------------------------------");
            receiptBuilder.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}");
            receiptBuilder.AppendLine();

            foreach (DataGridViewRow row in dgvSales.Rows)
            {
                if (row.IsNewRow) continue;

                string customer = row.Cells["CustomerName"].Value?.ToString();
                string product = row.Cells["ProductName"].Value?.ToString();
                string unitPrice = row.Cells["UnitPrice"].Value?.ToString();
                string quantity = row.Cells["Quantity"].Value?.ToString();
                string subTotal = row.Cells["SubTotal"].Value?.ToString();
                string vat = row.Cells["VAT"].Value?.ToString();
                string total = row.Cells["Total"].Value?.ToString();
                string payment = row.Cells["Payment"].Value?.ToString();
                string change = row.Cells["Change"].Value?.ToString();

                // Fetch SaleDate from DB for this sale (match on all fields for best effort)
                var sale = context.Sales
                    .OrderByDescending(s => s.SaleDate)
                    .FirstOrDefault(s =>
                        s.CustomerName == customer &&
                        s.UnitPrice.ToString("C2") == unitPrice &&
                        s.Quantity == quantity &&
                        s.Total.ToString("C2") == total
                    );
                string saleDate = sale != null ? sale.SaleDate.ToString("yyyy-MM-dd HH:mm") : DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                receiptBuilder.AppendLine($"Date: {saleDate}");
                receiptBuilder.AppendLine($"Customer: {customer}");
                receiptBuilder.AppendLine($"Product: {product}");
                receiptBuilder.AppendLine($"Unit Price: {unitPrice}");
                receiptBuilder.AppendLine($"Quantity: {quantity}");
                receiptBuilder.AppendLine($"SubTotal: {decimal.Parse(subTotal).ToString("C2", usCulture)}");
                receiptBuilder.AppendLine($"Tax (13%): {decimal.Parse(vat).ToString("C2", usCulture)}");
                receiptBuilder.AppendLine($"Total: {decimal.Parse(total).ToString("C2", usCulture)}");
                receiptBuilder.AppendLine($"Payment: {decimal.Parse(payment).ToString("C2", usCulture)}");
                receiptBuilder.AppendLine($"Change: {decimal.Parse(change).ToString("C2", usCulture)}");
                receiptBuilder.AppendLine("-----------------------------------");
            }

            rtbReceipt.BackColor = Color.Black;
            rtbReceipt.ForeColor = Color.White; // Make text visible on black
            rtbReceipt.Font = new Font("Consolas", 11, FontStyle.Regular);
            rtbReceipt.Text = receiptBuilder.ToString();

            // Center align the text
            rtbReceipt.SelectAll();
            rtbReceipt.SelectionAlignment = HorizontalAlignment.Center;
            rtbReceipt.DeselectAll();
        }

        private void ShowLatestReceiptFromDb()
        {
            // Fetch the latest sale with product info
            var latestSale = context.Sales
                .Include(s => s.Product)
                .OrderByDescending(s => s.SaleDate)
                .FirstOrDefault();

            if (latestSale == null)
            {
                MessageBox.Show("No sales found in the database.");
                return;
            }

            // Set RichTextBox dark mode styling
            rtbReceipt.BackColor = Color.Black;
            rtbReceipt.ForeColor = Color.White; // Make text visible on black
            rtbReceipt.Font = new Font("Consolas", 11, FontStyle.Regular);
            rtbReceipt = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 10),
                BackColor = Color.Black,
                ForeColor = Color.Gold
            };

            StringBuilder receiptBuilder = new StringBuilder();
            receiptBuilder.AppendLine("TurboMart POS");
            receiptBuilder.AppendLine("-------------------------------");
            receiptBuilder.AppendLine($"Date: {latestSale.SaleDate:yyyy-MM-dd HH:mm}");
            receiptBuilder.AppendLine();
            receiptBuilder.AppendLine($"Customer: {latestSale.CustomerName}");
            receiptBuilder.AppendLine();
            receiptBuilder.AppendLine("Product         Qty     Price    Total");
            receiptBuilder.AppendLine("---------------------------------------");

            // Product info
            string product = latestSale.Product?.ProductName ?? "";
            string qty = latestSale.Quantity.ToString();
            string price = latestSale.UnitPrice.ToString("C2", usCulture);
            string total = latestSale.Total.ToString("C2", usCulture);

            receiptBuilder.AppendLine($"{product,-15} {qty,6} {price,8} {total,8}");

            receiptBuilder.AppendLine("---------------------------------------");
            receiptBuilder.AppendLine($"Subtotal:      {latestSale.SubTotal.ToString("C2", usCulture),15}");
            receiptBuilder.AppendLine($"VAT (13%):     {latestSale.VAT.ToString("C2", usCulture),15}");
            receiptBuilder.AppendLine($"Grand Total:   {latestSale.Total.ToString("C2", usCulture),15}");
            receiptBuilder.AppendLine("---------------------------------------");
            receiptBuilder.AppendLine("Thank you for shopping!");

            rtbReceipt.Text = receiptBuilder.ToString();
        }

        private void FetchSaleById(int someSaleId)
        {
            var sale = context.Sales
                .Include(s => s.Product)
                .Where(s => s.SaleId == someSaleId)
                .FirstOrDefault();
        }

        private void PrintSelectedCustomerReceipt()
        {

            if (dgvSales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer row in the table.");
                return;
            }

            var usCulture = new CultureInfo("en-US"); // Ensure $ formatting
            var row = dgvSales.SelectedRows[0];

            // Extract cell values
            string customerName = row.Cells["CustomerName"].Value?.ToString();
            string productName = row.Cells["ProductName"].Value?.ToString();
            string unitPrice = row.Cells["UnitPrice"].Value?.ToString();
            string quantity = row.Cells["Quantity"].Value?.ToString();
            string subTotal = row.Cells["SubTotal"].Value?.ToString();
            string vat = row.Cells["VAT"].Value?.ToString();
            string total = row.Cells["Total"].Value?.ToString();
            string payment = row.Cells["Payment"].Value?.ToString();
            string change = row.Cells["Change"].Value?.ToString();

            // Convert safely to decimals
            decimal unitPriceVal = decimal.TryParse(unitPrice, NumberStyles.Currency, usCulture, out var up) ? up : 0;
            decimal subTotalVal = decimal.TryParse(subTotal, NumberStyles.Currency, usCulture, out var st) ? st : 0;
            decimal vatVal = decimal.TryParse(vat, NumberStyles.Currency, usCulture, out var v) ? v : 0;
            decimal totalVal = decimal.TryParse(total, NumberStyles.Currency, usCulture, out var t) ? t : 0;
            decimal paymentVal = decimal.TryParse(payment, NumberStyles.Currency, usCulture, out var p) ? p : 0;
            decimal changeVal = decimal.TryParse(change, NumberStyles.Currency, usCulture, out var c) ? c : 0;

            string saleDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            // Build receipt with padding
            StringBuilder receiptBuilder = new StringBuilder();
            receiptBuilder.AppendLine("       TurboMart POS");
            receiptBuilder.AppendLine("    ------------------------");
            receiptBuilder.AppendLine($"Date:         {saleDate}");
            receiptBuilder.AppendLine($"Customer:     {customerName}");
            receiptBuilder.AppendLine($"Product:      {productName}");
            receiptBuilder.AppendLine($"Unit Price:   {unitPriceVal.ToString("C2", usCulture).PadLeft(10)}");
            receiptBuilder.AppendLine($"Quantity:     {quantity.PadLeft(10)}");
            receiptBuilder.AppendLine($"Sub Total:    {subTotalVal.ToString("C2", usCulture).PadLeft(10)}");
            receiptBuilder.AppendLine($"Tax (13%):    {vatVal.ToString("C2", usCulture).PadLeft(10)}");
            receiptBuilder.AppendLine($"Total:        {totalVal.ToString("C2", usCulture).PadLeft(10)}");
            receiptBuilder.AppendLine($"Payment:      {paymentVal.ToString("C2", usCulture).PadLeft(10)}");
            receiptBuilder.AppendLine($"Change:       {changeVal.ToString("C2", usCulture).PadLeft(10)}");
            receiptBuilder.AppendLine("    ------------------------");
            receiptBuilder.AppendLine("    Thank you for shopping!");

            // Format output in receipt box
            rtbReceipt.BackColor = Color.Black;
            rtbReceipt.ForeColor = Color.White;
            rtbReceipt.Font = new Font("Consolas", 11, FontStyle.Regular);
            rtbReceipt.Text = receiptBuilder.ToString();

            rtbReceipt.SelectAll();
            rtbReceipt.SelectionAlignment = HorizontalAlignment.Center;
            rtbReceipt.DeselectAll();

        }
    }
}
