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
    public partial class ViewMenuForm : Form
    {

        public ViewMenuForm()
        {
            InitializeComponent();
            LoadMenu();
        }

        private void LoadMenu()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT Id, DayOfWeek, MealType, DishName, Price, ImagePath 
                               FROM MenuItems ORDER BY MealType, DayOfWeek";
                DataTable dt = new DataTable();
                dt.Load(new SQLiteCommand(sql, conn).ExecuteReader());
                dataGridView1.DataSource = dt;

                // Add an image column if not present
                if (!dataGridView1.Columns.Contains("Image"))
                {
                    DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                    imgCol.Name = "Image";
                    imgCol.HeaderText = "Picture";
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    dataGridView1.Columns.Insert(0, imgCol);
                }

                // Populate images from file paths
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    string imagePath = dataGridView1.Rows[i].Cells["ImagePath"].Value?.ToString();
                    if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                    {
                        try
                        {
                            dataGridView1.Rows[i].Cells["Image"].Value = Image.FromFile(imagePath);
                        }
                        catch { dataGridView1.Rows[i].Cells["Image"].Value = null; }
                    }
                    else
                        dataGridView1.Rows[i].Cells["Image"].Value = null;
                }
                dataGridView1.AutoResizeColumns();
            }
        }

        

        private void btnRefresh_Click_1(object sender, EventArgs e) => LoadMenu();
        

        }
    }


    

