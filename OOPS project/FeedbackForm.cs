using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class FeedbackForm : Form
    {
        private Person loggedUser;

        public FeedbackForm(Person user)
        {
            InitializeComponent();
            loggedUser = user;
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Please enter both title and message.");
                return;
            }

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Complaints (UserEmail, Title, Message, Status, CreatedAt)
                               VALUES (@email, @title, @msg, 'Pending', @date)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@msg", message);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }

            // Notify admin
            string adminEmail = GetAdminEmail();
            if (!string.IsNullOrEmpty(adminEmail))
            {
                InsertNotification(adminEmail, $"New complaint from {loggedUser.Email}: {title}");
            }

            MessageBox.Show("Thank you. Admin will respond shortly.");
            this.Close();
        }

        private string GetAdminEmail()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Email FROM Users WHERE Role = 'Admin' LIMIT 1";
                return new SQLiteCommand(sql, conn).ExecuteScalar()?.ToString();
            }
        }

        private void InsertNotification(string email, string message)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Notifications (UserEmail, Message, CreatedAt, IsRead)
                               VALUES (@email, @msg, @date, 0)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@msg", message);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

      
        
    }
}