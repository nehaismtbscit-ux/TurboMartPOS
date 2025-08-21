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
using TurboMartPOS; // This is your project namespace


namespace TurboMartPOS
{
    public partial class MainForm : Form
    {

        private string role;

        public MainForm(string role)
        {
            InitializeComponent();
            this.role = role; // <-- Add this line!
            MessageBox.Show($"Welcome {role}! (Length: {role.Length})", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (!string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("NOT ADMIN");
            }
            else
            {
                MessageBox.Show("ADMIN DETECTED");
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }


        private void btnProduct_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
        }

        private void btnReciepts_Click(object sender, EventArgs e)
        {
           
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            if (!string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Access denied. Only admin can view sales reports.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var reportForm = new SalesReportForm(role);
            reportForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            using (Logoutform logoutForm = new Logoutform())
            {
                var result = logoutForm.ShowDialog();

                if (result == DialogResult.Yes)
                {
                    // ✅ User confirmed logout
                    this.Hide();
                    LoginForm loginForm = new LoginForm(); // Make sure this form exists
                    loginForm.Show(); ; // or redirect to login form if you're using one
                }
                else
                {
                    // ❌ User canceled logout - do nothing
                }
            }
        }

        private void btnNewSales_Click(object sender, EventArgs e)
        {
            NewSaleForm newSaleForm = new NewSaleForm();
            newSaleForm.ShowDialog();
        }

        public void HandleLogin(User user)
        {
            if (user != null)
            {
                MessageBox.Show($"Logged in as: {user.Username}, Role: '{user.Role}'");
                MainForm mainForm = new MainForm(user.Role);
                mainForm.Show();
                this.Hide();
            }
        }
    }
}
