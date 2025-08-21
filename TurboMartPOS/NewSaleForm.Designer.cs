namespace TurboMartPOS
{
    partial class NewSaleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewSaleForm));
            lblNewSales = new Label();
            label1 = new Label();
            lblProductName = new Label();
            txtCustomerName = new TextBox();
            cmbProductName = new ComboBox();
            label2 = new Label();
            dgvSales = new DataGridView();
            txtQuantity = new TextBox();
            label3 = new Label();
            btnAdd = new Button();
            btnPrintReceipt = new Button();
            rtbReceipt = new RichTextBox();
            lblPayment = new Label();
            txtPayment = new TextBox();
            txtUnitPrice = new TextBox();
            lblUnitPrice = new Label();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblNewSales
            // 
            lblNewSales.AutoSize = true;
            lblNewSales.BackColor = Color.Transparent;
            lblNewSales.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNewSales.ForeColor = Color.White;
            lblNewSales.Location = new Point(612, 207);
            lblNewSales.Name = "lblNewSales";
            lblNewSales.Size = new Size(190, 46);
            lblNewSales.TabIndex = 0;
            lblNewSales.Text = "New Sales ";
            lblNewSales.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(228, 203, 137);
            label1.Location = new Point(540, 278);
            label1.Name = "label1";
            label1.Size = new Size(175, 28);
            label1.TabIndex = 1;
            label1.Text = "Customer Name :";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.BackColor = Color.Transparent;
            lblProductName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductName.ForeColor = Color.FromArgb(228, 203, 137);
            lblProductName.Location = new Point(556, 312);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(159, 28);
            lblProductName.TabIndex = 2;
            lblProductName.Text = "Product Name :";
            // 
            // txtCustomerName
            // 
            txtCustomerName.BackColor = SystemColors.Info;
            txtCustomerName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCustomerName.Location = new Point(721, 272);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(216, 34);
            txtCustomerName.TabIndex = 4;
            // 
            // cmbProductName
            // 
            cmbProductName.BackColor = SystemColors.Info;
            cmbProductName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbProductName.FormattingEnabled = true;
            cmbProductName.Location = new Point(721, 312);
            cmbProductName.Name = "cmbProductName";
            cmbProductName.Size = new Size(216, 36);
            cmbProductName.TabIndex = 5;
            cmbProductName.SelectedIndexChanged += cmbProductName_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 224, 192);
            label2.Location = new Point(1027, 713);
            label2.Name = "label2";
            label2.Size = new Size(192, 31);
            label2.TabIndex = 7;
            label2.Text = "Reciept / Invoice";
            // 
            // dgvSales
            // 
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Location = new Point(122, 536);
            dgvSales.Name = "dgvSales";
            dgvSales.RowHeadersWidth = 51;
            dgvSales.Size = new Size(783, 298);
            dgvSales.TabIndex = 8;
            dgvSales.CellContentClick += dgvSales_CellContentClick_1;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = SystemColors.Info;
            txtQuantity.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(721, 404);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(216, 34);
            txtQuantity.TabIndex = 18;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(228, 203, 137);
            label3.Location = new Point(617, 404);
            label3.Name = "label3";
            label3.Size = new Size(98, 28);
            label3.TabIndex = 17;
            label3.Text = "Quanity :";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Bisque;
            btnAdd.BackgroundImage = (Image)resources.GetObject("btnAdd.BackgroundImage");
            btnAdd.BackgroundImageLayout = ImageLayout.Stretch;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(779, 484);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(5);
            btnAdd.Size = new Size(126, 50);
            btnAdd.TabIndex = 19;
            btnAdd.Text = "Add ";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnPrintReceipt
            // 
            btnPrintReceipt.BackColor = Color.Bisque;
            btnPrintReceipt.BackgroundImage = (Image)resources.GetObject("btnPrintReceipt.BackgroundImage");
            btnPrintReceipt.BackgroundImageLayout = ImageLayout.Stretch;
            btnPrintReceipt.ForeColor = Color.White;
            btnPrintReceipt.Location = new Point(145, 862);
            btnPrintReceipt.Name = "btnPrintReceipt";
            btnPrintReceipt.Padding = new Padding(5);
            btnPrintReceipt.Size = new Size(126, 50);
            btnPrintReceipt.TabIndex = 20;
            btnPrintReceipt.Text = "Print Receipt";
            btnPrintReceipt.UseVisualStyleBackColor = false;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            // 
            // rtbReceipt
            // 
            rtbReceipt.Location = new Point(963, 330);
            rtbReceipt.Name = "rtbReceipt";
            rtbReceipt.Size = new Size(309, 358);
            rtbReceipt.TabIndex = 21;
            rtbReceipt.Text = "";
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.BackColor = Color.Transparent;
            lblPayment.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayment.ForeColor = Color.FromArgb(228, 203, 137);
            lblPayment.Location = new Point(614, 444);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(106, 28);
            lblPayment.TabIndex = 22;
            lblPayment.Text = "Payment :";
            // 
            // txtPayment
            // 
            txtPayment.BackColor = SystemColors.Info;
            txtPayment.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPayment.Location = new Point(718, 444);
            txtPayment.Name = "txtPayment";
            txtPayment.Size = new Size(216, 34);
            txtPayment.TabIndex = 23;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.BackColor = SystemColors.Info;
            txtUnitPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUnitPrice.Location = new Point(721, 354);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.ReadOnly = true;
            txtUnitPrice.Size = new Size(216, 34);
            txtUnitPrice.TabIndex = 25;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.BackColor = Color.Transparent;
            lblUnitPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnitPrice.ForeColor = Color.FromArgb(228, 203, 137);
            lblUnitPrice.Location = new Point(605, 357);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(110, 28);
            lblUnitPrice.TabIndex = 24;
            lblUnitPrice.Text = "Unit Price:";
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(130, 218);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(347, 295);
            pictureBox2.TabIndex = 27;
            pictureBox2.TabStop = false;
            // 
            // NewSaleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1406, 1055);
            Controls.Add(pictureBox2);
            Controls.Add(txtUnitPrice);
            Controls.Add(lblUnitPrice);
            Controls.Add(txtPayment);
            Controls.Add(lblPayment);
            Controls.Add(rtbReceipt);
            Controls.Add(btnPrintReceipt);
            Controls.Add(btnAdd);
            Controls.Add(txtQuantity);
            Controls.Add(label3);
            Controls.Add(dgvSales);
            Controls.Add(label2);
            Controls.Add(cmbProductName);
            Controls.Add(txtCustomerName);
            Controls.Add(lblProductName);
            Controls.Add(label1);
            Controls.Add(lblNewSales);
            Name = "NewSaleForm";
            Text = "NewSaleForm";
            Load += NewSaleForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNewSales;
        private Label label1;
        private Label lblProductName;
        private TextBox txtCustomerName;
        private ComboBox cmbProductName;
        private Label label2;
        private DataGridView dgvSales;
        private Button btnProcessSale;
        private TextBox txtQuantity;
        private Label label3;
        private Button btnAdd;
        private Button btnPrintReceipt;
        private System.Windows.Forms.RichTextBox rtbReceipt;
        private Label lblPayment;
        private TextBox txtPayment;
        private TextBox txtUnitPrice;
        private Label lblUnitPrice;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}