namespace LuxeSpaCRM
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblCRM = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelCard = new System.Windows.Forms.Panel();
            this.linkContact = new System.Windows.Forms.LinkLabel();
            this.btnSignIn = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSignInText = new System.Windows.Forms.Label();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(10, 34, 55);
            this.panelLeft.Controls.Add(this.lblTagline);
            this.panelLeft.Controls.Add(this.lblCRM);
            this.panelLeft.Controls.Add(this.lblBrand);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Padding = new System.Windows.Forms.Padding(40, 60, 40, 40);
            this.panelLeft.Size = new System.Drawing.Size(560, 720);
            this.panelLeft.TabIndex = 0;
            // 
            // lblTagline
            // 
            this.lblTagline.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.lblTagline.Location = new System.Drawing.Point(43, 370);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(474, 120);
            this.lblTagline.TabIndex = 2;
            this.lblTagline.Text = "Your wellness, managed with ease\r\n\r\n\"LuxeSpa CRM makes client management effortle" +
    "ss with its intuitive interface.\"";
            // 
            // lblCRM
            // 
            this.lblCRM.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblCRM.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblCRM.ForeColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.lblCRM.Location = new System.Drawing.Point(43, 210);
            this.lblCRM.Name = "lblCRM";
            this.lblCRM.Size = new System.Drawing.Size(474, 36);
            this.lblCRM.TabIndex = 1;
            this.lblCRM.Text = "CRM System";
            this.lblCRM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBrand
            // 
            this.lblBrand.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semilight", 36F);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(43, 110);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(474, 90);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "LuxeSpa";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(25, 45, 60);
            this.panelRight.Controls.Add(this.panelCard);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(560, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(40);
            this.panelRight.Size = new System.Drawing.Size(810, 720);
            this.panelRight.TabIndex = 1;
            // 
            // panelCard
            // 
            this.panelCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelCard.BackColor = System.Drawing.Color.FromArgb(40, 60, 75);
            this.panelCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCard.Controls.Add(this.linkContact);
            this.panelCard.Controls.Add(this.btnSignIn);
            this.panelCard.Controls.Add(this.txtPassword);
            this.panelCard.Controls.Add(this.txtEmail);
            this.panelCard.Controls.Add(this.lblWelcome);
            this.panelCard.Controls.Add(this.lblSignInText);
            this.panelCard.Location = new System.Drawing.Point(145, 120);
            this.panelCard.Name = "panelCard";
            this.panelCard.Padding = new System.Windows.Forms.Padding(30);
            this.panelCard.Size = new System.Drawing.Size(520, 480);
            this.panelCard.TabIndex = 0;
            // 
            // linkContact
            // 
            this.linkContact.ActiveLinkColor = System.Drawing.Color.LightBlue;
            this.linkContact.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.linkContact.AutoSize = true;
            this.linkContact.LinkColor = System.Drawing.Color.LightGray;
            this.linkContact.Location = new System.Drawing.Point(158, 398);
            this.linkContact.Name = "linkContact";
            this.linkContact.Size = new System.Drawing.Size(204, 15);
            this.linkContact.TabIndex = 5;
            this.linkContact.TabStop = true;
            this.linkContact.Text = "Don\'t have an account? Sign Up here.";
            this.linkContact.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkContact_LinkClicked);
            // 
            // btnSignIn
            // 
            this.btnSignIn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSignIn.BackColor = System.Drawing.Color.FromArgb(255, 102, 170);
            this.btnSignIn.FlatAppearance.BorderSize = 0;
            this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSignIn.ForeColor = System.Drawing.Color.White;
            this.btnSignIn.Location = new System.Drawing.Point(60, 320);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(400, 42);
            this.btnSignIn.TabIndex = 4;
            this.btnSignIn.Text = "SIGN IN";
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(30, 44, 55);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(60, 240);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●'; // ✅ Mask password input
            this.txtPassword.Size = new System.Drawing.Size(400, 25);
            this.txtPassword.TabIndex = 3;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(30, 44, 55);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.White;
            this.txtEmail.Location = new System.Drawing.Point(60, 190);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(400, 25);
            this.txtEmail.TabIndex = 2;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(60, 25);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(400, 40);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome Back";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSignInText
            // 
            this.lblSignInText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSignInText.ForeColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.lblSignInText.Location = new System.Drawing.Point(60, 70);
            this.lblSignInText.Name = "lblSignInText";
            this.lblSignInText.Size = new System.Drawing.Size(400, 90);
            this.lblSignInText.TabIndex = 0;
            this.lblSignInText.Text = "Sign in to your LuxeSpa account";
            this.lblSignInText.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(8, 24, 40);
            this.ClientSize = new System.Drawing.Size(1370, 720);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable; // ✅ Make resizable
            this.MinimumSize = new System.Drawing.Size(980, 600); // ✅ Prevent too small
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LuxeSpa CRM - Login";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.LoginForm_FormClosed);
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblCRM;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.LinkLabel linkContact;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSignInText;
    }
}
