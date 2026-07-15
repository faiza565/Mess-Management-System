using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class AdminReportsForm : Form
    {
        public AdminReportsForm()
        {
            InitializeComponent();
            LoadOrderReport();
            LoadMealReport();
            LoadStudentCount();
        }

        // ================= ORDER REPORT =================
        private void LoadOrderReport()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT Id, UserEmail, OrderDate, TotalAmount, Status 
                    FROM Orders 
                    ORDER BY OrderDate DESC";
                DataTable dt = new DataTable();
                dt.Load(new SQLiteCommand(sql, conn).ExecuteReader());
                dgvOrders.DataSource = dt;
            }
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvOrders.Columns["Id"] != null)
                dgvOrders.Columns["Id"].Visible = false;
        }

        private void btnRefreshOrders_Click(object sender, EventArgs e)
        {
            LoadOrderReport();
        }

        // ================= MEAL PATTERN REPORT =================
        private void LoadMealReport()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        UserEmail,
                        SUM(Breakfast) AS BreakfastCount,
                        SUM(Lunch) AS LunchCount,
                        SUM(Dinner) AS DinnerCount,
                        (SUM(Breakfast) + SUM(Lunch) + SUM(Dinner)) AS TotalMeals,
                        COUNT(DISTINCT Date) AS DaysPresent
                    FROM MealAttendance
                    GROUP BY UserEmail
                    ORDER BY TotalMeals DESC";
                DataTable dt = new DataTable();
                dt.Load(new SQLiteCommand(sql, conn).ExecuteReader());
                dgvMealReport.DataSource = dt;
            }
            dgvMealReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnRefreshMeals_Click(object sender, EventArgs e)
        {
            LoadMealReport();
        }

        // ================= STUDENT COUNT =================
        private void LoadStudentCount()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Users WHERE Role = 'User'";
                int count = Convert.ToInt32(new SQLiteCommand(sql, conn).ExecuteScalar());
                lblStudentCount.Text = $"Total Students: {count}";
            }
        }
    }
}