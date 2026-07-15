using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class BreakfastItems : Form
    {
        private Person loggedUser;
        private bool _isValid = true;

        public BreakfastItems(Person user)
        {
            InitializeComponent();
            loggedUser = user;

            // 1. Time restriction check
            if (!IsMealTimeAllowed("Breakfast"))
            {
                MessageBox.Show("Breakfast can only be ordered between 6:00 AM and 10:30 AM.",
                                "Time Restriction",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                _isValid = false;
                return;
            }

            // 2. Attendance check
            if (!IsPresentForMeal("Breakfast"))
            {
                DialogResult res = MessageBox.Show(
                    "You are marked ABSENT for breakfast today.\n\nDo you want to update your attendance now?",
                    "Breakfast Not Available",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (res == DialogResult.Yes)
                {
                    var attForm = new AbsenteeMark(loggedUser, DateTime.Today);
                    attForm.ShowDialog();
                    if (!IsPresentForMeal("Breakfast"))
                    {
                        _isValid = false;
                    }
                    else
                    {
                        EnableButtons(true);
                    }
                }
                else
                {
                    _isValid = false;
                }
            }
            else
            {
                EnableButtons(true);
            }
            this.Text = "Breakfast Menu";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!_isValid)
                this.Close();
        }

        // ================= TIME & ATTENDANCE HELPERS =================
        private bool IsMealTimeAllowed(string mealType)
        {
            DateTime now = DateTime.Now;
            TimeSpan current = now.TimeOfDay;

            switch (mealType)
            {
                case "Breakfast":
                    return current >= new TimeSpan(6, 0, 0) && current <= new TimeSpan(10, 30, 0);
                case "Lunch":
                    return current >= new TimeSpan(12, 0, 0) && current <= new TimeSpan(15, 0, 0);
                case "Dinner":
                    return current >= new TimeSpan(19, 0, 0) && current <= new TimeSpan(22, 0, 0);
                default:
                    return false;
            }
        }

        private bool IsPresentForMeal(string mealType)
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = $"SELECT {mealType} FROM MealAttendance WHERE UserEmail = @email AND Date = @date";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                    cmd.Parameters.AddWithValue("@date", today);
                    object result = cmd.ExecuteScalar();
                    return result != null && Convert.ToInt32(result) == 1;
                }
            }
        }

        private void EnableButtons(bool enable)
        {
            // Enable/disable all manual buttons
            airButton1.Enabled = enable;
            airButton2.Enabled = enable;
            airButton4.Enabled = enable;
            airButton5.Enabled = enable;
            airButton6.Enabled = enable;
            airButton7.Enabled = enable;
        }

        // ================= EXISTING METHODS (UNCHANGED) =================
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            CartForm cartForm = new CartForm(loggedUser);
            cartForm.ShowDialog();
        }

        private int GetPriceFromDatabase(string dishName)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Price FROM MenuItems WHERE DayOfWeek = -1 AND MealType = 'Breakfast' AND DishName = @name";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", dishName);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        private void AddToCart(string itemName, int price)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string checkSql = "SELECT Id, Quantity FROM Cart WHERE UserEmail = @email AND ItemName = @item";
                using (var cmd = new SQLiteCommand(checkSql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                    cmd.Parameters.AddWithValue("@item", itemName);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int cartId = reader.GetInt32(0);
                            int oldQty = reader.GetInt32(1);
                            string updateSql = "UPDATE Cart SET Quantity = @qty WHERE Id = @id";
                            using (var cmd2 = new SQLiteCommand(updateSql, conn))
                            {
                                cmd2.Parameters.AddWithValue("@qty", oldQty + 1);
                                cmd2.Parameters.AddWithValue("@id", cartId);
                                cmd2.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string insertSql = @"INSERT INTO Cart (UserEmail, ItemName, Quantity, Price, DateAdded)
                                                 VALUES (@email, @item, 1, @price, @date)";
                            using (var cmd2 = new SQLiteCommand(insertSql, conn))
                            {
                                cmd2.Parameters.AddWithValue("@email", loggedUser.Email);
                                cmd2.Parameters.AddWithValue("@item", itemName);
                                cmd2.Parameters.AddWithValue("@price", price);
                                cmd2.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                                cmd2.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            MessageBox.Show($"Added {itemName} to cart.");
        }

        private void airButton1_Click(object sender, EventArgs e)
        {
            string dishName = "half egg fry";
            int price = GetPriceFromDatabase(dishName);
            AddToCart(dishName, price);
        }

        private void airButton2_Click(object sender, EventArgs e)
        {
            string dishName = "paratha";
            int price = GetPriceFromDatabase(dishName);
            AddToCart(dishName, price);
        }

        private void airButton4_Click(object sender, EventArgs e)
        {
            string dishName = "channa";
            int price = GetPriceFromDatabase(dishName);
            AddToCart(dishName, price);
        }

        private void airButton5_Click(object sender, EventArgs e)
        {
            string dishName = "muffins";
            int price = GetPriceFromDatabase(dishName);
            AddToCart(dishName, price);
        }

        private void airButton6_Click(object sender, EventArgs e)
        {
            string dishName = "pancake";
            int price = GetPriceFromDatabase(dishName);
            AddToCart(dishName, price);
        }

        private void airButton7_Click(object sender, EventArgs e)
        {
            string dishName = "peanut butter chia jam banana toast";
            int price = GetPriceFromDatabase(dishName);
            AddToCart(dishName, price);
        }
    }
}