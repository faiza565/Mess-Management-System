namespace OOPS_project
{
    partial class ChefPendingOrdersForm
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
            dataGridView1 = new DataGridView();
            btnMarkPreparing = new ReaLTaiizor.Controls.HopeButton();
            btnMarkReady = new ReaLTaiizor.Controls.HopeButton();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1924, 1050);
            dataGridView1.TabIndex = 0;
            // 
            // btnMarkPreparing
            // 
            btnMarkPreparing.BorderColor = Color.FromArgb(220, 223, 230);
            btnMarkPreparing.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnMarkPreparing.DangerColor = Color.FromArgb(245, 108, 108);
            btnMarkPreparing.DefaultColor = Color.FromArgb(255, 255, 255);
            btnMarkPreparing.Font = new Font("Segoe UI", 12F);
            btnMarkPreparing.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnMarkPreparing.InfoColor = Color.FromArgb(144, 147, 153);
            btnMarkPreparing.Location = new Point(451, 834);
            btnMarkPreparing.Name = "btnMarkPreparing";
            btnMarkPreparing.PrimaryColor = Color.FromArgb(64, 158, 255);
            btnMarkPreparing.Size = new Size(180, 60);
            btnMarkPreparing.SuccessColor = Color.FromArgb(103, 194, 58);
            btnMarkPreparing.TabIndex = 1;
            btnMarkPreparing.Text = "PREPARING";
            btnMarkPreparing.TextColor = Color.White;
            btnMarkPreparing.WarningColor = Color.FromArgb(230, 162, 60);
            btnMarkPreparing.Click += btnMarkPreparing_Click_1;
            // 
            // btnMarkReady
            // 
            btnMarkReady.BorderColor = Color.FromArgb(220, 223, 230);
            btnMarkReady.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnMarkReady.DangerColor = Color.FromArgb(245, 108, 108);
            btnMarkReady.DefaultColor = Color.FromArgb(255, 255, 255);
            btnMarkReady.Font = new Font("Segoe UI", 12F);
            btnMarkReady.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnMarkReady.InfoColor = Color.FromArgb(144, 147, 153);
            btnMarkReady.Location = new Point(715, 834);
            btnMarkReady.Name = "btnMarkReady";
            btnMarkReady.PrimaryColor = Color.FromArgb(64, 158, 255);
            btnMarkReady.Size = new Size(180, 60);
            btnMarkReady.SuccessColor = Color.FromArgb(103, 194, 58);
            btnMarkReady.TabIndex = 2;
            btnMarkReady.Text = "READY";
            btnMarkReady.TextColor = Color.White;
            btnMarkReady.WarningColor = Color.FromArgb(230, 162, 60);
            btnMarkReady.Click += btnMarkReady_Click_1;
            // 
            // ChefPendingOrdersForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnMarkReady);
            Controls.Add(btnMarkPreparing);
            Controls.Add(dataGridView1);
            Name = "ChefPendingOrdersForm";
            Text = "ChefPendingOrdersForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private ReaLTaiizor.Controls.HopeButton btnMarkPreparing;
        private ReaLTaiizor.Controls.HopeButton btnMarkReady;
    }
}