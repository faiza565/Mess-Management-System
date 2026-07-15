using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class AdminMonthlyBillForm : Form
    {
        public AdminMonthlyBillForm()
        {
            InitializeComponent();
            dtpMonth.Value = DateTime.Now;
            dtpMonth.CustomFormat = "MMMM yyyy";
        }

        private void btnGenerate_Click_1(object sender, EventArgs e)
        {
            string monthYear = dtpMonth.Value.ToString("yyyy-MM");
            DataTable dt = new DataTable();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT UserEmail, SUM(TotalAmount) AS TotalAmount
                    FROM Orders
                    WHERE strftime('%Y-%m', OrderDate) = @month
                    GROUP BY UserEmail
                    ORDER BY TotalAmount DESC";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@month", monthYear);
                    dt.Load(cmd.ExecuteReader());
                }
            }
            dgvBills.DataSource = dt;
            dgvBills.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lblTotalAll.Text = $"Total Revenue: {ComputeTotal(dt):N0} Rs";
        }

        private decimal ComputeTotal(DataTable dt)
        {
            decimal total = 0;
            foreach (DataRow row in dt.Rows)
                total += Convert.ToDecimal(row["TotalAmount"]);
            return total;
        }

        private void btnClose_Click_1(object sender, EventArgs e) => this.Close();

        
    }
}