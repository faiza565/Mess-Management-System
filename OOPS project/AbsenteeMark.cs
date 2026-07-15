using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class AbsenteeMark : Form
    {
        private static readonly object dbLock = new object();  // ADDED: static lock for thread safety

        private Person loggedUser;
        private DateTime selectedDate;

        public AbsenteeMark(Person user, DateTime date)
        {
            InitializeComponent();
           
            DatabaseHelper.InitializeDatabase();
            loggedUser = user;
            selectedDate = date;

            toggleEdit1.ToggledChanged += ToggleChanged;
            toggleEdit2.ToggledChanged += ToggleChanged;
            toggleEdit3.ToggledChanged += ToggleChanged;

            LoadAttendance();
            UpdateToggleUI();
        }

        private void LoadAttendance()
        {
            lock (dbLock)   // wrap in lock
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT Breakfast, Lunch, Dinner FROM MealAttendance WHERE UserEmail = @email AND Date = @date";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                        cmd.Parameters.AddWithValue("@date", selectedDate.ToString("yyyy-MM-dd"));
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                toggleEdit1.Toggled = Convert.ToInt32(reader["Breakfast"]) == 1;
                                toggleEdit2.Toggled = Convert.ToInt32(reader["Lunch"]) == 1;
                                toggleEdit3.Toggled = Convert.ToInt32(reader["Dinner"]) == 1;
                            }
                        }
                    }
                }
            }
        }

        private void ToggleChanged()
        {
            SaveAttendance();
            UpdateToggleUI();
        }

        private void SaveAttendance()
        {
            lock (dbLock)   // wrap in lock
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT OR REPLACE INTO MealAttendance (UserEmail, Date, Breakfast, Lunch, Dinner)
                                   VALUES (@email, @date, @b, @l, @d)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", loggedUser.Email);
                        cmd.Parameters.AddWithValue("@date", selectedDate.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@b", toggleEdit1.Toggled ? 1 : 0);
                        cmd.Parameters.AddWithValue("@l", toggleEdit2.Toggled ? 1 : 0);
                        cmd.Parameters.AddWithValue("@d", toggleEdit3.Toggled ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void UpdateToggleUI()
        {
            UpdateToggle(toggleEdit1, label1, toggleEdit1.Toggled);
            UpdateToggle(toggleEdit2, label2, toggleEdit2.Toggled);
            UpdateToggle(toggleEdit3, label3, toggleEdit3.Toggled);
        }

        private void UpdateToggle(Control toggle, Label lbl, bool isOn)
        {
            toggle.BackColor = isOn ? Color.FromArgb(70, 180, 70) : Color.FromArgb(220, 70, 70);
            lbl.Text = isOn ? "Present" : "Absent";
            lbl.ForeColor = isOn ? Color.Lime : Color.Red;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            toggle.Refresh();
            lbl.Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MonthlyAttendance monthly = new MonthlyAttendance(loggedUser);
            monthly.ShowDialog();
        }
    }
}