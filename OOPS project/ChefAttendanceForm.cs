using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class ChefAttendanceForm : Form
    {
        public ChefAttendanceForm()
        {
            InitializeComponent();
            LoadAttendance();
        }

        private void LoadAttendance()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        SUM(Breakfast) AS BreakfastCount,
                        SUM(Lunch) AS LunchCount,
                        SUM(Dinner) AS DinnerCount
                    FROM MealAttendance WHERE Date = @date";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@date", today);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblBreakfast.Text = $"Breakfast: {reader["BreakfastCount"]} people";
                            lblLunch.Text = $"Lunch: {reader["LunchCount"]} people";
                            lblDinner.Text = $"Dinner: {reader["DinnerCount"]} people";
                        }
                        else
                        {
                            // No record for today
                            lblBreakfast.Text = "Breakfast: 0 people";
                            lblLunch.Text = "Lunch: 0 people";
                            lblDinner.Text = "Dinner: 0 people";
                        }
                    }
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAttendance();   // refresh the counts
        }
    }
}