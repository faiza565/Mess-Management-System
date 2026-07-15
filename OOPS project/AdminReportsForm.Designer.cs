namespace OOPS_project
{
    partial class AdminReportsForm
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
            tabControl1 = new TabControl();
            OrderReport = new TabPage();
            MealAnalysis = new TabPage();
            dgvOrders = new DataGridView();
            btnRefreshOrders = new ReaLTaiizor.Controls.AirButton();
            dgvMealReport = new DataGridView();
            btnRefreshMeals = new ReaLTaiizor.Controls.AirButton();
            lblStudentCount = new ReaLTaiizor.Controls.DungeonLabel();
            tabControl1.SuspendLayout();
            OrderReport.SuspendLayout();
            MealAnalysis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMealReport).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(OrderReport);
            tabControl1.Controls.Add(MealAnalysis);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1924, 1050);
            tabControl1.TabIndex = 0;
            // 
            // OrderReport
            // 
            OrderReport.Controls.Add(btnRefreshOrders);
            OrderReport.Controls.Add(dgvOrders);
            OrderReport.Location = new Point(4, 34);
            OrderReport.Name = "OrderReport";
            OrderReport.Padding = new Padding(3);
            OrderReport.Size = new Size(1916, 1012);
            OrderReport.TabIndex = 0;
            OrderReport.Text = "Order Report";
            OrderReport.UseVisualStyleBackColor = true;
            // 
            // MealAnalysis
            // 
            MealAnalysis.Controls.Add(lblStudentCount);
            MealAnalysis.Controls.Add(btnRefreshMeals);
            MealAnalysis.Controls.Add(dgvMealReport);
            MealAnalysis.Location = new Point(4, 34);
            MealAnalysis.Name = "MealAnalysis";
            MealAnalysis.Padding = new Padding(3);
            MealAnalysis.Size = new Size(1916, 1012);
            MealAnalysis.TabIndex = 1;
            MealAnalysis.Text = "Meal Analysis";
            MealAnalysis.UseVisualStyleBackColor = true;
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.Location = new Point(3, 3);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.RowHeadersWidth = 62;
            dgvOrders.Size = new Size(1910, 1006);
            dgvOrders.TabIndex = 0;
            // 
            // btnRefreshOrders
            // 
            btnRefreshOrders.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnRefreshOrders.Font = new Font("Segoe UI", 9F);
            btnRefreshOrders.Image = null;
            btnRefreshOrders.Location = new Point(583, 421);
            btnRefreshOrders.Name = "btnRefreshOrders";
            btnRefreshOrders.NoRounding = false;
            btnRefreshOrders.Size = new Size(218, 68);
            btnRefreshOrders.TabIndex = 1;
            btnRefreshOrders.Text = "REFRESH ORDERS";
            btnRefreshOrders.Transparent = false;
            // 
            // dgvMealReport
            // 
            dgvMealReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMealReport.Dock = DockStyle.Fill;
            dgvMealReport.Location = new Point(3, 3);
            dgvMealReport.Name = "dgvMealReport";
            dgvMealReport.RowHeadersWidth = 62;
            dgvMealReport.Size = new Size(1910, 1006);
            dgvMealReport.TabIndex = 0;
            // 
            // btnRefreshMeals
            // 
            btnRefreshMeals.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnRefreshMeals.Font = new Font("Segoe UI", 9F);
            btnRefreshMeals.Image = null;
            btnRefreshMeals.Location = new Point(629, 484);
            btnRefreshMeals.Name = "btnRefreshMeals";
            btnRefreshMeals.NoRounding = false;
            btnRefreshMeals.Size = new Size(150, 68);
            btnRefreshMeals.TabIndex = 1;
            btnRefreshMeals.Text = "REFRESH MEALS";
            btnRefreshMeals.Transparent = false;
            // 
            // lblStudentCount
            // 
            lblStudentCount.AutoSize = true;
            lblStudentCount.BackColor = Color.Transparent;
            lblStudentCount.Font = new Font("Segoe UI", 11F);
            lblStudentCount.ForeColor = Color.FromArgb(76, 76, 77);
            lblStudentCount.Location = new Point(148, 484);
            lblStudentCount.Name = "lblStudentCount";
            lblStudentCount.Size = new Size(190, 30);
            lblStudentCount.TabIndex = 2;
            lblStudentCount.Text = "TOTAL STUDENTS:";
            // 
            // AdminReportsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(tabControl1);
            Name = "AdminReportsForm";
            Text = "AdminReportsForm";
            tabControl1.ResumeLayout(false);
            OrderReport.ResumeLayout(false);
            MealAnalysis.ResumeLayout(false);
            MealAnalysis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMealReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage OrderReport;
        private TabPage MealAnalysis;
        private ReaLTaiizor.Controls.AirButton btnRefreshOrders;
        private DataGridView dgvOrders;
        private ReaLTaiizor.Controls.DungeonLabel lblStudentCount;
        private ReaLTaiizor.Controls.AirButton btnRefreshMeals;
        private DataGridView dgvMealReport;
    }
}