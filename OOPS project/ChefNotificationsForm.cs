using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace OOPS_project
{
    public partial class ChefNotificationsForm : Form
    {
        private string chefEmail;

        public ChefNotificationsForm(string email)
        {
            InitializeComponent();
            chefEmail = email;
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, Message, CreatedAt FROM Notifications WHERE UserEmail = @email AND IsRead = 0 ORDER BY CreatedAt DESC";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", chefEmail);
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void btnMarkRead_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int notifId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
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
            LoadNotifications();
        }
    }
}
