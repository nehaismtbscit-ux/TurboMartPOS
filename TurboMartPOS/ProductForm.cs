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
using System.Globalization;
namespace TurboMartPOS
{
    public partial class ProductForm : Form
    {
        private TurboMartContext context = new TurboMartContext();

        public ProductForm()
        {
            InitializeComponent();
            LoadProducts();
            this.FormClosing += ProductForm_FormClosing;


        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
             string.IsNullOrWhiteSpace(txtQuantity.Text) ||
            string.IsNullOrWhiteSpace(txtPrice.Text) ||
            string.IsNullOrWhiteSpace(txtStock.Text) ||
            !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter all fields correctly.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = new Product
            {
                ProductName = txtProductName.Text.Trim(),
                Quantity = txtQuantity.Text.Trim(),
                Price = price,
                Stock = txtStock.Text.Trim() 
            };

            context.Products.Add(product);
            context.SaveChanges();
            MessageBox.Show("Product added successfully!");
            LoadProducts();
            ClearFields();
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Try to get the selected ProductId
            if (!int.TryParse(dgvProducts.CurrentRow.Cells["ProductId"].Value.ToString(), out int id))
            {
                MessageBox.Show("Invalid product selection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var product = context.Products.Find(id);

            if (product != null)
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                    string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                    string.IsNullOrWhiteSpace(txtPrice.Text) ||
                    string.IsNullOrWhiteSpace(txtStock.Text))
                {
                    MessageBox.Show("Please fill in all fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate and update price
                if (!decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Invalid price. Please enter a numeric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Update product values
                product.ProductName = txtProductName.Text.Trim();
                product.Quantity = txtQuantity.Text.Trim();
                product.Price = price;
                product.Stock = txtStock.Text.Trim(); // Accepts values like "20kg"

                context.SaveChanges();

                MessageBox.Show("Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Product not found in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // ✅ Step 1: Ensure a row is selected
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Step 2: Confirm with user
            DialogResult confirmResult = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                // ✅ Step 3: Get Product ID and delete
                int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductId"].Value);
                var product = context.Products.Find(id);

                if (product != null)
                {
                    context.Products.Remove(product);
                    context.SaveChanges();

                    MessageBox.Show("Product deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Product not found in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadProducts()
        {
            dgvProducts.BackgroundColor = Color.Black;
            dgvProducts.ForeColor = Color.White;
            dgvProducts.GridColor = Color.DimGray;

            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvProducts.DefaultCellStyle.BackColor = Color.Black;
            dgvProducts.DefaultCellStyle.ForeColor = Color.White;

            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvProducts.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvProducts.DefaultCellStyle.ForeColor = Color.White;
            dgvProducts.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.DarkGoldenrod;
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvProducts.BackgroundColor = Color.Black;
            dgvProducts.GridColor = Color.Goldenrod;

            dgvProducts.RowHeadersVisible = false;

            var products = context.Products.Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.Quantity,
                p.Price,
                p.Stock
            }).ToList();

            dgvProducts.DataSource = products;
            var usCulture = new CultureInfo("en-US");
            dgvProducts.Columns["Price"].DefaultCellStyle.FormatProvider = usCulture;
            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "C2";


        }
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                txtProductName.Text = dgvProducts.CurrentRow.Cells["ProductName"].Value.ToString();
                txtQuantity.Text = dgvProducts.CurrentRow.Cells["Quantity"].Value.ToString();
                txtPrice.Text = dgvProducts.CurrentRow.Cells["Price"].Value.ToString();
                txtStock.Text = dgvProducts.CurrentRow.Cells["Stock"].Value.ToString();
            }
        }
        private void ClearFields()
        {
            txtProductName.Text = "";
            txtQuantity.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
        }
        private void ProductForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Thank you for updating the product list, Admin! 🙏\n\nDo you want to exit the Product Management screen?",
                "Exit Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true; // prevent the form from closing
            }
        }
    }
}
