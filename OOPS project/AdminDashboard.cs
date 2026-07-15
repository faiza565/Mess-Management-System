using System;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class AdminDashboard : Form
    {
        private Person loggedUser;

        public AdminDashboard()
        {
            InitializeComponent();
        }

        public AdminDashboard(Person user)
        {
            InitializeComponent();
            loggedUser = user;
            // Display welcome message (assuming you have a Label named lblWelcome)
            if (lblWelcome != null)
                lblWelcome.Text = $"Welcome, {loggedUser.FullName}";
        }

        // Helper method to load a form inside the content panel
        private void LoadFormIntoPanel(Form form)
        {
            panelContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Add(form);
            form.Show();
        }

        // View Menu
        private void materialButton1_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ViewMenuForm());
        }

        // Add Menu Item
        private void materialButton2_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new AddMenuItemForm());
        }

        // Pending Orders
        private void materialButton3_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ViewPendingOrdersForm());
        }

        // Absent Students
        private void materialButton4_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ViewAbsentStudentsForm());
        }

        // Manage Users
        private void materialButton5_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ManageUsersForm());
        }

        // Logout (assuming materialButton6 is logout)
        private void materialButton6_Click(object sender, EventArgs e)
        {
            this.Close();
            // Optionally reopen login form
            Application.Restart();
        }

        // If materialButton7 exists, you can assign another feature or ignore
        private void materialButton7_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new AdminComplaintsForm());
            // Optional: extra feature (e.g., View Reports)
        }

        // Leave empty event handlers for designer-generated methods
        private void parrotSlidingPanel1_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            NotificationsForm notifForm = new NotificationsForm(loggedUser.Email);
            notifForm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            AdminReportsForm adminReportsForm = new AdminReportsForm();
            adminReportsForm.ShowDialog();
        }

        private void btnMonthlyReport_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new AdminMonthlyBillForm());
        }
    }
}