namespace OOPS_project
{
    partial class MonthlyBillForm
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
            btnGenerate = new ReaLTaiizor.Controls.AirButton();
            btnClose = new ReaLTaiizor.Controls.AirButton();
            lblTotal = new ReaLTaiizor.Controls.DungeonLabel();
            dtpMonth = new DateTimePicker();
            dungeonHeaderLabel1 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnGenerate.Font = new Font("Segoe UI", 9F);
            btnGenerate.Image = null;
            btnGenerate.Location = new Point(488, 321);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.NoRounding = false;
            btnGenerate.Size = new Size(150, 68);
            btnGenerate.TabIndex = 0;
            btnGenerate.Text = "GENERATE";
            btnGenerate.Transparent = false;
            btnGenerate.Click += btnGenerate_Click_1;
            // 
            // btnClose
            // 
            btnClose.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.Image = null;
            btnClose.Location = new Point(521, 588);
            btnClose.Name = "btnClose";
            btnClose.NoRounding = false;
            btnClose.Size = new Size(150, 68);
            btnClose.TabIndex = 1;
            btnClose.Text = "CLOSE";
            btnClose.Transparent = false;
            btnClose.Click += btnClose_Click_1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI", 11F);
            lblTotal.ForeColor = Color.FromArgb(76, 76, 77);
            lblTotal.Location = new Point(388, 454);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(119, 30);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "TOTAL BILL";
            // 
            // dtpMonth
            // 
            dtpMonth.Location = new Point(467, 197);
            dtpMonth.Name = "dtpMonth";
            dtpMonth.Size = new Size(300, 31);
            dtpMonth.TabIndex = 3;
            // 
            // dungeonHeaderLabel1
            // 
            dungeonHeaderLabel1.BackColor = Color.Transparent;
            dungeonHeaderLabel1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dungeonHeaderLabel1.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonHeaderLabel1.Location = new Point(488, 38);
            dungeonHeaderLabel1.Name = "dungeonHeaderLabel1";
            dungeonHeaderLabel1.Size = new Size(417, 63);
            dungeonHeaderLabel1.TabIndex = 4;
            dungeonHeaderLabel1.Text = "MY MONTHLY BILL";
            // 
            // dungeonLabel1
            // 
            dungeonLabel1.AutoSize = true;
            dungeonLabel1.BackColor = Color.Transparent;
            dungeonLabel1.Font = new Font("Segoe UI", 11F);
            dungeonLabel1.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonLabel1.Location = new Point(242, 198);
            dungeonLabel1.Name = "dungeonLabel1";
            dungeonLabel1.Size = new Size(170, 30);
            dungeonLabel1.TabIndex = 5;
            dungeonLabel1.Text = "SELECT MONTH";
            // 
            // dungeonLabel2
            // 
            dungeonLabel2.AutoSize = true;
            dungeonLabel2.BackColor = Color.Transparent;
            dungeonLabel2.Font = new Font("Segoe UI", 11F);
            dungeonLabel2.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonLabel2.Location = new Point(253, 340);
            dungeonLabel2.Name = "dungeonLabel2";
            dungeonLabel2.Size = new Size(159, 30);
            dungeonLabel2.TabIndex = 6;
            dungeonLabel2.Text = "GENERATE BILL";
            dungeonLabel2.Click += dungeonLabel2_Click;
            // 
            // MonthlyBillForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(dungeonLabel2);
            Controls.Add(dungeonLabel1);
            Controls.Add(dungeonHeaderLabel1);
            Controls.Add(dtpMonth);
            Controls.Add(lblTotal);
            Controls.Add(btnClose);
            Controls.Add(btnGenerate);
            Name = "MonthlyBillForm";
            Text = "MonthlyBillForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.AirButton btnGenerate;
        private ReaLTaiizor.Controls.AirButton btnClose;
        private ReaLTaiizor.Controls.DungeonLabel lblTotal;
        private DateTimePicker dtpMonth;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel1;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
    }
}