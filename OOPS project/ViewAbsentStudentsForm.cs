using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class ViewAbsentStudentsForm : Form
    {
        public ViewAbsentStudentsForm()
        {
            InitializeComponent();
            LoadAbsentRecords();
        }

        private void LoadAbsentRecords()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT UserEmail, Date, 
                           CASE WHEN Breakfast = 0 THEN 'Breakfast ' ELSE '' END ||
                           CASE WHEN Lunch = 0 THEN 'Lunch ' ELSE '' END ||
                           CASE WHEN Dinner = 0 THEN 'Dinner' ELSE '' END AS MissedMeals
                    FROM MealAttendance
                    WHERE Breakfast = 0 OR Lunch = 0 OR Dinner = 0
                    ORDER BY Date DESC";
                DataTable dt = new DataTable();
                dt.Load(new SQLiteCommand(sql, conn).ExecuteReader());
                dataGridView1.DataSource = dt;
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e) => LoadAbsentRecords();

        
        
    }
}