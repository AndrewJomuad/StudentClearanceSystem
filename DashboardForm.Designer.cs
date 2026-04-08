namespace StudentClearanceSystem
{
    partial class DashboardForm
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
            pnlHeader = new Panel();
            btnSignOut = new Button();
            lblUserName = new Label();
            lblUniversityName = new Label();
            lblWelcome = new Label();
            lblManage = new Label();
            pnlCard1 = new Panel();
            pnlCard2 = new Panel();
            pnlCard3 = new Panel();
            pnlCard4 = new Panel();
            pnlCard5 = new Panel();
            txtCourse = new TextBox();
            label1 = new Label();
            button1 = new Button();
            label2 = new Label();
            txtSubject = new TextBox();
            label3 = new Label();
            txtChoice = new TextBox();
            label4 = new Label();
            txtTerm = new TextBox();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(35, 80, 150);
            pnlHeader.Controls.Add(btnSignOut);
            pnlHeader.Controls.Add(lblUserName);
            pnlHeader.Controls.Add(lblUniversityName);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(884, 60);
            pnlHeader.TabIndex = 4;
            // 
            // btnSignOut
            // 
            btnSignOut.BackColor = Color.FromArgb(60, 110, 180);
            btnSignOut.FlatStyle = FlatStyle.Flat;
            btnSignOut.ForeColor = Color.White;
            btnSignOut.Location = new Point(772, 12);
            btnSignOut.Name = "btnSignOut";
            btnSignOut.Size = new Size(100, 35);
            btnSignOut.TabIndex = 0;
            btnSignOut.Text = "Sign Out";
            btnSignOut.UseVisualStyleBackColor = false;
            btnSignOut.Click += BtnSignOut_Click;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 11F);
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(667, 20);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(95, 20);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "Alex Johnson";
            // 
            // lblUniversityName
            // 
            lblUniversityName.AutoSize = true;
            lblUniversityName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUniversityName.ForeColor = Color.White;
            lblUniversityName.Location = new Point(20, 15);
            lblUniversityName.Name = "lblUniversityName";
            lblUniversityName.Size = new Size(194, 25);
            lblUniversityName.TabIndex = 2;
            lblUniversityName.Text = "KRONG UNIVERSITY";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(29, 74);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(253, 45);
            lblWelcome.TabIndex = 3;
            lblWelcome.Text = "Welcome, Alex!";
            // 
            // lblManage
            // 
            lblManage.AutoSize = true;
            lblManage.Font = new Font("Segoe UI", 12F);
            lblManage.ForeColor = Color.LightGray;
            lblManage.Location = new Point(48, 119);
            lblManage.Name = "lblManage";
            lblManage.Size = new Size(209, 21);
            lblManage.TabIndex = 2;
            lblManage.Text = "Manage your clearance here.";
            // 
            // pnlCard1
            // 
            pnlCard1.Location = new Point(0, 0);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(200, 100);
            pnlCard1.TabIndex = 0;
            // 
            // pnlCard2
            // 
            pnlCard2.Location = new Point(0, 0);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(200, 100);
            pnlCard2.TabIndex = 0;
            // 
            // pnlCard3
            // 
            pnlCard3.Location = new Point(0, 0);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(200, 100);
            pnlCard3.TabIndex = 0;
            // 
            // pnlCard4
            // 
            pnlCard4.Location = new Point(0, 0);
            pnlCard4.Name = "pnlCard4";
            pnlCard4.Size = new Size(200, 100);
            pnlCard4.TabIndex = 0;
            // 
            // pnlCard5
            // 
            pnlCard5.Location = new Point(0, 0);
            pnlCard5.Name = "pnlCard5";
            pnlCard5.Size = new Size(200, 100);
            pnlCard5.TabIndex = 0;
            // 
            // txtCourse
            // 
            txtCourse.Font = new Font("Segoe UI", 12F);
            txtCourse.Location = new Point(29, 224);
            txtCourse.Name = "txtCourse";
            txtCourse.PlaceholderText = "Course/Department";
            txtCourse.Size = new Size(300, 29);
            txtCourse.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.LightGray;
            label1.Location = new Point(29, 200);
            label1.Name = "label1";
            label1.Size = new Size(59, 21);
            label1.TabIndex = 6;
            label1.Text = "Course";
            // 
            // button1
            // 
            button1.BackColor = Color.ForestGreen;
            button1.ForeColor = SystemColors.Menu;
            button1.Location = new Point(39, 553);
            button1.Name = "button1";
            button1.Size = new Size(265, 50);
            button1.TabIndex = 11;
            button1.Text = "Submit Your Clearance Request";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnSubmitRequest_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = Color.LightGray;
            label2.Location = new Point(29, 288);
            label2.Name = "label2";
            label2.Size = new Size(61, 21);
            label2.TabIndex = 13;
            label2.Text = "Subject";
            // 
            // txtSubject
            // 
            txtSubject.Font = new Font("Segoe UI", 12F);
            txtSubject.Location = new Point(29, 312);
            txtSubject.Name = "txtSubject";
            txtSubject.PlaceholderText = "Subject you want to cleared";
            txtSubject.Size = new Size(300, 29);
            txtSubject.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.LightGray;
            label3.Location = new Point(29, 462);
            label3.Name = "label3";
            label3.Size = new Size(147, 21);
            label3.TabIndex = 17;
            label3.Text = "Choice Walk/Online";
            // 
            // txtChoice
            // 
            txtChoice.Font = new Font("Segoe UI", 12F);
            txtChoice.Location = new Point(29, 486);
            txtChoice.Name = "txtChoice";
            txtChoice.PlaceholderText = "Walk/Online";
            txtChoice.Size = new Size(300, 29);
            txtChoice.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.LightGray;
            label4.Location = new Point(29, 374);
            label4.Name = "label4";
            label4.Size = new Size(140, 21);
            label4.TabIndex = 15;
            label4.Text = "Select School Term";
            // 
            // txtTerm
            // 
            txtTerm.Font = new Font("Segoe UI", 12F);
            txtTerm.Location = new Point(29, 398);
            txtTerm.Name = "txtTerm";
            txtTerm.PlaceholderText = "1st SEM 2025-2026";
            txtTerm.Size = new Size(300, 29);
            txtTerm.TabIndex = 14;
            // 
            // DashboardForm
            // 
            BackColor = Color.FromArgb(45, 95, 170);
            ClientSize = new Size(884, 650);
            Controls.Add(label3);
            Controls.Add(txtChoice);
            Controls.Add(label4);
            Controls.Add(txtTerm);
            Controls.Add(label2);
            Controls.Add(txtSubject);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(txtCourse);
            Controls.Add(lblManage);
            Controls.Add(lblWelcome);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard - Krong University";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblUniversityName;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblManage;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Panel pnlCard5;
        private TextBox txtCourse;
        private Label label1;
        private Button button1;
        private Label label2;
        private TextBox txtSubject;
        private Label label3;
        private TextBox txtChoice;
        private Label label4;
        private TextBox txtTerm;
    }
}
