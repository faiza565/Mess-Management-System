namespace OOPS_project
{
    partial class AdminMonthlyBillForm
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
            dtpMonth = new DateTimePicker();
            btnGenerate = new ReaLTaiizor.Controls.AirButton();
            dgvBills = new DataGridView();
            btnClose = new ReaLTaiizor.Controls.AirButton();
            lblTotalAll = new ReaLTaiizor.Controls.DungeonLabel();
            dungeonHeaderLabel1 = new ReaLTaiizor.Controls.DungeonHeaderLabel();
            dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            ((System.ComponentModel.ISupportInitialize)dgvBills).BeginInit();
            SuspendLayout();
            // 
            // dtpMonth
            // 
            dtpMonth.Location = new Point(507, 226);
            dtpMonth.Name = "dtpMonth";
            dtpMonth.Size = new Size(300, 31);
            dtpMonth.TabIndex = 0;
            // 
            // btnGenerate
            // 
            btnGenerate.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnGenerate.Font = new Font("Segoe UI", 9F);
            btnGenerate.Image = null;
            btnGenerate.Location = new Point(507, 323);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.NoRounding = false;
            btnGenerate.Size = new Size(150, 68);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "GENERATE";
            btnGenerate.Transparent = false;
            btnGenerate.Click += btnGenerate_Click_1;
            // 
            // dgvBills
            // 
            dgvBills.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBills.Location = new Point(211, 439);
            dgvBills.Name = "dgvBills";
            dgvBills.RowHeadersWidth = 62;
            dgvBills.Size = new Size(817, 356);
            dgvBills.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.Image = null;
            btnClose.Location = new Point(299, 955);
            btnClose.Name = "btnClose";
            btnClose.NoRounding = false;
            btnClose.Size = new Size(150, 68);
            btnClose.TabIndex = 3;
            btnClose.Text = "CLOSE";
            btnClose.Transparent = false;
            btnClose.Click += btnClose_Click_1;
            // 
            // lblTotalAll
            // 
            lblTotalAll.AutoSize = true;
            lblTotalAll.BackColor = Color.Transparent;
            lblTotalAll.Font = new Font("Segoe UI", 11F);
            lblTotalAll.ForeColor = Color.FromArgb(76, 76, 77);
            lblTotalAll.Location = new Point(299, 861);
            lblTotalAll.Name = "lblTotalAll";
            lblTotalAll.Size = new Size(171, 30);
            lblTotalAll.TabIndex = 4;
            lblTotalAll.Text = "TOTAL REVENUE";
            // 
            // dungeonHeaderLabel1
            // 
            dungeonHeaderLabel1.AutoSize = true;
            dungeonHeaderLabel1.BackColor = Color.Transparent;
            dungeonHeaderLabel1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dungeonHeaderLabel1.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonHeaderLabel1.Location = new Point(507, 52);
            dungeonHeaderLabel1.Name = "dungeonHeaderLabel1";
            dungeonHeaderLabel1.Size = new Size(483, 54);
            dungeonHeaderLabel1.TabIndex = 5;
            dungeonHeaderLabel1.Text = "MONTH BILL SUMMARY";
            // 
            // dungeonLabel1
            // 
            dungeonLabel1.AutoSize = true;
            dungeonLabel1.BackColor = Color.Transparent;
            dungeonLabel1.Font = new Font("Segoe UI", 11F);
            dungeonLabel1.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonLabel1.Location = new Point(263, 227);
            dungeonLabel1.Name = "dungeonLabel1";
            dungeonLabel1.Size = new Size(170, 30);
            dungeonLabel1.TabIndex = 6;
            dungeonLabel1.Text = "SELECT MONTH";
            // 
            // dungeonLabel2
            // 
            dungeonLabel2.AutoSize = true;
            dungeonLabel2.BackColor = Color.Transparent;
            dungeonLabel2.Font = new Font("Segoe UI", 11F);
            dungeonLabel2.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonLabel2.Location = new Point(263, 341);
            dungeonLabel2.Name = "dungeonLabel2";
            dungeonLabel2.Size = new Size(197, 30);
            dungeonLabel2.TabIndex = 7;
            dungeonLabel2.Text = "GENERATE REPORT";
            // 
            // AdminMonthlyBillForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(dungeonLabel2);
            Controls.Add(dungeonLabel1);
            Controls.Add(dungeonHeaderLabel1);
            Controls.Add(lblTotalAll);
            Controls.Add(btnClose);
            Controls.Add(dgvBills);
            Controls.Add(btnGenerate);
            Controls.Add(dtpMonth);
            Name = "AdminMonthlyBillForm";
            Text = "AdminMonthlyBillForm";
            ((System.ComponentModel.ISupportInitialize)dgvBills).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpMonth;
        private ReaLTaiizor.Controls.AirButton btnGenerate;
        private DataGridView dgvBills;
        private ReaLTaiizor.Controls.AirButton btnClose;
        private ReaLTaiizor.Controls.DungeonLabel lblTotalAll;
        private ReaLTaiizor.Controls.DungeonHeaderLabel dungeonHeaderLabel1;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
    }
}