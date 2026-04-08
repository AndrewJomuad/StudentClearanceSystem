namespace StudentClearanceSystem
{
    partial class LoginForm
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
            pnlLoginCard = new Panel();
            lblSubTitle = new Label();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            chkRememberMe = new CheckBox();
            lblForgotPassword = new Label();
            btnLogin = new Button();
            Register = new Label();
            pnlBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlLoginCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBackground
            // 
            pnlBackground.BackColor = Color.FromArgb(41, 102, 176);
            pnlBackground.Controls.Add(picLogo);
            pnlBackground.Controls.Add(lblTitle);
            pnlBackground.Controls.Add(pnlLoginCard);
            pnlBackground.Dock = DockStyle.Fill;
            pnlBackground.Location = new Point(0, 0);
            pnlBackground.Name = "pnlBackground";
            pnlBackground.Size = new Size(400, 600);
            pnlBackground.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(150, 30);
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
            lblTitle.Location = new Point(60, 140);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "UNIVERSITY PORTAL LOGIN";
            // 
            // pnlLoginCard
            // 
            pnlLoginCard.BackColor = Color.White;
            pnlLoginCard.Controls.Add(lblSubTitle);
            pnlLoginCard.Controls.Add(txtEmail);
            pnlLoginCard.Controls.Add(txtPassword);
            pnlLoginCard.Controls.Add(chkRememberMe);
            pnlLoginCard.Controls.Add(lblForgotPassword);
            pnlLoginCard.Controls.Add(btnLogin);
            pnlLoginCard.Controls.Add(Register);
            pnlLoginCard.Location = new Point(30, 190);
            pnlLoginCard.Name = "pnlLoginCard";
            pnlLoginCard.Size = new Size(340, 380);
            pnlLoginCard.TabIndex = 2;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSubTitle.ForeColor = Color.FromArgb(30, 40, 60);
            lblSubTitle.Location = new Point(100, 20);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(139, 25);
            lblSubTitle.TabIndex = 0;
            lblSubTitle.Text = "Student Login";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.Location = new Point(20, 60);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "student@university.edu";
            txtEmail.Size = new Size(300, 29);
            txtEmail.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(20, 110);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(300, 29);
            txtPassword.TabIndex = 2;
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Location = new Point(20, 165);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(104, 19);
            chkRememberMe.TabIndex = 3;
            chkRememberMe.Text = "Remember Me";
            // 
            // lblForgotPassword
            // 
            lblForgotPassword.AutoSize = true;
            lblForgotPassword.Cursor = Cursors.Hand;
            lblForgotPassword.ForeColor = Color.FromArgb(41, 102, 176);
            lblForgotPassword.Location = new Point(220, 165);
            lblForgotPassword.Name = "lblForgotPassword";
            lblForgotPassword.Size = new Size(100, 15);
            lblForgotPassword.TabIndex = 4;
            lblForgotPassword.Text = "Forgot Password?";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(41, 102, 176);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(20, 200);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 45);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;
            // 
            // Register
            // 
            Register.AutoSize = true;
            Register.Cursor = Cursors.Hand;
            Register.Font = new Font("Segoe UI", 10F);
            Register.ForeColor = Color.FromArgb(41, 102, 176);
            Register.Location = new Point(110, 308);
            Register.Name = "Register";
            Register.Size = new Size(120, 19);
            Register.TabIndex = 7;
            Register.Text = "Create an account";
            Register.Click += Register_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 600);
            Controls.Add(pnlBackground);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Student Clearance System";
            pnlBackground.ResumeLayout(false);
            pnlBackground.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlLoginCard.ResumeLayout(false);
            pnlLoginCard.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlBackground;
        private System.Windows.Forms.Panel pnlLoginCard;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private System.Windows.Forms.Label lblForgotPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label Register;
    }
}