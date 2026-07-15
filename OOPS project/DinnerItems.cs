using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class DinnerItems : Form
    {
        private Person loggedUser;
        private bool _isValid = true;

        public DinnerItems(Person user)
        {
            InitializeComponent();
            loggedUser = user;

            // 1. TIME RESTRICTION (Dinner: 7:00 PM – 10:00 PM)
            if (!IsMealTimeAllowed("Dinner"))
            {
                MessageBox.Show("Dinner can only be ordered between 7:00 PM and 10:00 PM.",
                                "Time Restriction",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                _isValid = false;
                return;
            }

            // 2. ATTENDANCE CHECK
            if (!IsPresentForMeal("Dinner"))
            {
                DialogResult res = MessageBox.Show(
                    "You are marked ABSENT for dinner today.\n\nDo you want to update your attendance now?",
                    "Dinner Not Available",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (res == DialogResult.Yes)
                {
                    var attForm = new AbsenteeMark(loggedUser, DateTime.Today);
                    attForm.ShowDialog();
                    if (!IsPresentForMeal("Dinner"))
                    {
                        _isValid = false;
                    }
                    else
                    {
                        this.Text = $"Dinner Menu - {DateTime.Now:dddd}";
                        LoadDinnerItems();
                    }
                }
                else
                {
                    _isValid = false;
                }
            }
            else
            {
                this.Text = $"Dinner Menu - {DateTime.Now:dddd}";
                LoadDinnerItems();
            }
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

        // ================= EXISTING METHODS (unchanged, except they now use the helpers) =================
        private void LoadDinnerItems()
        {
            int today = (int)DateTime.Now.DayOfWeek;
            flowLayoutPanelDinner.Controls.Clear();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT DishName, Price, ImagePath FROM MenuItems WHERE DayOfWeek = @day AND MealType = 'Dinner'";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@day", today);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader["DishName"].ToString();
                            int price = Convert.ToInt32(reader["Price"]);
                            string imagePath = reader["ImagePath"]?.ToString();

                            Panel itemPanel = new Panel();
                            itemPanel.Size = new Size(400, 120);
                            itemPanel.BorderStyle = BorderStyle.FixedSingle;
                            itemPanel.Margin = new Padding(10);
                            itemPanel.BackColor = Color.White;

                            PictureBox pb = new PictureBox();
                            pb.Size = new Size(100, 100);
                            pb.Location = new Point(10, 10);
                            pb.SizeMode = PictureBoxSizeMode.Zoom;
                            try
                            {
                                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                                    pb.Image = Image.FromFile(imagePath);
                                else
                                    throw new Exception();
                            }
                            catch
                            {
                                Bitmap bmp = new Bitmap(100, 100);
                                using (Graphics g = Graphics.FromImage(bmp))
                                    g.Clear(Color.LightGray);
                                pb.Image = bmp;
                            }

                            Label lblName = new Label();
                            lblName.Text = name;
                            lblName.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                            lblName.Location = new Point(120, 15);
                            lblName.AutoSize = true;

                            Label lblPrice = new Label();
                            lblPrice.Text = $"Rs {price}";
                            lblPrice.Font = new Font("Segoe UI", 10);
                            lblPrice.Location = new Point(120, 45);
                            lblPrice.AutoSize = true;

                            Button btnAdd = new Button();
                            btnAdd.Text = "Add to Cart";
                            btnAdd.Size = new Size(100, 35);
                            btnAdd.Location = new Point(280, 65);
                            btnAdd.Tag = name;
                            btnAdd.Click += (s, e) => AddToCart(name, price);

                            itemPanel.Controls.Add(pb);
                            itemPanel.Controls.Add(lblName);
                            itemPanel.Controls.Add(lblPrice);
                            itemPanel.Controls.Add(btnAdd);

                            flowLayoutPanelDinner.Controls.Add(itemPanel);
                        }
                    }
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
    }
}