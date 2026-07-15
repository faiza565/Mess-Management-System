namespace OOPS_project
{
    partial class NotificationsForm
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
            dgvNotifications = new DataGridView();
            btnMarkRead = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).BeginInit();
            SuspendLayout();
            // 
            // dgvNotifications
            // 
            dgvNotifications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNotifications.Dock = DockStyle.Fill;
            dgvNotifications.Location = new Point(0, 0);
            dgvNotifications.Name = "dgvNotifications";
            dgvNotifications.RowHeadersWidth = 62;
            dgvNotifications.Size = new Size(1924, 1050);
            dgvNotifications.TabIndex = 0;
            dgvNotifications.CellContentClick += dgvNotifications_CellContentClick;
            // 
            // btnMarkRead
            // 
            btnMarkRead.Location = new Point(166, 522);
            btnMarkRead.Name = "btnMarkRead";
            btnMarkRead.Size = new Size(193, 44);
            btnMarkRead.TabIndex = 2;
            btnMarkRead.Text = "MARK AS READ";
            btnMarkRead.UseVisualStyleBackColor = true;
            btnMarkRead.Click += btnMarkRead_Click_1;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(409, 522);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(149, 44);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // NotificationsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnRefresh);
            Controls.Add(btnMarkRead);
            Controls.Add(dgvNotifications);
            Name = "NotificationsForm";
            Text = "NotificationsForm";
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvNotifications;
        private Button btnMarkRead;
        private Button btnRefresh;
    }
}