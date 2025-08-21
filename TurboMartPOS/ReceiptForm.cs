using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace TurboMartPOS
{
    public partial class ReceiptForm : Form
    {
        private PrintDocument printDocument = new PrintDocument();
        private Label label1;
        private string receiptText;

        public ReceiptForm()
        {
            // InitializeComponent(); // REMOVE this line
            SetupUI();
            GenerateSampleReceipt();
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        private void SetupUI()
        {
            this.Text = "Receipt";
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ClientSize = new Size(420, 520);

            // RichTextBox
            var rtbReceipt = new RichTextBox
            {
                Name = "rtbReceipt",
                ReadOnly = true,
                BackColor = Color.Black,
                ForeColor = Color.Gold,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 11, FontStyle.Regular),
                Location = new Point(20, 20),
                Size = new Size(380, 400)
            };
            this.Controls.Add(rtbReceipt);

            // Print Button
            var btnPrint = new Button
            {
                Name = "btnPrint",
                Text = "Print Receipt",
                BackColor = Color.Black,
                ForeColor = Color.Gold,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(60, 440),
                Size = new Size(130, 40)
            };
            btnPrint.FlatAppearance.BorderColor = Color.Gold;
            btnPrint.FlatAppearance.BorderSize = 2;
            btnPrint.Click += BtnPrint_Click;
            this.Controls.Add(btnPrint);

            // Close Button
            var btnClose = new Button
            {
                Name = "btnClose",
                Text = "Close",
                BackColor = Color.Black,
                ForeColor = Color.Gold,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(230, 440),
                Size = new Size(130, 40)
            };
            btnClose.FlatAppearance.BorderColor = Color.Gold;
            btnClose.FlatAppearance.BorderSize = 2;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void GenerateSampleReceipt()
        {
            // Sample data
            string storeName = "TurboMart POS";
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            string product = "Premium Coffee";
            string qty = "2 x 250g";
            string price = "Rs. 400.00";
            string total = "Rs. 800.00";
            string subtotal = "Rs. 800.00";
            string vat = "Rs. 104.00";
            string grandTotal = "Rs. 904.00";
            string cash = "Rs. 1000.00";
            string change = "Rs. 96.00";

            receiptText =
$@"         {storeName}
      --------------------------
Date: {date}

Product         Qty      Price
-------------------------------
{product,-15} {qty,-8} {price,10}
-------------------------------
Subtotal:                {subtotal}
VAT (13%):               {vat}
Grand Total:             {grandTotal}
-------------------------------
Cash:                    {cash}
Change:                  {change}
-------------------------------

   Thank you for shopping!
";

            var rtb = this.Controls["rtbReceipt"] as RichTextBox;
            rtb.Text = receiptText;
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = printDocument;
                preview.Width = 800;
                preview.Height = 600;
                preview.ShowDialog();
            }
        }

        private void InitializeComponent()
        {

        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Print with monospaced font for alignment
            using (var font = new Font("Consolas", 11))
            using (var brush = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString(receiptText, font, brush, new RectangleF(40, 40, e.MarginBounds.Width, e.MarginBounds.Height));
            }
        }
    }
}