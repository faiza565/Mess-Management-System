namespace OOPS_project
{
    partial class AddEditUserForm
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
            txtEmail = new ReaLTaiizor.Controls.SkyTextBox();
            txtPassword = new ReaLTaiizor.Controls.SkyTextBox();
            txtFullName = new ReaLTaiizor.Controls.SkyTextBox();
            txtEmpNo = new ReaLTaiizor.Controls.SkyTextBox();
            txtContact = new ReaLTaiizor.Controls.SkyTextBox();
            cmbRole = new ComboBox();
            btnSave = new ReaLTaiizor.Controls.DreamButton();
            btnCancel = new ReaLTaiizor.Controls.DreamButton();
            SuspendLayout();
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(233, 233, 233);
            txtEmail.BaseColor = Color.Transparent;
            txtEmail.BorderColorA = Color.FromArgb(220, 220, 220);
            txtEmail.BorderColorB = Color.FromArgb(228, 228, 228);
            txtEmail.BorderColorC = Color.FromArgb(191, 191, 191);
            txtEmail.BorderColorD = Color.FromArgb(254, 254, 254);
            txtEmail.Font = new Font("Verdana", 6.75F, FontStyle.Bold);
            txtEmail.ForeColor = Color.FromArgb(27, 94, 137);
            txtEmail.Location = new Point(88, 60);
            txtEmail.MaxLength = 32767;
            txtEmail.MultiLine = false;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(112, 27);
            txtEmail.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            txtEmail.TabIndex = 0;
            txtEmail.Text = "EMAIL";
            txtEmail.TextAlignment = HorizontalAlignment.Left;
            txtEmail.UnknownBackColor = Color.FromArgb(43, 43, 43);
            txtEmail.UseSystemPasswordChar = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(233, 233, 233);
            txtPassword.BaseColor = Color.Transparent;
            txtPassword.BorderColorA = Color.FromArgb(220, 220, 220);
            txtPassword.BorderColorB = Color.FromArgb(228, 228, 228);
            txtPassword.BorderColorC = Color.FromArgb(191, 191, 191);
            txtPassword.BorderColorD = Color.FromArgb(254, 254, 254);
            txtPassword.Font = new Font("Verdana", 6.75F, FontStyle.Bold);
            txtPassword.ForeColor = Color.FromArgb(27, 94, 137);
            txtPassword.Location = new Point(88, 142);
            txtPassword.MaxLength = 32767;
            txtPassword.MultiLine = false;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(112, 27);
            txtPassword.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            txtPassword.TabIndex = 1;
            txtPassword.Text = "PASSWORD";
            txtPassword.TextAlignment = HorizontalAlignment.Left;
            txtPassword.UnknownBackColor = Color.FromArgb(43, 43, 43);
            txtPassword.UseSystemPasswordChar = false;
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.FromArgb(233, 233, 233);
            txtFullName.BaseColor = Color.Transparent;
            txtFullName.BorderColorA = Color.FromArgb(220, 220, 220);
            txtFullName.BorderColorB = Color.FromArgb(228, 228, 228);
            txtFullName.BorderColorC = Color.FromArgb(191, 191, 191);
            txtFullName.BorderColorD = Color.FromArgb(254, 254, 254);
            txtFullName.Font = new Font("Verdana", 6.75F, FontStyle.Bold);
            txtFullName.ForeColor = Color.FromArgb(27, 94, 137);
            txtFullName.Location = new Point(88, 212);
            txtFullName.MaxLength = 32767;
            txtFullName.MultiLine = false;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(112, 27);
            txtFullName.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            txtFullName.TabIndex = 2;
            txtFullName.Text = "FULL-NAME";
            txtFullName.TextAlignment = HorizontalAlignment.Left;
            txtFullName.UnknownBackColor = Color.FromArgb(43, 43, 43);
            txtFullName.UseSystemPasswordChar = false;
            // 
            // txtEmpNo
            // 
            txtEmpNo.BackColor = Color.FromArgb(233, 233, 233);
            txtEmpNo.BaseColor = Color.Transparent;
            txtEmpNo.BorderColorA = Color.FromArgb(220, 220, 220);
            txtEmpNo.BorderColorB = Color.FromArgb(228, 228, 228);
            txtEmpNo.BorderColorC = Color.FromArgb(191, 191, 191);
            txtEmpNo.BorderColorD = Color.FromArgb(254, 254, 254);
            txtEmpNo.Font = new Font("Verdana", 6.75F, FontStyle.Bold);
            txtEmpNo.ForeColor = Color.FromArgb(27, 94, 137);
            txtEmpNo.Location = new Point(88, 280);
            txtEmpNo.MaxLength = 32767;
            txtEmpNo.MultiLine = false;
            txtEmpNo.Name = "txtEmpNo";
            txtEmpNo.Size = new Size(112, 27);
            txtEmpNo.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            txtEmpNo.TabIndex = 3;
            txtEmpNo.Text = "EMP-NO";
            txtEmpNo.TextAlignment = HorizontalAlignment.Left;
            txtEmpNo.UnknownBackColor = Color.FromArgb(43, 43, 43);
            txtEmpNo.UseSystemPasswordChar = false;
            // 
            // txtContact
            // 
            txtContact.BackColor = Color.FromArgb(233, 233, 233);
            txtContact.BaseColor = Color.Transparent;
            txtContact.BorderColorA = Color.FromArgb(220, 220, 220);
            txtContact.BorderColorB = Color.FromArgb(228, 228, 228);
            txtContact.BorderColorC = Color.FromArgb(191, 191, 191);
            txtContact.BorderColorD = Color.FromArgb(254, 254, 254);
            txtContact.Font = new Font("Verdana", 6.75F, FontStyle.Bold);
            txtContact.ForeColor = Color.FromArgb(27, 94, 137);
            txtContact.Location = new Point(88, 348);
            txtContact.MaxLength = 32767;
            txtContact.MultiLine = false;
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(112, 27);
            txtContact.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            txtContact.TabIndex = 4;
            txtContact.Text = "CONTACT";
            txtContact.TextAlignment = HorizontalAlignment.Left;
            txtContact.UnknownBackColor = Color.FromArgb(43, 43, 43);
            txtContact.UseSystemPasswordChar = false;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(346, 25);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(182, 33);
            cmbRole.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.ColorA = Color.FromArgb(31, 31, 31);
            btnSave.ColorB = Color.FromArgb(41, 41, 41);
            btnSave.ColorC = Color.FromArgb(51, 51, 51);
            btnSave.ColorD = Color.FromArgb(0, 0, 0, 0);
            btnSave.ColorE = Color.FromArgb(25, 255, 255, 255);
            btnSave.ForeColor = Color.FromArgb(40, 218, 255);
            btnSave.Location = new Point(170, 381);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 33);
            btnSave.TabIndex = 6;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.ColorA = Color.FromArgb(31, 31, 31);
            btnCancel.ColorB = Color.FromArgb(41, 41, 41);
            btnCancel.ColorC = Color.FromArgb(51, 51, 51);
            btnCancel.ColorD = Color.FromArgb(0, 0, 0, 0);
            btnCancel.ColorE = Color.FromArgb(25, 255, 255, 255);
            btnCancel.ForeColor = Color.FromArgb(40, 218, 255);
            btnCancel.Location = new Point(348, 378);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(174, 36);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // AddEditUserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cmbRole);
            Controls.Add(txtContact);
            Controls.Add(txtEmpNo);
            Controls.Add(txtFullName);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Name = "AddEditUserForm";
            Text = "AddEditUserForm";
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.SkyTextBox txtEmail;
        private ReaLTaiizor.Controls.SkyTextBox txtPassword;
        private ReaLTaiizor.Controls.SkyTextBox txtFullName;
        private ReaLTaiizor.Controls.SkyTextBox txtEmpNo;
        private ReaLTaiizor.Controls.SkyTextBox txtContact;
        private ComboBox cmbRole;
        private ReaLTaiizor.Controls.DreamButton btnSave;
        private ReaLTaiizor.Controls.DreamButton btnCancel;
    }
}