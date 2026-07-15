using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class AdminComplaintsForm : Form
    {
        public AdminComplaintsForm()
        {
            InitializeComponent();
            LoadComplaints();
        }

        private void LoadComplaints()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, UserEmail, Title, Message, Status, Reply, CreatedAt FROM Complaints ORDER BY CreatedAt DESC";
                DataTable dt = new DataTable();
                dt.Load(new SQLiteCommand(sql, conn).ExecuteReader());
                dgvComplaints.DataSource = dt;
            }
            dgvComplaints.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Hide Id column (it exists now)
            if (dgvComplaints.Columns["Id"] != null)
                dgvComplaints.Columns["Id"].Visible = false;
        }

        private void btnReply_Click(object sender, EventArgs e)
        {
            if (dgvComplaints.CurrentRow == null) return;
            // Now "Id" column exists
            int id = Convert.ToInt32(dgvComplaints.CurrentRow.Cells["Id"].Value);
            string userEmail = dgvComplaints.CurrentRow.Cells["UserEmail"].Value.ToString();
            string currentReply = dgvComplaints.CurrentRow.Cells["Reply"]?.ToString();

            string reply = Microsoft.VisualBasic.Interaction.InputBox("Enter your reply:", "Reply to Complaint", currentReply);
            if (string.IsNullOrEmpty(reply)) return;

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Complaints SET Reply = @reply, Status = 'Resolved', RepliedAt = @date WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@reply", reply);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            InsertNotification(userEmail, $"Your complaint #{id} has been resolved. Reply: {reply}");
            LoadComplaints();
        }

        private void InsertNotification(string userEmail, string message)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO Notifications (UserEmail, Message, CreatedAt, IsRead)
                               VALUES (@email, @msg, @date, 0)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", userEmail);
                    cmd.Parameters.AddWithValue("@msg", message);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadComplaints();
        }
    }
}