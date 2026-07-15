using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class ChefDasboard : Form

    {
        private Person loggedUser;

        public ChefDasboard(Person user)
        {
            InitializeComponent();
            loggedUser = user;
        }

       

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadFormIntoPanel(Form form)
        {
            if (form == null || form.IsDisposed)
            {
                MessageBox.Show("Cannot load an empty or disposed form.");
                return;
            }

            panelContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Add(form);
            form.Show();
        }

        private void foreverButtonSticky1_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ChefPendingOrdersForm());
           

        }

        private void foreverButtonSticky2_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ChefAttendanceForm());
        }

        private void foreverButtonSticky3_Click(object sender, EventArgs e)

        {
            if (loggedUser == null)
            {
                MessageBox.Show("User not logged in. Please restart the application.");
                return;
            }
            LoadFormIntoPanel(new ChefNotificationsForm(loggedUser.Email));
        }

        private void foreverButtonSticky4_Click(object sender, EventArgs e)
        {
            LoadFormIntoPanel(new ChefPendingOrdersForm());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Restart();
        }
    }
}
