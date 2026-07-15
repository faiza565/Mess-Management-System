namespace OOPS_project
{
    partial class AdminDashboard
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
            leftPanel = new ReaLTaiizor.Controls.ParrotSlidingPanel();
            btnMonthlyReport = new ReaLTaiizor.Controls.MaterialButton();
            materialButton6 = new ReaLTaiizor.Controls.MaterialButton();
            btnReports = new ReaLTaiizor.Controls.MaterialButton();
            btnComplaints = new ReaLTaiizor.Controls.MaterialButton();
            materialButton4 = new ReaLTaiizor.Controls.MaterialButton();
            materialButton2 = new ReaLTaiizor.Controls.MaterialButton();
            materialButton5 = new ReaLTaiizor.Controls.MaterialButton();
            materialButton1 = new ReaLTaiizor.Controls.MaterialButton();
            materialButton3 = new ReaLTaiizor.Controls.MaterialButton();
            lblWelcome = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            button1 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panelContent = new Panel();
            button2 = new Button();
            leftPanel.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.AutoScroll = true;
            leftPanel.BottomLeft = Color.Black;
            leftPanel.BottomRight = Color.DodgerBlue;
            leftPanel.CollapseControl = null;
            leftPanel.Collapsed = true;
            leftPanel.CompositingQualityType = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            leftPanel.Controls.Add(btnMonthlyReport);
            leftPanel.Controls.Add(materialButton6);
            leftPanel.Controls.Add(btnReports);
            leftPanel.Controls.Add(btnComplaints);
            leftPanel.Controls.Add(materialButton4);
            leftPanel.Controls.Add(materialButton2);
            leftPanel.Controls.Add(materialButton5);
            leftPanel.Controls.Add(materialButton1);
            leftPanel.Controls.Add(materialButton3);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.HideControls = false;
            leftPanel.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.PanelWidthCollapsed = 50;
            leftPanel.PanelWidthExpanded = 200;
            leftPanel.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            leftPanel.PrimerColor = Color.White;
            leftPanel.Size = new Size(404, 1460);
            leftPanel.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            leftPanel.Style = ReaLTaiizor.Controls.ParrotGradientPanel.GradientStyle.Corners;
            leftPanel.TabIndex = 0;
            leftPanel.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            leftPanel.TopLeft = Color.Black;
            leftPanel.TopRight = Color.Black;
            leftPanel.Paint += parrotSlidingPanel1_Paint;
            // 
            // btnMonthlyReport
            // 
            btnMonthlyReport.AutoSize = false;
            btnMonthlyReport.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnMonthlyReport.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnMonthlyReport.Depth = 0;
            btnMonthlyReport.HighEmphasis = true;
            btnMonthlyReport.Icon = null;
            btnMonthlyReport.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnMonthlyReport.Location = new Point(65, 878);
            btnMonthlyReport.Margin = new Padding(4, 6, 4, 6);
            btnMonthlyReport.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnMonthlyReport.Name = "btnMonthlyReport";
            btnMonthlyReport.NoAccentTextColor = Color.Empty;
            btnMonthlyReport.Size = new Size(202, 51);
            btnMonthlyReport.TabIndex = 9;
            btnMonthlyReport.Text = "MONTHLY REPORT";
            btnMonthlyReport.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnMonthlyReport.UseAccentColor = false;
            btnMonthlyReport.UseVisualStyleBackColor = true;
            btnMonthlyReport.Click += btnMonthlyReport_Click;
            // 
            // materialButton6
            // 
            materialButton6.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialButton6.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialButton6.Depth = 0;
            materialButton6.HighEmphasis = true;
            materialButton6.Icon = null;
            materialButton6.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialButton6.Location = new Point(113, 956);
            materialButton6.Margin = new Padding(4, 6, 4, 6);
            materialButton6.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialButton6.Name = "materialButton6";
            materialButton6.NoAccentTextColor = Color.Empty;
            materialButton6.Size = new Size(109, 54);
            materialButton6.TabIndex = 6;
            materialButton6.Text = "LOGOUT";
            materialButton6.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialButton6.UseAccentColor = false;
            materialButton6.UseVisualStyleBackColor = true;
            materialButton6.Click += materialButton6_Click;
            // 
            // btnReports
            // 
            btnReports.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReports.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnReports.Depth = 0;
            btnReports.HighEmphasis = true;
            btnReports.Icon = null;
            btnReports.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnReports.Location = new Point(65, 790);
            btnReports.Margin = new Padding(4, 6, 4, 6);
            btnReports.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnReports.Name = "btnReports";
            btnReports.NoAccentTextColor = Color.Empty;
            btnReports.Size = new Size(217, 54);
            btnReports.TabIndex = 8;
            btnReports.Text = "MANAGE REPORTS";
            btnReports.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnReports.UseAccentColor = false;
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnComplaints
            // 
            btnComplaints.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnComplaints.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnComplaints.Depth = 0;
            btnComplaints.HighEmphasis = true;
            btnComplaints.Icon = null;
            btnComplaints.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnComplaints.Location = new Point(60, 693);
            btnComplaints.Margin = new Padding(4, 6, 4, 6);
            btnComplaints.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnComplaints.Name = "btnComplaints";
            btnComplaints.NoAccentTextColor = Color.Empty;
            btnComplaints.Size = new Size(207, 54);
            btnComplaints.TabIndex = 7;
            btnComplaints.Text = "VIEW COMPLAINS";
            btnComplaints.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnComplaints.UseAccentColor = false;
            btnComplaints.UseVisualStyleBackColor = true;
            btnComplaints.Click += materialButton7_Click;
            // 
            // materialButton4
            // 
            materialButton4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialButton4.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialButton4.Depth = 0;
            materialButton4.HighEmphasis = true;
            materialButton4.Icon = null;
            materialButton4.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialButton4.Location = new Point(60, 494);
            materialButton4.Margin = new Padding(4, 6, 4, 6);
            materialButton4.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialButton4.Name = "materialButton4";
            materialButton4.NoAccentTextColor = Color.Empty;
            materialButton4.Size = new Size(223, 54);
            materialButton4.TabIndex = 4;
            materialButton4.Text = "Absent Students";
            materialButton4.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialButton4.UseAccentColor = false;
            materialButton4.UseVisualStyleBackColor = true;
            materialButton4.Click += materialButton4_Click;
            // 
            // materialButton2
            // 
            materialButton2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialButton2.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialButton2.Depth = 0;
            materialButton2.HighEmphasis = true;
            materialButton2.Icon = null;
            materialButton2.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialButton2.Location = new Point(65, 305);
            materialButton2.Margin = new Padding(0, 150, 4, 6);
            materialButton2.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialButton2.Name = "materialButton2";
            materialButton2.NoAccentTextColor = Color.Empty;
            materialButton2.Size = new Size(192, 54);
            materialButton2.TabIndex = 2;
            materialButton2.Text = "Add Menu Item";
            materialButton2.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialButton2.UseAccentColor = false;
            materialButton2.UseVisualStyleBackColor = true;
            materialButton2.Click += materialButton2_Click;
            // 
            // materialButton5
            // 
            materialButton5.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialButton5.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialButton5.Depth = 0;
            materialButton5.HighEmphasis = true;
            materialButton5.Icon = null;
            materialButton5.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialButton5.Location = new Point(65, 606);
            materialButton5.Margin = new Padding(4, 6, 4, 6);
            materialButton5.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialButton5.Name = "materialButton5";
            materialButton5.NoAccentTextColor = Color.Empty;
            materialButton5.Size = new Size(188, 54);
            materialButton5.TabIndex = 5;
            materialButton5.Text = "Manage Users";
            materialButton5.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialButton5.UseAccentColor = false;
            materialButton5.UseVisualStyleBackColor = true;
            materialButton5.Click += materialButton5_Click;
            // 
            // materialButton1
            // 
            materialButton1.AutoSize = false;
            materialButton1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialButton1.BackColor = SystemColors.Control;
            materialButton1.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialButton1.Depth = 0;
            materialButton1.ForeColor = SystemColors.Control;
            materialButton1.HighEmphasis = true;
            materialButton1.Icon = null;
            materialButton1.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialButton1.Location = new Point(65, 207);
            materialButton1.Margin = new Padding(4, 80, 4, 6);
            materialButton1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialButton1.Name = "materialButton1";
            materialButton1.NoAccentTextColor = Color.Empty;
            materialButton1.Size = new Size(192, 54);
            materialButton1.TabIndex = 0;
            materialButton1.Text = "View Menu";
            materialButton1.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialButton1.UseAccentColor = false;
            materialButton1.UseVisualStyleBackColor = false;
            materialButton1.Click += materialButton1_Click;
            // 
            // materialButton3
            // 
            materialButton3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            materialButton3.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            materialButton3.Depth = 0;
            materialButton3.HighEmphasis = true;
            materialButton3.Icon = null;
            materialButton3.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            materialButton3.Location = new Point(60, 403);
            materialButton3.Margin = new Padding(4, 6, 4, 6);
            materialButton3.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialButton3.Name = "materialButton3";
            materialButton3.NoAccentTextColor = Color.Empty;
            materialButton3.Size = new Size(207, 54);
            materialButton3.TabIndex = 3;
            materialButton3.Text = "Pending Orders";
            materialButton3.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            materialButton3.UseAccentColor = false;
            materialButton3.UseVisualStyleBackColor = true;
            materialButton3.Click += materialButton3_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Times New Roman", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.DeepSkyBlue;
            lblWelcome.Location = new Point(647, 69);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(935, 60);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "WELCOME TO ADMIN DASHBOARD";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 0, 0);
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.CadetBlue;
            button1.Location = new Point(1548, 166);
            button1.Name = "button1";
            button1.Size = new Size(122, 51);
            button1.TabIndex = 2;
            button1.Text = "LOGOUT";
            button1.UseVisualStyleBackColor = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(panelContent);
            flowLayoutPanel1.Location = new Point(410, 240);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1511, 1220);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.LightGreen;
            panelContent.Location = new Point(3, 3);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1496, 1172);
            panelContent.TabIndex = 1;
            panelContent.Paint += panel1_Paint;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.Info;
            button2.Location = new Point(1676, 161);
            button2.Name = "button2";
            button2.Size = new Size(160, 64);
            button2.TabIndex = 4;
            button2.Text = "VIEW NOTIFICATION";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1924, 1050);
            Controls.Add(button2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(button1);
            Controls.Add(lblWelcome);
            Controls.Add(leftPanel);
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.ParrotSlidingPanel leftPanel;
        private ReaLTaiizor.Controls.DungeonHeaderLabel lblWelcome;
        private ReaLTaiizor.Controls.MaterialButton materialButton5;
        private ReaLTaiizor.Controls.MaterialButton btnComplaints;
        private ReaLTaiizor.Controls.MaterialButton materialButton4;
        private ReaLTaiizor.Controls.MaterialButton materialButton2;
        private ReaLTaiizor.Controls.MaterialButton materialButton1;
        private ReaLTaiizor.Controls.MaterialButton materialButton3;
        private ReaLTaiizor.Controls.MaterialButton materialButton6;
        private Button button1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panelContent;
        private Button button2;
        private ReaLTaiizor.Controls.MaterialButton btnReports;
        private ReaLTaiizor.Controls.MaterialButton btnMonthlyReport;
    }
}