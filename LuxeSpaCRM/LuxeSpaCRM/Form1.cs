using System;
using System.Windows.Forms;

namespace LuxeSpaCRM
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            // Optional: start with placeholder behavior initialized
            txtEmail.GotFocus += RemovePlaceholder;
            txtEmail.LostFocus += SetPlaceholder;
            txtPassword.GotFocus += RemovePasswordPlaceholder;
            txtPassword.LostFocus += SetPasswordPlaceholder;
            SetPlaceholder(null, null);
            SetPasswordPlaceholder(null, null);
        }

        private void RemovePlaceholder(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Email or Username")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = System.Drawing.Color.White;
            }
        }

        private void SetPlaceholder(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.Text = "Email or Username";
                txtEmail.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            }
        }

        private void RemovePasswordPlaceholder(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password")
            {
                txtPassword.Text = "";
                txtPassword.UseSystemPasswordChar = true;
                txtPassword.ForeColor = System.Drawing.Color.White;
            }
        }

        private void SetPasswordPlaceholder(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.Text = "Password";
                txtPassword.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            // Simple credential check — replace with DB verification
            string user = txtEmail.Text.Trim();
            string pass = txtPassword.Text;

            // handle placeholders
            if (user == "Email or Username") user = "";
            if (pass == "Password") pass = "";

            if (user == "admin" && pass == "password")
            {
                DashboardForm dash = new DashboardForm(user);
                dash.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid credentials. Try admin / password", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void linkContact_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();

            // Create the register form with same size
            RegisterForm registerForm = new RegisterForm();
            registerForm.Size = this.Size;   // Match size
            registerForm.StartPosition = FormStartPosition.Manual;
            registerForm.Location = this.Location; // Match location on screen

            // When register form closes, show login again
            registerForm.FormClosed += (s, args) => this.Show();
            registerForm.Show();
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // ensure app exits when login closed
        }

        private void panelRight_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
