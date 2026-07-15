namespace OOPS_project
{
    partial class AdminComplaintsForm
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
            dgvComplaints = new DataGridView();
            btnReply = new ReaLTaiizor.Controls.AirButton();
            btnRefresh = new ReaLTaiizor.Controls.AirButton();
            ((System.ComponentModel.ISupportInitialize)dgvComplaints).BeginInit();
            SuspendLayout();
            // 
            // dgvComplaints
            // 
            dgvComplaints.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComplaints.Dock = DockStyle.Fill;
            dgvComplaints.Location = new Point(0, 0);
            dgvComplaints.Name = "dgvComplaints";
            dgvComplaints.RowHeadersWidth = 62;
            dgvComplaints.Size = new Size(1924, 1050);
            dgvComplaints.TabIndex = 0;
           
            // 
            // btnReply
            // 
            btnReply.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnReply.Font = new Font("Segoe UI", 9F);
            btnReply.Image = null;
            btnReply.Location = new Point(509, 599);
            btnReply.Name = "btnReply";
            btnReply.NoRounding = false;
            btnReply.Size = new Size(150, 68);
            btnReply.TabIndex = 1;
            btnReply.Text = "REPLY";
            btnReply.Transparent = false;
            btnReply.Click += btnReply_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnRefresh.Font = new Font("Segoe UI", 9F);
            btnRefresh.Image = null;
            btnRefresh.Location = new Point(726, 599);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.NoRounding = false;
            btnRefresh.Size = new Size(150, 68);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "REFRESH";
            btnRefresh.Transparent = false;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // AdminComplaintsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnRefresh);
            Controls.Add(btnReply);
            Controls.Add(dgvComplaints);
            Name = "AdminComplaintsForm";
            Text = "AdminComplaintsForm";
            ((System.ComponentModel.ISupportInitialize)dgvComplaints).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvComplaints;
        private ReaLTaiizor.Controls.AirButton btnReply;
        private ReaLTaiizor.Controls.AirButton btnRefresh;
    }
}