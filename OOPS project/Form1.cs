using ReaLTaiizor.Controls;
using System.Drawing.Drawing2D;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OOPS_project
{
    public partial class Form1 : Form
    {
        

        Size size2, size3, size4;
        Point loc2, loc3, loc4;
        private Role? selectedRole = null;


        private System.Windows.Forms.Timer neonTimer;
        private int neonColorIndex = 0;
        private List<Color> neonColors;
        private PictureBox currentNeonBox;

        private System.Windows.Forms.Panel neonBorderPanel;
        private System.Windows.Forms.Timer chaseTimer;
        private int dashOffset = 0;
        private Color neonColor = Color.Yellow;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            // Create a panel behind label3 that will draw the neon chase border
            neonBorderPanel = new System.Windows.Forms.Panel();
            neonBorderPanel.Parent = pictureBox1;   // for transparency over your background
            neonBorderPanel.BackColor = Color.Transparent;
            neonBorderPanel.Size = new Size(label3.Width + 30, label3.Height + 15);
            neonBorderPanel.Location = new Point(label3.Left - 15, label3.Top - 7);
            neonBorderPanel.Paint += NeonBorderPanel_Paint;

            // Make sure the panel is behind the label
            neonBorderPanel.SendToBack();
            neonBorderPanel.Visible = true;

            // Timer for the moving dashes
            chaseTimer = new System.Windows.Forms.Timer();
            chaseTimer.Interval = 50;   // 50ms = fast movement
            chaseTimer.Tick += ChaseTimer_Tick;
            chaseTimer.Stop();



            neonTimer = new System.Windows.Forms.Timer();
            neonTimer.Interval = 150; // milliseconds between color changes
            neonTimer.Tick += NeonTimer_Tick;

            // Initialize neon color list
            neonColors = new List<Color>
{
    Color.Cyan,
    Color.Magenta,
    Color.Yellow,
    Color.Lime,
    Color.Orange,
    Color.HotPink 
            };

            size2 = pictureBox2.Size;
            loc2 = pictureBox2.Location;

            size3 = pictureBox3.Size;
            loc3 = pictureBox3.Location;

            size4 = pictureBox4.Size;
            loc4 = pictureBox4.Location;

            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.White;

            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.White;



            checkBox2.Parent = pictureBox1;
            checkBox2.BackColor = Color.Transparent;
            checkBox2.ForeColor = Color.White;


            label3.Parent = pictureBox1;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.OrangeRed;


            label4.Parent = pictureBox1;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.White;

            label5.Parent = pictureBox1;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;

            label6.Parent = pictureBox1;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;


            linkLabel1.Parent = pictureBox1;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.ForeColor = Color.White;
        }


        private void NeonBorderPanel_Paint(object sender, PaintEventArgs e)
        {
            System.Windows.Forms.Panel panel = sender as System.Windows.Forms.Panel;
            if (panel == null) return;

            // Set up the pen: dashed, thick, with current neon colour
            using (Pen pen = new Pen(neonColor, 3))
            {
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                pen.DashPattern = new float[] { 8, 8 };   // dash length and gap
                pen.DashOffset = dashOffset;              // this creates the movement

                // Draw a rectangle inside the panel
                e.Graphics.DrawRectangle(pen, 2, 2, panel.Width - 5, panel.Height - 5);
            }
        }

        private void ChaseTimer_Tick(object sender, EventArgs e)
        {
            dashOffset += 2;               // move the dashes each tick
            if (dashOffset > 16) dashOffset = 0;   // reset for smooth loop
            neonBorderPanel.Invalidate();  // redraw the border
        }



        private void NeonTimer_Tick(object sender, EventArgs e)
        {
            if (currentNeonBox != null)
            {
                neonColorIndex = (neonColorIndex + 1) % neonColors.Count;
                // Apply neon colour as background (with some transparency to keep original look)
                currentNeonBox.BackColor = Color.FromArgb(120, neonColors[neonColorIndex]);
            }
            else
            {
                neonTimer.Stop();
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            RoundPictureBox(pictureBox2, 40);
            RoundPictureBox(pictureBox3, 40);
            RoundPictureBox(pictureBox4, 40);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!checkBox2.Checked)
            {
                MessageBox.Show("Please check 'Remember Me' to continue login.",
                                "Remember Me Required",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Role check
            if (!selectedRole.HasValue)
            {
                MessageBox.Show("Please select a role (User, Admin, or Chef-Supervisor) by clicking on the icons.",
                    "Role Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string email = EMAIL.Text.Trim();
            string password = textBox3.Text.Trim();

            // remove placeholder values
            if (email == "Email") email = "";
            if (password == "Password") password = "";

            // 1. EMPTY CHECK
            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter Email and Password",
                    "Input Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter Email",
                    "Input Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter Password",
                    "Input Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 2. EMAIL VALIDATION
            if (!email.EndsWith("@gmail.com"))
            {
                MessageBox.Show("Email must be @gmail.com",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

           

            Person authenticatedUser = AuthService.Authenticate(email, password, selectedRole.Value);
            if (authenticatedUser == null)
            {
                MessageBox.Show("Invalid email or password for the selected role.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // 3. SUCCESS
            MessageBox.Show("Login Successful ✔",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);




            Form dashboard = null;
            switch (authenticatedUser.Role)
            {
                case Role.User:
                    dashboard = new UserDasboard(authenticatedUser);
                    break;
                case Role.Admin:
                    dashboard = new AdminDashboard(authenticatedUser);
                    break;
                case Role.ChefSupervisor:
                    dashboard = new ChefDasboard(authenticatedUser);
                    break;
            }

            this.Hide();
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();

        }

      


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }


        private void RoundPictureBox(PictureBox pic, int radius)
        {
            Rectangle bounds = new Rectangle(0, 0, pic.Width, pic.Height);

            GraphicsPath path = new GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90);
            path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90);
            path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90);

            path.CloseAllFigures();

            pic.Region = new Region(path);
        }

        private void pictureBox4_MouseEnter(object sender, EventArgs e)
        {
            pictureBox4.Size = new Size(size4.Width + 20, size2.Height + 20);
            pictureBox4.Location = new Point(loc4.X - 10, loc2.Y - 10);
        }


        private void pictureBox4_MouseLeave(object sender, EventArgs e)
        {
            pictureBox4.Size = size4;
            pictureBox4.Location = loc4;
        }

        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            pictureBox3.Size = new Size(size3.Width + 20, size2.Height + 20);
            pictureBox3.Location = new Point(loc3.X - 10, loc2.Y - 10);
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            pictureBox3.Size = size3;
            pictureBox3.Location = loc3;
        }

        private void pictureBox2_MouseEnter_1(object sender, EventArgs e)
        {
            pictureBox2.Size = new Size(size2.Width + 20, size2.Height + 20);
            pictureBox2.Location = new Point(loc2.X - 10, loc2.Y - 10);

        }

        private void pictureBox2_MouseLeave_1(object sender, EventArgs e)
        {
            pictureBox2.Size = size2;
            pictureBox2.Location = loc2;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }



        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (EMAIL.Text == "EMAIL")
            {
                EMAIL.Text = "";
                EMAIL.ForeColor = Color.Black;
            }

        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EMAIL.Text))
            {
                EMAIL.Text = "EMAIL";
                EMAIL.ForeColor = Color.Gray;
            }
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            if (textBox3.Text == "PASSWORD")
            {
                textBox3.Text = "";
                textBox3.ForeColor = Color.Black;
            }
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EMAIL.Text))
            {
                EMAIL.Text = "Password";
                EMAIL.ForeColor = Color.Gray;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {

        }


        private void pictureBox4_Click(object sender, EventArgs e)
        {
            selectedRole = Role.User;
            HighlightSelectedPictureBox(pictureBox4);

            label3.Text = "✦ USER SELECTED ✦";
            label3.ForeColor = Color.Maroon;
            label3.BringToFront();   // important!
            neonTimer.Start();


            label3.Text = "✦ USER SELECTED ✦";
            label3.ForeColor = Color.Maroon;
            label3.Font = new Font(label3.Font, FontStyle.Bold);
            System.Media.SystemSounds.Asterisk.Play();

            if (currentNeonBox != null) currentNeonBox.BackColor = Color.Transparent;
            currentNeonBox = pictureBox4;
            neonTimer.Start();

            neonColor = Color.Yellow;
            chaseTimer.Start();



            MaterialMessageBox.Show("User role has been selected.", "Role Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void pictureBox3_Click(object sender, EventArgs e)
        {
            selectedRole = Role.Admin;
            HighlightSelectedPictureBox(pictureBox3);




            label3.Text = " ADMIN SELECTED ";
            label3.ForeColor = Color.Maroon;
            label3.Font = new Font(label3.Font, FontStyle.Bold);
            System.Media.SystemSounds.Asterisk.Play();

            if (currentNeonBox != null) currentNeonBox.BackColor = Color.Transparent;
            currentNeonBox = pictureBox3;
            neonTimer.Start();

            neonColor = Color.DarkOrange;
            chaseTimer.Start();


            MaterialMessageBox.Show("ADMIN role has been selected.", "Role Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pictureBox2_Click(object sender, EventArgs e)

        {
            selectedRole = Role.ChefSupervisor;
            HighlightSelectedPictureBox(pictureBox2);

            label3.Text = "CHEF SUPERVISOR ";
            label3.ForeColor = Color.DarkRed;
            label3.Font = new Font(label3.Font, FontStyle.Bold);
            System.Media.SystemSounds.Asterisk.Play();

            neonColor = Color.LightGreen;
           
            chaseTimer.Start();

            if (currentNeonBox != null) currentNeonBox.BackColor = Color.Transparent;
            currentNeonBox = pictureBox2;
            neonTimer.Start();


            MaterialMessageBox.Show("Chef Supervisor role has been selected.", "Role Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void HighlightSelectedPictureBox(PictureBox selected)
        {
            pictureBox2.BorderStyle = BorderStyle.None;
            pictureBox3.BorderStyle = BorderStyle.None;
            pictureBox4.BorderStyle = BorderStyle.None;
            selected.BorderStyle = BorderStyle.FixedSingle;
            selected.BackColor = Color.FromArgb(80, 255, 255, 255);


        }


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var ForgotForm = new ForgotPassword())
            {
                ForgotForm.ShowDialog(this);
            }

        }
    }

}
