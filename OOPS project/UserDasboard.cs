using ReaLTaiizor.Controls;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace OOPS_project
{
    public partial class UserDasboard : Form
    {
        private Person loggedUser;

        public UserDasboard()
        {
            InitializeComponent();
        }

        public UserDasboard(Person user)
        {
            InitializeComponent();
            this.BackColor = Color.LightGreen;
            loggedUser = user;
            wmpProfile.uiMode = "None";           // <-- ADD THIS
            wmpProfile.stretchToFit = true;
            wmpProfile.enableContextMenu = false;
            LoadUserData();
            LoadProfileMedia();

            // Make the media player control rounded? Not easily, but we'll skip.
            // click to change profile
            btnChangeAvatar.Click += btnChangeAvatar_Click;
            materialCard1.Paint += MaterialCard1_Paint;
            RoundAndBorderMaterialCard(materialCard1, 50, Color.Cyan, 2);
            RoundAndBorderMaterialCard(materialCard2, 50, Color.Cyan, 2);
            RoundAndBorderMaterialCard(materialCard3, 50, Color.Cyan, 2);
            RoundAndBorderMaterialCard(materialCard4, 50, Color.Cyan, 2);
            RoundAndBorderMaterialCard(materialCard5, 50, Color.Cyan, 2);

            RoundPictureBox(pictureBox1, 40);
            RoundPictureBox(pictureBox2, 40);
            RoundPictureBox(pictureBox3, 40);
            RoundPictureBox(pictureBox4, 40);
            timerMealIndicator.Start();

        }

        //MEAL TIME
        private void timerMealIndicator_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            string message = GetMealStatus(now);
            lblMealTimer.Text = message;
        }

        private string GetMealStatus(DateTime now)
        {
            // Meal time windows
            TimeSpan breakfastStart = new TimeSpan(6, 0, 0);
            TimeSpan breakfastEnd = new TimeSpan(10, 30, 0);
            TimeSpan lunchStart = new TimeSpan(12, 0, 0);
            TimeSpan lunchEnd = new TimeSpan(15, 0, 0);
            TimeSpan dinnerStart = new TimeSpan(19, 0, 0);
            TimeSpan dinnerEnd = new TimeSpan(22, 0, 0);

            TimeSpan current = now.TimeOfDay;

            // Check if within any meal window
            if (current >= breakfastStart && current <= breakfastEnd)
            {
                TimeSpan remaining = breakfastEnd - current;
                return $"🍳 Breakfast ends in {FormatTimeSpan(remaining)}";
            }
            else if (current >= lunchStart && current <= lunchEnd)
            {
                TimeSpan remaining = lunchEnd - current;
                return $"🍛 Lunch ends in {FormatTimeSpan(remaining)}";
            }
            else if (current >= dinnerStart && current <= dinnerEnd)
            {
                TimeSpan remaining = dinnerEnd - current;
                return $"🍽️ Dinner ends in {FormatTimeSpan(remaining)}";
            }
            else
            {
                // Find next meal start time
                DateTime nextMeal = GetNextMealStart(now);
                TimeSpan remaining = nextMeal - now;
                string mealName = GetNextMealName(now);
                return $"{mealName} available in {FormatTimeSpan(remaining)}";
            }
        }

        private string FormatTimeSpan(TimeSpan ts)
        {
            if (ts.TotalMinutes < 1)
                return "less than a minute";
            else if (ts.TotalHours >= 1)
                return $"{ts.Hours}h {ts.Minutes}m";
            else
                return $"{ts.Minutes}m";
        }

        private DateTime GetNextMealStart(DateTime now)
        {
            DateTime today = now.Date;
            TimeSpan breakfastStart = new TimeSpan(6, 0, 0);
            TimeSpan lunchStart = new TimeSpan(12, 0, 0);
            TimeSpan dinnerStart = new TimeSpan(19, 0, 0);

            if (now.TimeOfDay < breakfastStart)
                return today.Add(breakfastStart);
            else if (now.TimeOfDay < lunchStart)
                return today.Add(lunchStart);
            else if (now.TimeOfDay < dinnerStart)
                return today.Add(dinnerStart);
            else
                return today.AddDays(1).Add(breakfastStart); // next day breakfast
        }

        private string GetNextMealName(DateTime now)
        {
            if (now.TimeOfDay < new TimeSpan(6, 0, 0))
                return "🍳 Breakfast";
            else if (now.TimeOfDay < new TimeSpan(12, 0, 0))
                return "🍛 Lunch";
            else if (now.TimeOfDay < new TimeSpan(19, 0, 0))
                return "🍽️ Dinner";
            else
                return "🍳 Tomorrow's Breakfast";
        }

        // ========== USER DETAILS ==========
        private void LoadUserData()
        {
            lblName.Text = $"Name: {loggedUser.FullName}";
            lblEmpNo.Text = $"Emp No: {loggedUser.EmployeeNumber}";
            lblContact.Text = $"Contact: {loggedUser.ContactNumber}";
            lblEmail.Text = $"Email: {loggedUser.Email}";
        }

        // ========== PROFILE MEDIA (IMAGE OR VIDEO) ==========
        private string GetProfileMediaBasePath()
        {
            string folder = Path.Combine(Application.StartupPath, "Profiles");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
            return Path.Combine(folder, loggedUser.Email);
        }

        // Make materialCard1 corners rounded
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
        private void LoadProfileMedia()
        {
            string basePath = GetProfileMediaBasePath();
            string imagePath = basePath + ".png";
            string videoPath = basePath + ".mp4";

            if (File.Exists(videoPath))
            {
                wmpProfile.URL = videoPath;
                wmpProfile.Ctlcontrols.play();
                wmpProfile.settings.setMode("loop", true);
                wmpProfile.uiMode = "None";               // <-- ADD THIS
                wmpProfile.stretchToFit = true;          // optional: fill control
                wmpProfile.enableContextMenu = false;    // optional: disable right-click
            }
            else if (File.Exists(imagePath))
            {
                wmpProfile.URL = imagePath;
                wmpProfile.uiMode = "None";
                wmpProfile.stretchToFit = true;
                // Windows Media Player will display static image or animate GIF
                // It doesn't auto‑loop images, but that's fine.
            }
            else
            {
                wmpProfile.URL = null; // empty
            }
        }



        private void MaterialCard1_Paint(object sender, PaintEventArgs e)
        {
            MaterialCard card = sender as MaterialCard;
            if (card == null) return;

            // Make sure corners are rounded (MaterialCard already has Radius)
            // Draw a border
            using (Pen pen = new Pen(Color.Cyan, 2))  // change colour & thickness
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        // ========== CLICK EVENT – SELECT IMAGE OR VIDEO ==========
        private void wmpProfile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Media Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.mp4;*.avi;*.mov";
                ofd.Title = "Select profile image or video";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string sourceFile = ofd.FileName;
                    string ext = Path.GetExtension(sourceFile).ToLower();
                    string basePath = GetProfileMediaBasePath();

                    if (ext == ".mp4" || ext == ".avi" || ext == ".mov")
                    {
                        // Save as video
                        string destFile = basePath + ".mp4";
                        if (File.Exists(basePath + ".png")) File.Delete(basePath + ".png");
                        File.Copy(sourceFile, destFile, true);
                        wmpProfile.URL = destFile;
                        wmpProfile.Ctlcontrols.play();
                        wmpProfile.settings.setMode("loop", true);
                        MessageBox.Show("Video avatar saved.");
                    }
                    else
                    {
                        // Save as image (convert to PNG to keep GIF animation? Actually GIF will be saved as PNG and lose animation.
                        // To preserve GIF animation, we need to save as .gif, but then LoadProfileMedia would need to know.
                        // For simplicity, we'll save images as PNG (GIF will become static). 
                        // If you want to keep GIF animation, let me know.
                        string destFile = basePath + ".png";
                        if (File.Exists(basePath + ".mp4")) File.Delete(basePath + ".mp4");
                        using (var img = Image.FromFile(sourceFile))
                        {
                            img.Save(destFile, System.Drawing.Imaging.ImageFormat.Png);
                        }
                        wmpProfile.URL = destFile;
                        MessageBox.Show("Image avatar saved.");
                    }
                }
            }
        }

        // ========== LOGOUT ==========
        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            this.Close();
            Application.Restart();
        }

        private void btnChangeAvatar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Media Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.mp4;*.avi;*.mov";
                ofd.Title = "Select profile image or video";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string sourceFile = ofd.FileName;
                    string ext = Path.GetExtension(sourceFile).ToLower();
                    string basePath = GetProfileMediaBasePath();

                    // Release current media file
                    wmpProfile.Ctlcontrols.stop();
                    wmpProfile.URL = null;
                    System.Threading.Thread.Sleep(100); // brief pause to ensure file release

                    if (ext == ".mp4" || ext == ".avi" || ext == ".mov")
                    {
                        string destFile = basePath + ".mp4";
                        // Delete old files (image and video) to avoid conflicts
                        if (File.Exists(basePath + ".png"))
                            File.Delete(basePath + ".png");
                        if (File.Exists(destFile))
                            File.Delete(destFile);
                        File.Copy(sourceFile, destFile, true);
                        wmpProfile.URL = destFile;
                        wmpProfile.Ctlcontrols.play();
                        wmpProfile.settings.setMode("loop", true);
                        MessageBox.Show("Video avatar saved.");
                    }
                    else
                    {
                        string destFile = basePath + ".png";
                        if (File.Exists(basePath + ".mp4"))
                            File.Delete(basePath + ".mp4");
                        if (File.Exists(destFile))
                            File.Delete(destFile);
                        using (var img = Image.FromFile(sourceFile))
                        {
                            img.Save(destFile, System.Drawing.Imaging.ImageFormat.Png);
                        }
                        wmpProfile.URL = destFile;
                        MessageBox.Show("Image avatar saved.");
                    }
                }
            }
        }

        private void lblContact_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblEmpNo_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void UserDasboard_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            MenuForm form = new MenuForm(loggedUser);
            form.ShowDialog();
        }


        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            DessertsForm desserts = new DessertsForm(loggedUser);
            desserts.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            AbsenteeMark form = new AbsenteeMark(loggedUser, DateTime.Today);
            form.ShowDialog();
        }

        private void airButton1_Click(object sender, EventArgs e)
        {
            NotificationsForm notifForm = new NotificationsForm(loggedUser.Email);
            notifForm.ShowDialog();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            var feedback = new FeedbackForm(loggedUser);
            feedback.ShowDialog();

        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            CartForm cart = new CartForm(loggedUser);
            cart.ShowDialog();
        }

        private void btnMonthlyBill_Click(object sender, EventArgs e)
        {
            MonthlyBillForm billForm = new MonthlyBillForm(loggedUser);
            billForm.ShowDialog();
        }

        private void btnHamburger_Click(object sender, EventArgs e)
        {
            if (sidebarPanel.Visible == true)
            {
                sidebarPanel.Visible = false;

            }
            else
            {
                sidebarPanel.Visible = true;
            }
        }

        private void lblMealTimer_Click(object sender, EventArgs e)
        {

        }
    }
}