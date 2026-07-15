using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class AddEditUserForm : Form
    {
        private int? userId = null;

        public AddEditUserForm(int? id = null)
        {
            InitializeComponent();
            userId = id;
            if (id.HasValue) LoadUserData(id.Value);
            cmbRole.Items.AddRange(new[] { "User", "Admin", "ChefSupervisor" });
            cmbRole.SelectedIndex = 0;
        }

        private void LoadUserData(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Email, FullName, EmployeeNumber, ContactNumber, Role FROM Users WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtEmail.Text = reader["Email"].ToString();
                            txtFullName.Text = reader["FullName"].ToString();
                            txtEmpNo.Text = reader["EmployeeNumber"].ToString();
                            txtContact.Text = reader["ContactNumber"].ToString();
                            cmbRole.SelectedItem = reader["Role"].ToString();
                        }
                    }
                }
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string empNo = txtEmpNo.Text.Trim();
            string contact = txtContact.Text.Trim();
            string role = cmbRole.SelectedItem.ToString();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Email and Full Name are required.");
                return;
            }

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                if (userId.HasValue)
                {
                    // Update (password optional)
                    string sql;
                    if (string.IsNullOrEmpty(pass))
                        sql = @"UPDATE Users SET Email=@email, FullName=@name, EmployeeNumber=@emp, ContactNumber=@contact, Role=@role WHERE Id=@id";
                    else
                        sql = @"UPDATE Users SET Email=@email, Password=@pass, FullName=@name, EmployeeNumber=@emp, ContactNumber=@contact, Role=@role WHERE Id=@id";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        if (!string.IsNullOrEmpty(pass))
                            cmd.Parameters.AddWithValue("@pass", pass);
                        cmd.Parameters.AddWithValue("@name", fullName);
                        cmd.Parameters.AddWithValue("@emp", empNo);
                        cmd.Parameters.AddWithValue("@contact", contact);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.Parameters.AddWithValue("@id", userId.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(pass))
                    {
                        MessageBox.Show("Password required for new user.");
                        return;
                    }
                    string sql = @"INSERT INTO Users (Email, Password, FullName, EmployeeNumber, ContactNumber, Role)
                                   VALUES (@email, @pass, @name, @emp, @contact, @role)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@pass", pass);
                        cmd.Parameters.AddWithValue("@name", fullName);
                        cmd.Parameters.AddWithValue("@emp", empNo);
                        cmd.Parameters.AddWithValue("@contact", contact);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            MessageBox.Show("User saved.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click_1(object sender, EventArgs e) => this.Close();

       
       

    
    }
}