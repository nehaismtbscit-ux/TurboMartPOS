namespace TurboMartPOS
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnLogout = new Button();
            btnNewSales = new Button();
            btnProduct = new Button();
            btnSalesReport = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(237, 214, 165);
            btnLogout.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ActiveCaptionText;
            btnLogout.Location = new Point(398, 524);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(215, 52);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnNewSales
            // 
            btnNewSales.BackColor = Color.Black;
            btnNewSales.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNewSales.ForeColor = SystemColors.ButtonHighlight;
            btnNewSales.Location = new Point(383, 335);
            btnNewSales.Name = "btnNewSales";
            btnNewSales.Padding = new Padding(8);
            btnNewSales.Size = new Size(218, 52);
            btnNewSales.TabIndex = 8;
            btnNewSales.Text = "New Sales ";
            btnNewSales.UseVisualStyleBackColor = false;
            btnNewSales.Click += btnNewSales_Click;
            // 
            // btnProduct
            // 
            btnProduct.BackColor = Color.Black;
            btnProduct.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProduct.ForeColor = SystemColors.ButtonHighlight;
            btnProduct.Location = new Point(398, 235);
            btnProduct.Name = "btnProduct";
            btnProduct.Padding = new Padding(8);
            btnProduct.Size = new Size(174, 52);
            btnProduct.TabIndex = 9;
            btnProduct.Text = "Products";
            btnProduct.UseVisualStyleBackColor = false;
            btnProduct.Click += btnProduct_Click;
            // 
            // btnSalesReport
            // 
            btnSalesReport.BackColor = Color.Black;
            btnSalesReport.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalesReport.ForeColor = SystemColors.ButtonHighlight;
            btnSalesReport.Location = new Point(410, 424);
            btnSalesReport.Name = "btnSalesReport";
            btnSalesReport.Padding = new Padding(8);
            btnSalesReport.Size = new Size(174, 52);
            btnSalesReport.TabIndex = 11;
            btnSalesReport.Text = "Sales Reports";
            btnSalesReport.UseVisualStyleBackColor = false;
            btnSalesReport.Click += btnSalesReport_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(237, 214, 165);
            label1.Location = new Point(301, 24);
            label1.Name = "label1";
            label1.Size = new Size(413, 50);
            label1.TabIndex = 12;
            label1.Text = "Turbo Mart POS System";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(149, 114, 56);
            label2.Location = new Point(410, 119);
            label2.Name = "label2";
            label2.Size = new Size(157, 41);
            label2.TabIndex = 13;
            label2.Text = "Main Page";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(237, 214, 165);
            label3.Location = new Point(377, 179);
            label3.Name = "label3";
            label3.Size = new Size(221, 38);
            label3.TabIndex = 14;
            label3.Text = "Welcome User !";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 719);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSalesReport);
            Controls.Add(btnProduct);
            Controls.Add(btnNewSales);
            Controls.Add(btnLogout);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox txtNewSales;
        private TextBox txtProduct;
        private TextBox txtReciepts;
        private TextBox txtSalesReport;
        private Button btnLogout;
        private Button btnNewSales;
        private Button btnProduct;
        private Button btnReciepts;
        private Button btnSalesReport;
        private Label label1;
        private Label label2;
        private Label label3;

       
    }
}