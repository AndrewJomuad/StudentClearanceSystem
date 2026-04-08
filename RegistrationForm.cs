using System;
using System.Runtime.Versioning;
using Microsoft.Data.SqlClient; // KEEP ONLY THIS ONE
// REMOVED: using System.Data.SqlClient; <--- This was the cause of the Ambiguous Reference error
using System.Windows.Forms;

namespace StudentClearanceSystem
{
    [SupportedOSPlatform("windows")]
    public partial class RegistrationForm : Form
    {
        // Connection string verified for PROJECTDB
        string connString = @"Data Source=ANDREW\SQLEXPRESS;Initial Catalog=PROJECTDB;Integrated Security=True;TrustServerCertificate=True";

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click_1(object sender, EventArgs e)
        {
            // 1. Validation
            if (string.IsNullOrEmpty(txtFullName.Text) || string.IsNullOrEmpty(txtEmail.Text) ||
                string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Database Logic
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // Using [User] in brackets to fix the syntax error near 'User'
                    string query = "INSERT INTO [User] (FullName, Email, Password) VALUES (@name, @email, @pass)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        // Your Student ID will start at 25 as configured in SSMS
                        MessageBox.Show("Registration Successful! Your ID starts at 0025.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoginForm login = new LoginForm();
                        login.Show();
                        this.Hide();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LblBackToLogin_Click_1(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}