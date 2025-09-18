namespace LuxeSpaCRM
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelLeft = new Panel();
            lblTagline = new Label();
            lblCRM = new Label();
            lblBrand = new Label();
            panelRight = new Panel();
            panelCard = new Panel();
            btnCancel = new Button();
            btnRegister = new Button();
            txtConfirm = new TextBox();
            txtUsername = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            lblWelcome = new Label();
            lblSignUpText = new Label();
            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(10, 34, 55);
            panelLeft.Controls.Add(lblTagline);
            panelLeft.Controls.Add(lblCRM);
            panelLeft.Controls.Add(lblBrand);
            panelLeft.Dock = DockStyle.Right;
            panelLeft.Location = new Point(810, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(40, 60, 40, 40);
            panelLeft.Size = new Size(560, 720);
            panelLeft.TabIndex = 0;
            // 
            // lblTagline
            // 
            lblTagline.Anchor = AnchorStyles.Bottom;
            lblTagline.Font = new Font("Segoe UI", 10F);
            lblTagline.ForeColor = Color.FromArgb(200, 200, 200);
            lblTagline.Location = new Point(43, 370);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(474, 120);
            lblTagline.TabIndex = 2;
            lblTagline.Text = "Join LuxeSpa CRM today!\r\n\r\nManage your wellness business with ease.";
            // 
            // lblCRM
            // 
            lblCRM.Anchor = AnchorStyles.Top;
            lblCRM.Font = new Font("Segoe UI", 14F);
            lblCRM.ForeColor = Color.FromArgb(230, 230, 230);
            lblCRM.Location = new Point(43, 210);
            lblCRM.Name = "lblCRM";
            lblCRM.Size = new Size(474, 36);
            lblCRM.TabIndex = 1;
            lblCRM.Text = "CRM System";
            lblCRM.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBrand
            // 
            lblBrand.Anchor = AnchorStyles.Top;
            lblBrand.Font = new Font("Segoe UI Semilight", 36F);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(43, 110);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(474, 90);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "LuxeSpa";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.FromArgb(25, 45, 60);
            panelRight.Controls.Add(panelCard);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(0, 0);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(40);
            panelRight.Size = new Size(810, 720);
            panelRight.TabIndex = 1;
            // 
            // panelCard
            // 
            panelCard.Anchor = AnchorStyles.None;
            panelCard.BackColor = Color.FromArgb(40, 60, 75);
            panelCard.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Controls.Add(btnCancel);
            panelCard.Controls.Add(btnRegister);
            panelCard.Controls.Add(txtConfirm);
            panelCard.Controls.Add(txtUsername);
            panelCard.Controls.Add(txtEmail);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(lblWelcome);
            panelCard.Controls.Add(lblSignUpText);
            panelCard.Location = new Point(105, 110);
            panelCard.Name = "panelCard";
            panelCard.Padding = new Padding(30);
            panelCard.Size = new Size(520, 500);
            panelCard.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10F);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(60, 400);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(190, 42);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(255, 102, 170);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI Semibold", 10F);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(270, 400);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(190, 42);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtConfirm
            // 
            txtConfirm.BackColor = Color.FromArgb(30, 44, 55);
            txtConfirm.BorderStyle = BorderStyle.FixedSingle;
            txtConfirm.Font = new Font("Segoe UI", 10F);
            txtConfirm.ForeColor = Color.White;
            txtConfirm.Location = new Point(60, 300);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '●';
            txtConfirm.PlaceholderText = "Confirm Password";
            txtConfirm.Size = new Size(400, 25);
            txtConfirm.TabIndex = 4;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(30, 44, 55);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.ForeColor = Color.White;
            txtUsername.Location = new Point(60, 180);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(400, 25);
            txtUsername.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(30, 44, 55);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(60, 220);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(400, 25);
            txtEmail.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(30, 44, 55);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(60, 260);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(400, 25);
            txtPassword.TabIndex = 3;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI Semibold", 18F);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(60, 25);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(400, 40);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Create Account";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSignUpText
            // 
            lblSignUpText.Font = new Font("Segoe UI", 9F);
            lblSignUpText.ForeColor = Color.FromArgb(200, 200, 200);
            lblSignUpText.Location = new Point(60, 70);
            lblSignUpText.Name = "lblSignUpText";
            lblSignUpText.Size = new Size(400, 90);
            lblSignUpText.TabIndex = 0;
            lblSignUpText.Text = "Join LuxeSpa CRM today to manage your spa with ease.";
            lblSignUpText.TextAlign = ContentAlignment.TopCenter;
            // 
            // RegisterForm
            // 
            BackColor = Color.FromArgb(8, 24, 40);
            ClientSize = new Size(1370, 720);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(980, 600);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LuxeSpa CRM - Register";
            panelLeft.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelLeft;
        private Label lblTagline;
        private Label lblCRM;
        private Label lblBrand;
        private Panel panelRight;
        private Panel panelCard;
        private Button btnRegister;
        private Button btnCancel;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirm;
        private Label lblWelcome;
        private Label lblSignUpText;
    }
}
