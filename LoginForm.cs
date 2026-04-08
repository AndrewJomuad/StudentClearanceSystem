using Microsoft.Data.SqlClient;
using System;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace StudentClearanceSystem
{
    [SupportedOSPlatform("windows")]
    public partial class LoginForm : Form
    {
        string connString = @"Data Source=ANDREW\SQLEXPRESS;Initial Catalog=PROJECTDB;Integrated Security=True;TrustServerCertificate=True";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string input = txtEmail.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both your Identifier and Password.", "Login Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // Changed query to SELECT both columns needed for the Dashboard
                    string query = "SELECT FullName, [Student ID] FROM [User] WHERE (Email = @input OR [Student ID] = @input) AND Password = @pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@input", input);
                        cmd.Parameters.AddWithValue("@pass", password);

                        conn.Open();

                        // Using ExecuteReader instead of ExecuteScalar to get multiple columns
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Retrieve values from the database
                                string studentName = reader["FullName"].ToString();
                                decimal studentId = Convert.ToDecimal(reader["Student ID"]);

                                MessageBox.Show($"Welcome back, {studentName}!", "UCLM Portal", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // FIX: Pass BOTH the name and the decimal ID to the DashboardForm
                                DashboardForm dash = new DashboardForm(studentName, studentId);

                                dash.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Email/ID or Password.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Register_Click(object sender, EventArgs e)
        {
            RegistrationForm reg = new RegistrationForm();
            reg.Show();
            this.Hide();
        }

        private void LblBackToWebsite_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}