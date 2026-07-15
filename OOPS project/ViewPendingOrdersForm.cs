using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class ViewPendingOrdersForm : Form
    {
        public ViewPendingOrdersForm()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, UserEmail, OrderDate, TotalAmount FROM Orders WHERE Status = 'Pending'";
                DataTable dt = new DataTable();
                dt.Load(new SQLiteCommand(sql, conn).ExecuteReader());
                dataGridView1.DataSource = dt;
            }
        }

        private void btnMarkCompleted_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int orderId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Orders SET Status = 'Completed' WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadOrders();
            MessageBox.Show("Order marked as completed.");
        }

        private void btnRefresh_Click_1(object sender, EventArgs e) => LoadOrders();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
        
    }
}