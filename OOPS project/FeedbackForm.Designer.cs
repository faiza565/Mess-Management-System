namespace OOPS_project
{
    partial class FeedbackForm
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
            btnSubmit = new ReaLTaiizor.Controls.LostCancelButton();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            txtTitle = new TextBox();
            txtMessage = new RichTextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.Crimson;
            btnSubmit.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.HoverColor = Color.IndianRed;
            btnSubmit.Image = null;
            btnSubmit.Location = new Point(589, 751);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(188, 95);
            btnSubmit.TabIndex = 1;
            btnSubmit.Text = "SUBMIT";
            btnSubmit.Click += btnSubmit_Click_1;
            // 
            // label1
            // 
            label1.BackColor = Color.Aquamarine;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveBorder;
            label1.Location = new Point(282, 200);
            label1.Name = "label1";
            label1.Size = new Size(156, 57);
            label1.TabIndex = 4;
            label1.Text = "        TITLE";
            // 
            // label2
            // 
            label2.BackColor = Color.Aquamarine;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveBorder;
            label2.Location = new Point(282, 377);
            label2.Name = "label2";
            label2.Size = new Size(173, 57);
            label2.TabIndex = 5;
            label2.Text = " DESCRIPTION";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Thistle;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(bigLabel1);
            panel1.Controls.Add(txtTitle);
            panel1.Controls.Add(txtMessage);
            panel1.Controls.Add(btnSubmit);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(0, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1926, 1049);
            panel1.TabIndex = 6;
            // 
            // bigLabel1
            // 
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Times New Roman", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bigLabel1.ForeColor = Color.Gray;
            bigLabel1.Location = new Point(411, 38);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(665, 100);
            bigLabel1.TabIndex = 13;
            bigLabel1.Text = "FEEDBACK / COMPLAINT";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(589, 211);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(402, 31);
            txtTitle.TabIndex = 12;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(589, 377);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(454, 232);
            txtMessage.TabIndex = 11;
            txtMessage.Text = "";
            // 
            // FeedbackForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(panel1);
            Name = "FeedbackForm";
            Text = "FeedbackForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.LostCancelButton btnSubmit;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private TextBox txtTitle;
        private RichTextBox txtMessage;
    }
}