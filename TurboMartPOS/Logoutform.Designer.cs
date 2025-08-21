namespace TurboMartPOS
{
    partial class Logoutform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Logoutform));
            grpLogout = new GroupBox();
            btnNo = new Button();
            btnYes = new Button();
            label2 = new Label();
            label1 = new Label();
            grpLogout.SuspendLayout();
            SuspendLayout();
            // 
            // grpLogout
            // 
            grpLogout.BackColor = Color.FromArgb(7, 8, 12);
            grpLogout.Controls.Add(btnNo);
            grpLogout.Controls.Add(btnYes);
            grpLogout.Controls.Add(label2);
            grpLogout.ForeColor = SystemColors.ButtonFace;
            grpLogout.Location = new Point(112, 113);
            grpLogout.Name = "grpLogout";
            grpLogout.Size = new Size(596, 333);
            grpLogout.TabIndex = 0;
            grpLogout.TabStop = false;
            grpLogout.Text = "Confirm ";
            // 
            // btnNo
            // 
            btnNo.BackColor = Color.FromArgb(14, 19, 23);
            btnNo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNo.Location = new Point(346, 177);
            btnNo.Name = "btnNo";
            btnNo.Padding = new Padding(8);
            btnNo.Size = new Size(149, 74);
            btnNo.TabIndex = 2;
            btnNo.Text = "No";
            btnNo.UseVisualStyleBackColor = false;
            // 
            // btnYes
            // 
            btnYes.BackColor = Color.FromArgb(14, 19, 23);
            btnYes.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnYes.Location = new Point(99, 177);
            btnYes.Name = "btnYes";
            btnYes.Padding = new Padding(8);
            btnYes.Size = new Size(149, 74);
            btnYes.TabIndex = 1;
            btnYes.Text = "Yes";
            btnYes.UseVisualStyleBackColor = false;
            btnYes.Click += btnYes_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(56, 82);
            label2.Name = "label2";
            label2.Size = new Size(482, 41);
            label2.TabIndex = 0;
            label2.Text = "Are you sure You want to Log out ?";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial Narrow", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 253, 227);
            label1.Location = new Point(313, 53);
            label1.Name = "label1";
            label1.Size = new Size(395, 46);
            label1.TabIndex = 1;
            label1.Text = "Turbo Mart POS System";
            // 
            // Logoutform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(735, 477);
            Controls.Add(label1);
            Controls.Add(grpLogout);
            Name = "Logoutform";
            Text = "Logoutform";
            // Load += Logoutform_Load;
            grpLogout.ResumeLayout(false);
            grpLogout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpLogout;
        private Label label1;
        private Button btnNo;
        private Button btnYes;
        private Label label2;
    }
}