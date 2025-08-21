namespace TurboMartPOS
{
    partial class SalesReportForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesReportForm));
            lblSalesReport = new Label();
            dgvSalesReport = new DataGridView();
            lblTotalSales = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSalesReport).BeginInit();
            SuspendLayout();
            // 
            // lblSalesReport
            // 
            lblSalesReport.AutoSize = true;
            lblSalesReport.BackColor = Color.Transparent;
            lblSalesReport.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalesReport.ForeColor = SystemColors.ButtonHighlight;
            lblSalesReport.Location = new Point(442, 93);
            lblSalesReport.Name = "lblSalesReport";
            lblSalesReport.Size = new Size(218, 46);
            lblSalesReport.TabIndex = 0;
            lblSalesReport.Text = "Sales Report";
            // 
            // dgvSalesReport
            // 
            dgvSalesReport.AllowUserToAddRows = false;
            dgvSalesReport.AllowUserToDeleteRows = false;
            dgvSalesReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSalesReport.ColumnHeadersHeight = 29;
            dgvSalesReport.Location = new Point(102, 195);
            dgvSalesReport.Name = "dgvSalesReport";
            dgvSalesReport.ReadOnly = true;
            dgvSalesReport.RowHeadersWidth = 51;
            dgvSalesReport.Size = new Size(891, 207);
            dgvSalesReport.TabIndex = 1;
            // 
            // lblTotalSales
            // 
            lblTotalSales.Anchor = AnchorStyles.None;
            lblTotalSales.AutoSize = true;
            lblTotalSales.BackColor = Color.Transparent;
            lblTotalSales.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalSales.ForeColor = Color.White;
            lblTotalSales.Location = new Point(102, 402);
            lblTotalSales.Name = "lblTotalSales";
            lblTotalSales.Size = new Size(0, 32);
            lblTotalSales.TabIndex = 2;
            // 
            // SalesReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1075, 583);
            Controls.Add(lblTotalSales);
            Controls.Add(dgvSalesReport);
            Controls.Add(lblSalesReport);
            Name = "SalesReportForm";
            Text = "Sales Report";
            Load += SalesReportForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvSalesReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSalesReport;
        private System.Windows.Forms.DataGridView dgvSalesReport;
        private System.Windows.Forms.Label lblTotalSales;
    }
}