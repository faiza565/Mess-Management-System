using ReaLTaiizor.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class MenuForm : Form
    {
        private Person loggedUser; // optional: store if needed later

        public MenuForm()
        {
            InitializeComponent();
        }

        // Add this constructor
        public MenuForm(Person user)
        {
            InitializeComponent();
            loggedUser = user;
            this.BackColor = Color.FromArgb(255, 255, 150); // bright pastel yellow
                                                            // You can now use loggedUser.Email, etc. to load personalised menu

            RoundAndBorderMaterialCard(materialCard1, 50, Color.Cyan, 2);
            RoundAndBorderMaterialCard(materialCard2, 50, Color.Cyan, 2);
            RoundAndBorderMaterialCard(materialCard3, 50, Color.Cyan, 2);
            RoundAndBorderMaterialCard(materialCard4, 50, Color.Cyan, 2);


            RoundPictureBox(pictureBox1, 40);
            RoundPictureBox(pictureBox2, 40);
            RoundPictureBox(pictureBox3, 40);
            RoundPictureBox(pictureBox4, 40);
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            BreakfastItems breakfastForm = new BreakfastItems(loggedUser);
            breakfastForm.ShowDialog();
        }

        private void RoundAndBorderMaterialCard(MaterialCard card, int radius, Color borderColor, float borderWidth)
        {
            // Create rounded region
            GraphicsPath path = new GraphicsPath();
            Rectangle rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            card.Region = new Region(path);

            // Draw border on paint
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(borderColor, borderWidth))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };

            // Reapply when resized
            card.Resize += (s, e) => RoundAndBorderMaterialCard(card, radius, borderColor, borderWidth);
        }

        //Round picture box
        private void RoundPictureBox(PictureBox pic, int radius)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            Rectangle rect = new Rectangle(0, 0, pic.Width - 1, pic.Height - 1);
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            pic.Region = new Region(path);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            LunchItems lunchForm = new LunchItems(loggedUser);
            lunchForm.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            ExtraServices extraForm = new ExtraServices(loggedUser);
            extraForm.ShowDialog();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            DinnerItems dinnerForm = new DinnerItems(loggedUser);
            dinnerForm.ShowDialog();
        }
    }
}


