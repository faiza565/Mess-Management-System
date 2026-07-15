using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class MonthlyBillForm : Form
    {
        private Person loggedUser;

        public MonthlyBillForm(Person user)
        {
            InitializeComponent();
            loggedUser = user;
            dtpMonth.Value = DateTime.Now;
            dtpMonth.CustomFormat = "MMMM yyyy";
        }

        private void btnGenerate_Click_1(object sender, EventArgs e)
        {
            string monthYear = dtpMonth.Value.ToString("yyyy-MM");
            decimal total = 0;

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT SUM(TotalAmount) AS Total 
                               FROM Orders 
                               WHERE UserEmail = @email AND strftime('%Y-%m', OrderDate) = @month";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                    cmd.Parameters.AddWithValue("@month", monthYear);
                    object result = cmd.ExecuteScalar();
                    total = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }

            lblTotal.Text = $"Total Bill for {dtpMonth.Value.ToString("MMMM yyyy")}: Rs {total:N0}";
        }

        private void btnClose_Click_1(object sender, EventArgs e) => this.Close();

        private void dungeonLabel2_Click(object sender, EventArgs e)
        {

        }

        
        
    
}
}