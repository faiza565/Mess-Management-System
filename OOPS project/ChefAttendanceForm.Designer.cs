namespace OOPS_project
{
    partial class ChefAttendanceForm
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
            lblBreakfast = new ReaLTaiizor.Controls.MaterialLabel();
            lblLunch = new ReaLTaiizor.Controls.MaterialLabel();
            lblDinner = new ReaLTaiizor.Controls.MaterialLabel();
            btnRefresh = new ReaLTaiizor.Controls.CyberButton();
            SuspendLayout();
            // 
            // lblBreakfast
            // 
            lblBreakfast.AutoSize = true;
            lblBreakfast.Depth = 0;
            lblBreakfast.Font = new Font("Roboto", 21F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblBreakfast.Location = new Point(198, 152);
            lblBreakfast.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblBreakfast.Name = "lblBreakfast";
            lblBreakfast.Size = new Size(133, 29);
            lblBreakfast.TabIndex = 1;
            lblBreakfast.Text = "BREAKFAST";
            // 
            // lblLunch
            // 
            lblLunch.AutoSize = true;
            lblLunch.Depth = 0;
            lblLunch.Font = new Font("Roboto", 21F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblLunch.Location = new Point(208, 297);
            lblLunch.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblLunch.Name = "lblLunch";
            lblLunch.Size = new Size(80, 29);
            lblLunch.TabIndex = 2;
            lblLunch.Text = "LUNCH";
            // 
            // lblDinner
            // 
            lblDinner.AutoSize = true;
            lblDinner.Depth = 0;
            lblDinner.Font = new Font("Roboto", 21F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblDinner.Location = new Point(208, 425);
            lblDinner.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblDinner.Name = "lblDinner";
            lblDinner.Size = new Size(87, 29);
            lblDinner.TabIndex = 3;
            lblDinner.Text = "DINNER";
            // 
            // btnRefresh
            // 
            btnRefresh.Alpha = 20;
            btnRefresh.BackColor = Color.Transparent;
            btnRefresh.Background = true;
            btnRefresh.Background_WidthPen = 4F;
            btnRefresh.BackgroundPen = true;
            btnRefresh.ColorBackground = Color.FromArgb(37, 52, 68);
            btnRefresh.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            btnRefresh.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            btnRefresh.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            btnRefresh.ColorLighting = Color.FromArgb(29, 200, 238);
            btnRefresh.ColorPen_1 = Color.FromArgb(37, 52, 68);
            btnRefresh.ColorPen_2 = Color.FromArgb(41, 63, 86);
            btnRefresh.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            btnRefresh.Effect_1 = true;
            btnRefresh.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            btnRefresh.Effect_1_Transparency = 25;
            btnRefresh.Effect_2 = true;
            btnRefresh.Effect_2_ColorBackground = Color.White;
            btnRefresh.Effect_2_Transparency = 20;
            btnRefresh.Font = new Font("Arial", 11F);
            btnRefresh.ForeColor = Color.FromArgb(245, 245, 245);
            btnRefresh.Lighting = false;
            btnRefresh.LinearGradient_Background = false;
            btnRefresh.LinearGradientPen = false;
            btnRefresh.Location = new Point(208, 497);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.PenWidth = 15;
            btnRefresh.Rounding = true;
            btnRefresh.RoundingInt = 70;
            btnRefresh.Size = new Size(195, 75);
            btnRefresh.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            btnRefresh.TabIndex = 4;
            btnRefresh.Tag = "Cyber";
            btnRefresh.TextButton = "REFRESH";
            btnRefresh.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            btnRefresh.Timer_Effect_1 = 5;
            btnRefresh.Timer_RGB = 300;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ChefAttendanceForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnRefresh);
            Controls.Add(lblDinner);
            Controls.Add(lblLunch);
            Controls.Add(lblBreakfast);
            Name = "ChefAttendanceForm";
            Text = "ChefAttendanceForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialLabel lblBreakfast;
        private ReaLTaiizor.Controls.MaterialLabel lblLunch;
        private ReaLTaiizor.Controls.MaterialLabel lblDinner;
        private ReaLTaiizor.Controls.CyberButton btnRefresh;
    }
}