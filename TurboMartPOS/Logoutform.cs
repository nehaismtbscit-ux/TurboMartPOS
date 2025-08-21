using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TurboMartPOS
{
    public partial class Logoutform : Form
    {
        public bool IsLogoutConfirmed { get; private set; } = false;

        public Logoutform()
        {
            InitializeComponent();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            IsLogoutConfirmed = true;
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            IsLogoutConfirmed = false;
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
