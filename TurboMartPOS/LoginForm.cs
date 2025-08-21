using TurboMartPOS;

namespace TurboMartPOS
{
    public partial class LoginForm : Form // ✅ Rename here

    {
        public LoginForm()
        {
            InitializeComponent();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // ✅ Step 1: Input validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ Step 2: Authenticate user from database
            using (var context = new TurboMartContext())
            {
                var user = context.Users
                                  .FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user != null)
                {
                    // ✅ Step 3: Open MainForm with username and role
                    MainForm mainForm = new MainForm(user.Role);

                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false; // Show password
                chkShowPassword.Text = "Hide Password";
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true; // Hide password
                chkShowPassword.Text = "Show Password";
            }
        }

        private void LoginPage_Load(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            chkShowPassword.Checked = false;
            txtPassword.UseSystemPasswordChar = true;
        }
    }
}

