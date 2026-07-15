using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class ManageUsersForm : Form
    {
        public ManageUsersForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, Email, FullName, EmployeeNumber, ContactNumber, Role FROM Users";
                DataTable dt = new DataTable();
                dt.Load(new SQLiteCommand(sql, conn).ExecuteReader());
                dataGridView1.DataSource = dt;
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            var addForm = new AddEditUserForm();
            if (addForm.ShowDialog() == DialogResult.OK)
                LoadUsers();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
        var editForm = new AddEditUserForm(id);
            if (editForm.ShowDialog() == DialogResult.OK)
                LoadUsers();
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);
            if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM Users WHERE Id = @id";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadUsers();
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e) => LoadUsers();

       
        

        

        }
    }

