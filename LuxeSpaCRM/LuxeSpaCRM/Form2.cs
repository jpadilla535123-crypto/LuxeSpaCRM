using System;
using System.Windows.Forms;

namespace LuxeSpaCRM
{
    public partial class DashboardForm : Form
    {
        private string _user;
        public DashboardForm(string user)
        {
            _user = string.IsNullOrWhiteSpace(user) ? "Administrator" : user;
            InitializeComponent();
            lblUser.Text = $"Welcome, {_user}";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // return to login
            var login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}
