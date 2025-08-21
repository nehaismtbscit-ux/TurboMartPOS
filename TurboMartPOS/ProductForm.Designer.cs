namespace TurboMartPOS
{
    partial class ProductForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductForm));
            label1 = new Label();
            lblProductName = new Label();
            lblPrice = new Label();
            txtProductName = new TextBox();
            txtPrice = new TextBox();
            dgvProducts = new DataGridView();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            label2 = new Label();
            txtStock = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Info;
            label1.Location = new Point(387, 73);
            label1.Name = "label1";
            label1.Size = new Size(312, 38);
            label1.TabIndex = 0;
            label1.Text = "Turbo Mart POS System";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.BackColor = SystemColors.ActiveCaptionText;
            lblProductName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProductName.ForeColor = Color.PeachPuff;
            lblProductName.Location = new Point(338, 125);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(142, 28);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "Product Name:";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = SystemColors.ActiveCaptionText;
            lblPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrice.ForeColor = Color.PeachPuff;
            lblPrice.Location = new Point(406, 232);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(58, 28);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Price:";
            // 
            // txtProductName
            // 
            txtProductName.BackColor = Color.NavajoWhite;
            txtProductName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtProductName.Location = new Point(486, 126);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(213, 34);
            txtProductName.TabIndex = 3;
            txtProductName.TextChanged += textBox1_TextChanged;
            // 
            // txtPrice
            // 
            txtPrice.BackColor = Color.NavajoWhite;
            txtPrice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrice.Location = new Point(486, 226);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(213, 34);
            txtPrice.TabIndex = 4;
            txtPrice.TextChanged += txtPrice_TextChanged;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(211, 339);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.Size = new Size(628, 319);
            dgvProducts.TabIndex = 6;
            dgvProducts.CellContentClick += dataGridView1_CellContentClick;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.BackColor = SystemColors.ActiveCaptionText;
            lblQuantity.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuantity.ForeColor = Color.PeachPuff;
            lblQuantity.Location = new Point(373, 173);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(97, 28);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Quantity :";
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.NavajoWhite;
            txtQuantity.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantity.Location = new Point(486, 175);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(213, 34);
            txtQuantity.TabIndex = 8;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ActiveCaptionText;
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(603, 273);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 47);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.ActiveCaptionText;
            btnEdit.ForeColor = SystemColors.ButtonHighlight;
            btnEdit.Location = new Point(703, 273);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 47);
            btnEdit.TabIndex = 11;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.ActiveCaptionText;
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(803, 273);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 47);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaptionText;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.PeachPuff;
            label2.Location = new Point(136, 292);
            label2.Name = "label2";
            label2.Size = new Size(69, 28);
            label2.TabIndex = 9;
            label2.Text = "Stock :";
            // 
            // txtStock
            // 
            txtStock.BackColor = Color.NavajoWhite;
            txtStock.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStock.Location = new Point(211, 286);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(213, 34);
            txtStock.TabIndex = 13;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1043, 720);
            Controls.Add(txtStock);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(label2);
            Controls.Add(txtQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(dgvProducts);
            Controls.Add(txtPrice);
            Controls.Add(txtProductName);
            Controls.Add(lblPrice);
            Controls.Add(lblProductName);
            Controls.Add(label1);
            Name = "ProductForm";
            Text = "ProductForm";
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblProductName;
        private Label lblPrice;
        private TextBox txtProductName;
        private TextBox txtPrice;
        private DataGridView dgvProducts;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Label label2;
        private TextBox txtStock;
    }
}