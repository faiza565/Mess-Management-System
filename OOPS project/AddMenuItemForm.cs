using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class AddMenuItemForm : Form
    {
        public AddMenuItemForm()
        {
            InitializeComponent();
            cmbMealType.Items.AddRange(new[] { "Breakfast", "Lunch", "Dinner" });
            cmbDayOfWeek.Items.AddRange(new[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            cmbDayOfWeek.SelectedIndex = 0;
            cmbMealType.SelectedIndex = 0;
            cmbDayOfWeek.Enabled = false; // Breakfast has no day
        }

        private void cmbMealType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDayOfWeek.Enabled = cmbMealType.SelectedItem.ToString() != "Breakfast";
        }

        private void btnBrowse_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string sourcePath = ofd.FileName;
                    string destFolder = Path.Combine(Application.StartupPath, "Images", "MenuItems");
                    if (!Directory.Exists(destFolder))
                        Directory.CreateDirectory(destFolder);
                    string destFileName = Guid.NewGuid().ToString() + Path.GetExtension(sourcePath);
                    string destPath = Path.Combine(destFolder, destFileName);
                    File.Copy(sourcePath, destPath, true);
                    txtImagePath.Text = $"Images/MenuItems/{destFileName}";
                    pictureBoxPreview.Image = Image.FromFile(sourcePath);
                }
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            string mealType = cmbMealType.SelectedItem.ToString();
            int dayOfWeek = mealType == "Breakfast" ? -1 : cmbDayOfWeek.SelectedIndex;
            string dishName = txtDishName.Text.Trim();
            if (string.IsNullOrEmpty(dishName))
            {
                MessageBox.Show("Dish name is required.");
                return;
            }
            int price = (int)nudPrice.Value;
            string imagePath = txtImagePath.Text.Trim();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO MenuItems (DayOfWeek, MealType, DishName, Price, ImagePath)
                               VALUES (@day, @type, @name, @price, @img)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@day", dayOfWeek);
                    cmd.Parameters.AddWithValue("@type", mealType);
                    cmd.Parameters.AddWithValue("@name", dishName);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@img", imagePath);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Menu item added.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click_1(object sender, EventArgs e) => this.Close();

        private void cmbDayOfWeek_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbMealType_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}