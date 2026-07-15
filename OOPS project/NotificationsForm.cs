using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class NotificationsForm : Form
    {
        private string userEmail;   // class-level field to store the email

        // Parameterless constructor (optional, may be needed for designer)
        public NotificationsForm()
        {
            InitializeComponent();
        }

        // Parameterized constructor – this is the one you call
        public NotificationsForm(string email)
        {
            InitializeComponent();
            userEmail = email;
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, Message, CreatedAt, IsRead FROM Notifications WHERE UserEmail = @email ORDER BY CreatedAt DESC";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", userEmail);
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dgvNotifications.DataSource = dt;
                }
            }
            // Hide Id and IsRead columns if needed
            if (dgvNotifications.Columns["Id"] != null)
                dgvNotifications.Columns["Id"].Visible = false;
            if (dgvNotifications.Columns["IsRead"] != null)
                dgvNotifications.Columns["IsRead"].Visible = false;
        }

        private void btnMarkRead_Click_1(object sender, EventArgs e)
        {
            if (dgvNotifications.CurrentRow == null) return;
            int notifId = Convert.ToInt32(dgvNotifications.CurrentRow.Cells["Id"].Value);
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Notifications SET IsRead = 1 WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", notifId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadNotifications(); // refresh
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void dgvNotifications_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



      
        
    }
}