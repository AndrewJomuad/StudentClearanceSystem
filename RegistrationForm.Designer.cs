namespace StudentClearanceSystem
{
    partial class RegistrationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlBackground = new Panel();
            picLogo = new PictureBox();
            lblTitle = new Label();
            pnlRegCard = new Panel();
            lblSubTitle = new Label();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            btnRegister = new Button();
            lblBackToLogin = new Label();
            pnlBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlRegCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBackground
            // 
            pnlBackground.BackColor = Color.FromArgb(41, 102, 176);
            pnlBackground.Controls.Add(picLogo);
            pnlBackground.Controls.Add(lblTitle);
            pnlBackground.Controls.Add(pnlRegCard);
            pnlBackground.Dock = DockStyle.Fill;
            pnlBackground.Location = new Point(0, 0);
            pnlBackground.Name = "pnlBackground";
            pnlBackground.Size = new Size(400, 650);
            pnlBackground.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(150, 20);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(100, 100);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(9, 137);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(388, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "UNIVERSITY PORTAL REGISTRATION";
            // 
            // pnlRegCard
            // 
            pnlRegCard.BackColor = Color.White;
            pnlRegCard.Controls.Add(lblSubTitle);
            pnlRegCard.Controls.Add(txtFullName);
            pnlRegCard.Controls.Add(txtEmail);
            pnlRegCard.Controls.Add(txtPassword);
            pnlRegCard.Controls.Add(txtConfirmPassword);
            pnlRegCard.Controls.Add(btnRegister);
            pnlRegCard.Controls.Add(lblBackToLogin);
            pnlRegCard.Location = new Point(30, 180);
            pnlRegCard.Name = "pnlRegCard";
            pnlRegCard.Size = new Size(340, 440);
            pnlRegCard.TabIndex = 2;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSubTitle.ForeColor = Color.FromArgb(30, 40, 60);
            lblSubTitle.Location = new Point(75, 20);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(196, 25);
            lblSubTitle.TabIndex = 0;
            lblSubTitle.Text = "Student Registration";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 12F);
            txtFullName.Location = new Point(20, 60);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Full Name";
            txtFullName.Size = new Size(300, 29);
            txtFullName.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.Location = new Point(20, 110);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email Address";
            txtEmail.Size = new Size(300, 29);
            txtEmail.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(20, 160);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(300, 29);
            txtPassword.TabIndex = 3;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 12F);
            txtConfirmPassword.Location = new Point(20, 210);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.PlaceholderText = "Confirm Password";
            txtConfirmPassword.Size = new Size(300, 29);
            txtConfirmPassword.TabIndex = 4;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(41, 102, 176);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(20, 273);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(300, 45);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += BtnRegister_Click_1;
            // 
            // lblBackToLogin
            // 
            lblBackToLogin.AutoSize = true;
            lblBackToLogin.Cursor = Cursors.Hand;
            lblBackToLogin.Font = new Font("Segoe UI", 10F);
            lblBackToLogin.ForeColor = Color.FromArgb(41, 102, 176);
            lblBackToLogin.Location = new Point(68, 362);
            lblBackToLogin.Name = "lblBackToLogin";
            lblBackToLogin.Size = new Size(203, 19);
            lblBackToLogin.TabIndex = 6;
            lblBackToLogin.Text = "Already have an account? Login";
            lblBackToLogin.Click += LblBackToLogin_Click_1;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 650);
            Controls.Add(pnlBackground);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegistrationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registration - Student Clearance System";
            pnlBackground.ResumeLayout(false);
            pnlBackground.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlRegCard.ResumeLayout(false);
            pnlRegCard.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBackground;
        private System.Windows.Forms.Panel pnlRegCard;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblBackToLogin;
    }
}
