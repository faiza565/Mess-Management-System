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
    public partial class ExtraServices : Form
    {
        private Person loggedUser;
        public ExtraServices(Person user)

        {
            InitializeComponent();
            loggedUser = user;
            this.Text = "Extra Services - Fast Food & Drinks";
            LoadExtraItems();
        }

        private void LoadExtraItems()
        {
            flowLayoutPanelExtra.Controls.Clear();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Name, Price, ImagePath FROM ExtraItems";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string name = reader["Name"].ToString();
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
                                throw new Exception(); // force placeholder
                        }
                        catch
                        {
                            // Gray placeholder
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

                        flowLayoutPanelExtra.Controls.Add(itemPanel);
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

  