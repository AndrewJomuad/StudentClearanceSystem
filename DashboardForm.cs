using System;
using System.Windows.Forms;
using System.Drawing;
using Microsoft.Data.SqlClient;

namespace StudentClearanceSystem
{
    public partial class DashboardForm : Form
    {
        private string currentStudentName;
        private decimal currentStudentId; // Store the actual ID here

        private string connectionString = @"Data Source=ANDREW\SQLEXPRESS;Initial Catalog=PROJECTDB;Integrated Security=True;TrustServerCertificate=True";

        // Updated Constructor to accept both name and ID
        public DashboardForm(string name, decimal id)
        {
            InitializeComponent();
            this.currentStudentName = name;
            this.currentStudentId = id; // Save the ID from the login

            this.lblUserName.Text = name;
            this.lblWelcome.Text = "Welcome, " + name + "!";

            SetupStatusCards();
            SetupNotifications();

            // CRITICAL: Bring the submit button to front so it's not hidden by panels
  
        }

        private void SetupStatusCards()
        {
            // Clear existing cards to prevent stacking if refreshed
   

            string[] offices = { "1. DEAN'S OFFICE", "2. STUDENT AFFAIRS (SAO)", "3. LIBRARY", "4. REGISTRAR", "5. FINANCE/CASHIER" };
            string[] statuses = { "Approved", "PENDING", "CLEAR", "Processing", "CLEAR" };
            Color[] colors = { Color.LightGreen, Color.Orange, Color.LightBlue, Color.DeepSkyBlue, Color.LightGreen };

            for (int i = 0; i < offices.Length; i++)
            {
                var card = new Panel
                {
                    Size = new Size(110, 180),
                    Location = new Point(20 + (i * 125), 100),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(40, 80, 140)
                };

                var lblOffice = new Label { Text = offices[i], Dock = DockStyle.Bottom, Height = 40, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 7, FontStyle.Bold) };
                var lblStatus = new Label { Text = "Status: " + statuses[i], Dock = DockStyle.Top, Height = 20, ForeColor = colors[i], TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 7) };

                card.Controls.Add(lblOffice);
                card.Controls.Add(lblStatus);

                // FIX: Add the card to the panel container so it is visible

            }
        }

        private void SetupNotifications()
        {

            string[] alerts = { "Settle Balance: $50 at FINANCE OFFICE", "Return overdue library book \"Algorithms 101\"", "Complete Exit Survey for SAO" };

            for (int i = 0; i < alerts.Length; i++)
            {
                var alertPanel = new Panel
                {
                    Size = new Size(210, 80),
                    Location = new Point(20, 60 + (i * 90)),
                    BackColor = Color.FromArgb(25, 55, 110),
                    Padding = new Padding(10)
                };

                var lblAlert = new Label { Text = alerts[i], Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI", 9) };
                alertPanel.Controls.Add(lblAlert);

                // FIX: Add the alert to the notification panel

            }
        }

        private void btnSubmitRequest_Click_1(object sender, EventArgs e)
        {
            string query = "INSERT INTO [Clearance Submission] (StudentID, Department, SubjectName, SchoolTerm, SubmissionType) " +
                           "VALUES (@id, @dept, @sub, @term, @type)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Use the currentStudentId stored from login
                        cmd.Parameters.Add("@id", System.Data.SqlDbType.Decimal).Value = this.currentStudentId;

                        cmd.Parameters.AddWithValue("@dept", txtCourse.Text);
                        cmd.Parameters.AddWithValue("@sub", txtSubject.Text);
                        cmd.Parameters.AddWithValue("@term", txtTerm.Text);
                        cmd.Parameters.AddWithValue("@type", txtChoice.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Clearance Request Successfully Saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSignOut_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}