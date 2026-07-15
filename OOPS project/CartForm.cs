using System.Data;
using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class CartForm : Form
    {
        private Person loggedUser;

        public CartForm(Person user)
        {
            InitializeComponent();
            loggedUser = user;
            btnPlaceOrder.Click += btnPlaceOrder_Click_1;
            LoadCart();
        }

        private void LoadCart()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT Id, ItemName, Quantity, Price, (Quantity * Price) AS Subtotal 
                    FROM Cart 
                    WHERE UserEmail = @email";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    dgvCart.DataSource = dt;
                }
            }
            CalculateTotal();
            FormatGrid();
        }

        private void CalculateTotal()
        {
            int total = 0;
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.Cells["Subtotal"].Value != null)
                    total += Convert.ToInt32(row.Cells["Subtotal"].Value);
            }
            lblTotal.Text = $"Total: Rs {total}";
        }

        private void FormatGrid()
        {
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.ReadOnly = false;
            if (dgvCart.Columns["Id"] != null)
                dgvCart.Columns["Id"].Visible = false;
            if (dgvCart.Columns["Quantity"] != null)
                dgvCart.Columns["Quantity"].ReadOnly = false;
        }

        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvCart.Columns["Quantity"].Index && e.RowIndex >= 0)
            {
                int newQty = Convert.ToInt32(dgvCart.Rows[e.RowIndex].Cells["Quantity"].Value);
                if (newQty < 0) newQty = 0;
                int id = Convert.ToInt32(dgvCart.Rows[e.RowIndex].Cells["Id"].Value);
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE Cart SET Quantity = @qty WHERE Id = @id";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@qty", newQty);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadCart(); // refresh after update
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadCart();
        }


        private void btnPlaceOrder_Click_1(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            int total = 0;
            foreach (DataGridViewRow row in dgvCart.Rows)
                total += Convert.ToInt32(row.Cells["Subtotal"].Value);

            long orderId = 0;

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    // Insert into Orders
                    string orderSql = @"INSERT INTO Orders (UserEmail, OrderDate, TotalAmount, Status) 
                                VALUES (@email, @date, @total, 'Pending')";
                    using (var cmd = new SQLiteCommand(orderSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                        cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.ExecuteNonQuery();
                        orderId = conn.LastInsertRowId;
                    }

                    // Insert each item into OrderItems
                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        string itemSql = @"INSERT INTO OrderItems (OrderId, ItemName, Quantity, Price)
                                   VALUES (@orderId, @item, @qty, @price)";
                        using (var cmd = new SQLiteCommand(itemSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@orderId", orderId);
                            cmd.Parameters.AddWithValue("@item", row.Cells["ItemName"].Value);
                            cmd.Parameters.AddWithValue("@qty", row.Cells["Quantity"].Value);
                            cmd.Parameters.AddWithValue("@price", row.Cells["Price"].Value);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Clear cart
                    string clearSql = "DELETE FROM Cart WHERE UserEmail = @email";
                    using (var cmd = new SQLiteCommand(clearSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            } // connection closed here

            // Now outside transaction, send notification
            if (orderId > 0)
            {
                string chefEmail = GetChefEmail();
                if (!string.IsNullOrEmpty(chefEmail))
                {
                    InsertNotification(chefEmail, $"New order #{orderId} placed by {loggedUser.Email}. Total: Rs {total}");
                }
            }

            MessageBox.Show($"Order placed! Total: Rs {total}");
            this.Close();
        }
        private string? GetChefEmail()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Email FROM Users WHERE Role = 'ChefSupervisor' LIMIT 1";
                return new SQLiteCommand(sql, conn).ExecuteScalar()?.ToString();
            }
        }

        private void InsertNotification(string userEmail, string message)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Notifications (UserEmail, Message, CreatedAt, IsRead) VALUES (@email, @msg, @date, 0)";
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