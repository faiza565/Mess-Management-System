namespace OOPS_project
{
    partial class UserDasboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserDasboard));
            lblName = new Label();
            lblEmpNo = new Label();
            btnLogout = new Button();
            lblContact = new Label();
            lblEmail = new Label();
            btnChangeAvatar = new Button();
            materialCard1 = new ReaLTaiizor.Controls.MaterialCard();
            wmpProfile = new AxWMPLib.AxWindowsMediaPlayer();
            flowLayoutPanel1 = new FlowLayoutPanel();
            materialCard2 = new ReaLTaiizor.Controls.MaterialCard();
            moonLabel5 = new ReaLTaiizor.Controls.MoonLabel();
            dungeonHeaderLabel1 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            pictureBox1 = new PictureBox();
            materialCard3 = new ReaLTaiizor.Controls.MaterialCard();
            dungeonHeaderLabel2 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            moonLabel2 = new ReaLTaiizor.Controls.MoonLabel();
            pictureBox2 = new PictureBox();
            materialCard4 = new ReaLTaiizor.Controls.MaterialCard();
            dungeonHeaderLabel3 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            moonLabel3 = new ReaLTaiizor.Controls.MoonLabel();
            pictureBox3 = new PictureBox();
            materialCard5 = new ReaLTaiizor.Controls.MaterialCard();
            dungeonHeaderLabel4 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            moonLabel4 = new ReaLTaiizor.Controls.MoonLabel();
            pictureBox4 = new PictureBox();
            airButton1 = new ReaLTaiizor.Controls.AirButton();
            btnViewCart = new ReaLTaiizor.Controls.AirButton();
            btnMonthlyBill = new ReaLTaiizor.Controls.AirButton();
            lblMealTimer = new ReaLTaiizor.Controls.DungeonLabel();
            timerMealIndicator = new System.Windows.Forms.Timer(components);
            btnHamburger = new ReaLTaiizor.Controls.AirButton();
            sidebarPanel = new Panel();
            materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)wmpProfile).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            materialCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            materialCard3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            materialCard4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            materialCard5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            sidebarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(254, 38);
            lblName.Name = "lblName";
            lblName.Size = new Size(62, 25);
            lblName.TabIndex = 0;
            lblName.Text = "NAME";
            // 
            // lblEmpNo
            // 
            lblEmpNo.AutoSize = true;
            lblEmpNo.Location = new Point(254, 121);
            lblEmpNo.Name = "lblEmpNo";
            lblEmpNo.Size = new Size(130, 25);
            lblEmpNo.TabIndex = 2;
            lblEmpNo.Text = "EMPLOYEE-NO";
            lblEmpNo.Click += lblEmpNo_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(1262, 240);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 34);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Location = new Point(254, 157);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(90, 25);
            lblContact.TabIndex = 4;
            lblContact.Text = "CONTACT";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(254, 85);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(62, 25);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "EMAIL";
            // 
            // btnChangeAvatar
            // 
            btnChangeAvatar.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChangeAvatar.Location = new Point(52, 154);
            btnChangeAvatar.Name = "btnChangeAvatar";
            btnChangeAvatar.Size = new Size(131, 28);
            btnChangeAvatar.TabIndex = 8;
            btnChangeAvatar.Text = "Change Avatar";
            btnChangeAvatar.UseVisualStyleBackColor = true;
            btnChangeAvatar.Click += btnChangeAvatar_Click;
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(wmpProfile);
            materialCard1.Controls.Add(btnChangeAvatar);
            materialCard1.Controls.Add(lblName);
            materialCard1.Controls.Add(lblEmpNo);
            materialCard1.Controls.Add(lblContact);
            materialCard1.Controls.Add(lblEmail);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(623, 30);
            materialCard1.Margin = new Padding(21);
            materialCard1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(21);
            materialCard1.Size = new Size(615, 213);
            materialCard1.TabIndex = 9;
            // 
            // wmpProfile
            // 
            wmpProfile.Enabled = true;
            wmpProfile.Location = new Point(52, 24);
            wmpProfile.Name = "wmpProfile";
            wmpProfile.OcxState = (AxHost.State)resources.GetObject("wmpProfile.OcxState");
            wmpProfile.Size = new Size(162, 122);
            wmpProfile.TabIndex = 9;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(materialCard2);
            flowLayoutPanel1.Controls.Add(materialCard3);
            flowLayoutPanel1.Controls.Add(materialCard4);
            flowLayoutPanel1.Controls.Add(materialCard5);
            flowLayoutPanel1.Location = new Point(477, 345);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(100, 0, 0, 0);
            flowLayoutPanel1.Size = new Size(1110, 2532);
            flowLayoutPanel1.TabIndex = 13;
            // 
            // materialCard2
            // 
            materialCard2.BackColor = Color.FromArgb(255, 255, 255);
            materialCard2.Controls.Add(moonLabel5);
            materialCard2.Controls.Add(dungeonHeaderLabel1);
            materialCard2.Controls.Add(pictureBox1);
            materialCard2.Depth = 0;
            materialCard2.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard2.Location = new Point(121, 21);
            materialCard2.Margin = new Padding(21);
            materialCard2.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard2.Name = "materialCard2";
            materialCard2.Padding = new Padding(100);
            materialCard2.Size = new Size(736, 557);
            materialCard2.TabIndex = 12;
            // 
            // moonLabel5
            // 
            moonLabel5.AutoSize = true;
            moonLabel5.BackColor = Color.Transparent;
            moonLabel5.ForeColor = Color.Gray;
            moonLabel5.Location = new Point(204, 472);
            moonLabel5.Name = "moonLabel5";
            moonLabel5.Size = new Size(326, 25);
            moonLabel5.TabIndex = 4;
            moonLabel5.Text = "CHECKOUT WHAT IS PREAPRED TODAY";
            // 
            // dungeonHeaderLabel1
            // 
            dungeonHeaderLabel1.AutoSize = true;
            dungeonHeaderLabel1.BackColor = Color.Transparent;
            dungeonHeaderLabel1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dungeonHeaderLabel1.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonHeaderLabel1.Location = new Point(279, 426);
            dungeonHeaderLabel1.Name = "dungeonHeaderLabel1";
            dungeonHeaderLabel1.Size = new Size(174, 30);
            dungeonHeaderLabel1.TabIndex = 3;
            dungeonHeaderLabel1.Text = "TODAY'S MENU";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(192, 255, 255);
            pictureBox1.Image = Properties.Resources.WhatsApp_Image_2026_05_03_at_11_38_51_PM;
            pictureBox1.Location = new Point(24, 24);
            pictureBox1.Margin = new Padding(0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(688, 361);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click_1;
            // 
            // materialCard3
            // 
            materialCard3.BackColor = Color.FromArgb(255, 255, 255);
            materialCard3.Controls.Add(dungeonHeaderLabel2);
            materialCard3.Controls.Add(moonLabel2);
            materialCard3.Controls.Add(pictureBox2);
            materialCard3.Depth = 0;
            materialCard3.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard3.Location = new Point(121, 620);
            materialCard3.Margin = new Padding(21);
            materialCard3.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard3.Name = "materialCard3";
            materialCard3.Padding = new Padding(21);
            materialCard3.Size = new Size(736, 556);
            materialCard3.TabIndex = 13;
            // 
            // dungeonHeaderLabel2
            // 
            dungeonHeaderLabel2.AutoSize = true;
            dungeonHeaderLabel2.BackColor = Color.Transparent;
            dungeonHeaderLabel2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dungeonHeaderLabel2.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonHeaderLabel2.Location = new Point(268, 413);
            dungeonHeaderLabel2.Name = "dungeonHeaderLabel2";
            dungeonHeaderLabel2.Size = new Size(185, 30);
            dungeonHeaderLabel2.TabIndex = 3;
            dungeonHeaderLabel2.Text = "EXTRA SERVICES";
            // 
            // moonLabel2
            // 
            moonLabel2.AutoSize = true;
            moonLabel2.BackColor = Color.Transparent;
            moonLabel2.ForeColor = Color.Gray;
            moonLabel2.Location = new Point(160, 468);
            moonLabel2.Name = "moonLabel2";
            moonLabel2.Size = new Size(420, 25);
            moonLabel2.TabIndex = 2;
            moonLabel2.Text = "ENJOY EXTRA SERVICES & FOOD BY ODERING THEM";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(255, 255, 192);
            pictureBox2.Image = Properties.Resources.WhatsApp_Image_2026_05_03_at_11_38_52_PM;
            pictureBox2.Location = new Point(24, 24);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(688, 361);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click_1;
            // 
            // materialCard4
            // 
            materialCard4.BackColor = Color.FromArgb(255, 255, 255);
            materialCard4.Controls.Add(dungeonHeaderLabel3);
            materialCard4.Controls.Add(moonLabel3);
            materialCard4.Controls.Add(pictureBox3);
            materialCard4.Depth = 0;
            materialCard4.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard4.Location = new Point(121, 1218);
            materialCard4.Margin = new Padding(21);
            materialCard4.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard4.Name = "materialCard4";
            materialCard4.Padding = new Padding(21);
            materialCard4.Size = new Size(736, 556);
            materialCard4.TabIndex = 14;
            // 
            // dungeonHeaderLabel3
            // 
            dungeonHeaderLabel3.AutoSize = true;
            dungeonHeaderLabel3.BackColor = Color.Transparent;
            dungeonHeaderLabel3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dungeonHeaderLabel3.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonHeaderLabel3.Location = new Point(268, 416);
            dungeonHeaderLabel3.Name = "dungeonHeaderLabel3";
            dungeonHeaderLabel3.Size = new Size(190, 30);
            dungeonHeaderLabel3.TabIndex = 3;
            dungeonHeaderLabel3.Text = "ABSENTEE MARK";
            // 
            // moonLabel3
            // 
            moonLabel3.AutoSize = true;
            moonLabel3.BackColor = Color.Transparent;
            moonLabel3.ForeColor = Color.Gray;
            moonLabel3.Location = new Point(170, 471);
            moonLabel3.Name = "moonLabel3";
            moonLabel3.Size = new Size(445, 25);
            moonLabel3.TabIndex = 2;
            moonLabel3.Text = "AVOID FOOD WASTAGE IF NOT HAVING MEAL TODAY";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.WhatsApp_Image_2026_05_03_at_11_38_52_PM__2_;
            pictureBox3.Location = new Point(24, 24);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(688, 361);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // materialCard5
            // 
            materialCard5.BackColor = Color.FromArgb(255, 255, 255);
            materialCard5.Controls.Add(dungeonHeaderLabel4);
            materialCard5.Controls.Add(moonLabel4);
            materialCard5.Controls.Add(pictureBox4);
            materialCard5.Depth = 0;
            materialCard5.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard5.Location = new Point(121, 1816);
            materialCard5.Margin = new Padding(21);
            materialCard5.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialCard5.Name = "materialCard5";
            materialCard5.Padding = new Padding(21);
            materialCard5.Size = new Size(736, 556);
            materialCard5.TabIndex = 15;
            // 
            // dungeonHeaderLabel4
            // 
            dungeonHeaderLabel4.AutoSize = true;
            dungeonHeaderLabel4.BackColor = Color.Transparent;
            dungeonHeaderLabel4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dungeonHeaderLabel4.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonHeaderLabel4.Location = new Point(242, 415);
            dungeonHeaderLabel4.Name = "dungeonHeaderLabel4";
            dungeonHeaderLabel4.Size = new Size(272, 30);
            dungeonHeaderLabel4.TabIndex = 3;
            dungeonHeaderLabel4.Text = "FEEDBACK / COMPLAINT";
            // 
            // moonLabel4
            // 
            moonLabel4.AutoSize = true;
            moonLabel4.BackColor = Color.Transparent;
            moonLabel4.ForeColor = Color.Gray;
            moonLabel4.Location = new Point(218, 471);
            moonLabel4.Name = "moonLabel4";
            moonLabel4.Size = new Size(340, 25);
            moonLabel4.TabIndex = 2;
            moonLabel4.Text = "YOUR INPUT WILL HELP US TO IMPROVE!";
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Bisque;
            pictureBox4.Image = Properties.Resources.WhatsApp_Image_2026_05_03_at_11_38_52_PM__1_;
            pictureBox4.Location = new Point(24, 24);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(688, 361);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 0;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // airButton1
            // 
            airButton1.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            airButton1.Font = new Font("Segoe UI", 9F);
            airButton1.Image = null;
            airButton1.Location = new Point(7, 98);
            airButton1.Name = "airButton1";
            airButton1.NoRounding = false;
            airButton1.Size = new Size(221, 68);
            airButton1.TabIndex = 14;
            airButton1.Text = "VIEW NOTIFICATIONS";
            airButton1.Transparent = false;
            airButton1.Click += airButton1_Click;
            // 
            // btnViewCart
            // 
            btnViewCart.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnViewCart.Font = new Font("Segoe UI", 9F);
            btnViewCart.Image = null;
            btnViewCart.Location = new Point(7, 24);
            btnViewCart.Name = "btnViewCart";
            btnViewCart.NoRounding = false;
            btnViewCart.Size = new Size(221, 68);
            btnViewCart.TabIndex = 15;
            btnViewCart.Text = "VIEW CART";
            btnViewCart.Transparent = false;
            btnViewCart.Click += btnViewCart_Click;
            // 
            // btnMonthlyBill
            // 
            btnMonthlyBill.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnMonthlyBill.Font = new Font("Segoe UI", 9F);
            btnMonthlyBill.Image = null;
            btnMonthlyBill.Location = new Point(7, 172);
            btnMonthlyBill.Name = "btnMonthlyBill";
            btnMonthlyBill.NoRounding = false;
            btnMonthlyBill.Size = new Size(221, 68);
            btnMonthlyBill.TabIndex = 16;
            btnMonthlyBill.Text = "MONTHLY BILLS";
            btnMonthlyBill.Transparent = false;
            btnMonthlyBill.Click += btnMonthlyBill_Click;
            // 
            // lblMealTimer
            // 
            lblMealTimer.AutoSize = true;
            lblMealTimer.BackColor = Color.Transparent;
            lblMealTimer.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMealTimer.ForeColor = Color.FromArgb(76, 76, 77);
            lblMealTimer.Location = new Point(928, 292);
            lblMealTimer.Name = "lblMealTimer";
            lblMealTimer.Size = new Size(175, 32);
            lblMealTimer.TabIndex = 17;
            lblMealTimer.Text = "MEAL TIME";
            lblMealTimer.Click += lblMealTimer_Click;
            // 
            // timerMealIndicator
            // 
            timerMealIndicator.Enabled = true;
            timerMealIndicator.Interval = 1000;
            // 
            // btnHamburger
            // 
            btnHamburger.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnHamburger.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHamburger.Image = null;
            btnHamburger.Location = new Point(1689, 30);
            btnHamburger.Name = "btnHamburger";
            btnHamburger.NoRounding = false;
            btnHamburger.Size = new Size(150, 68);
            btnHamburger.TabIndex = 18;
            btnHamburger.Text = "☰";
            btnHamburger.Transparent = false;
            btnHamburger.Click += btnHamburger_Click;
            // 
            // sidebarPanel
            // 
            sidebarPanel.Controls.Add(btnMonthlyBill);
            sidebarPanel.Controls.Add(airButton1);
            sidebarPanel.Controls.Add(btnViewCart);
            sidebarPanel.Location = new Point(1633, 133);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(253, 252);
            sidebarPanel.TabIndex = 19;
            // 
            // UserDasboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1924, 1050);
            Controls.Add(sidebarPanel);
            Controls.Add(btnHamburger);
            Controls.Add(lblMealTimer);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(materialCard1);
            Controls.Add(btnLogout);
            Name = "UserDasboard";
            Text = "UserDasboard";
            Load += UserDasboard_Load;
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)wmpProfile).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            materialCard2.ResumeLayout(false);
            materialCard2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            materialCard3.ResumeLayout(false);
            materialCard3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            materialCard4.ResumeLayout(false);
            materialCard4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            materialCard5.ResumeLayout(false);
            materialCard5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            sidebarPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblEmpNo;
        private Button btnLogout;
        private Label lblContact;
        private Label lblEmail;
        private Button btnChangeAvatar;
        private ReaLTaiizor.Controls.MaterialCard materialCard1;
        private AxWMPLib.AxWindowsMediaPlayer wmpProfile;
        private FlowLayoutPanel flowLayoutPanel1;
        private ReaLTaiizor.Controls.MaterialCard materialCard2;
        private ReaLTaiizor.Controls.MaterialCard materialCard3;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel2;
        private ReaLTaiizor.Controls.MoonLabel moonLabel2;
        private PictureBox pictureBox2;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel1;
        private PictureBox pictureBox1;
        private ReaLTaiizor.Controls.MaterialCard materialCard4;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel3;
        private ReaLTaiizor.Controls.MoonLabel moonLabel3;
        private PictureBox pictureBox3;
        private ReaLTaiizor.Controls.MaterialCard materialCard5;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel4;
        private ReaLTaiizor.Controls.MoonLabel moonLabel4;
        private PictureBox pictureBox4;
        private ReaLTaiizor.Controls.MoonLabel moonLabel5;
        private ReaLTaiizor.Controls.AirButton airButton1;
        private ReaLTaiizor.Controls.AirButton btnViewCart;
        private ReaLTaiizor.Controls.AirButton btnMonthlyBill;
        private ReaLTaiizor.Controls.DungeonLabel lblMealTimer;
        private System.Windows.Forms.Timer timerMealIndicator;
        private ReaLTaiizor.Controls.AirButton btnHamburger;
        private Panel sidebarPanel;
    }
}