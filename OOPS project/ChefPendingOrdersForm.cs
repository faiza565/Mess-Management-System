using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class ChefPendingOrdersForm : Form
    {
        public ChefPendingOrdersForm()
        {
            InitializeComponent();
            LoadOrders();
        }
        private void LoadOrders()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, UserEmail, OrderDate, TotalAmount, Status FROM Orders WHERE Status IN ('Pending', 'Preparing')";
                DataTable dt = new DataTable();
                dt.Load(new SQLiteCommand(sql, conn).ExecuteReader());
                dataGridView1.DataSource = dt;
            }
        }

        private void btnMarkPreparing_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int orderId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
            UpdateOrderStatus(orderId, "Preparing");
            LoadOrders();
        }

        private void btnMarkReady_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int orderId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
            string userEmail = dataGridView1.CurrentRow.Cells["UserEmail"].Value.ToString();
            UpdateOrderStatus(orderId, "Ready");
            // Notify student
            InsertNotification(userEmail, $"Your order #{orderId} is ready for pickup!");
            LoadOrders();
        }

        private void UpdateOrderStatus(int orderId, string status)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Orders SET Status = @status WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void InsertNotification(string userEmail, string message)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Notifications (UserEmail, Message, CreatedAt) VALUES (@email, @msg, @date)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", userEmail);
                    cmd.Parameters.AddWithValue("@msg", message);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

       
    }
}