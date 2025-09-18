using System;
using System.Windows.Forms;

namespace LuxeSpaCRM
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter a username.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter a valid email.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass != confirm || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Passwords do not match.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Later: Save to database
            MessageBox.Show("Account registered successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close(); // return to login form
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); // return to login form
        }
    }
}
