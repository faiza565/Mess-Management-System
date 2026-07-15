namespace OOPS_project
{
    partial class AddMenuItemForm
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
            txtDishName = new ReaLTaiizor.Controls.DungeonTextBox();
            txtImagePath = new ReaLTaiizor.Controls.DungeonTextBox();
            btnBrowse = new ReaLTaiizor.Controls.ChatButtonRight();
            btnSave = new ReaLTaiizor.Controls.ChatButtonRight();
            btnCancel = new ReaLTaiizor.Controls.ChatButtonRight();
            cmbMealType = new ReaLTaiizor.Controls.CyberComboBox();
            cmbDayOfWeek = new ReaLTaiizor.Controls.CyberComboBox();
            nudPrice = new ReaLTaiizor.Controls.ForeverNumeric();
            pictureBoxPreview = new PictureBox();
            dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            dungeonLabel2 = new ReaLTaiizor.Controls.DungeonLabel();
            dungeonLabel3 = new ReaLTaiizor.Controls.DungeonLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).BeginInit();
            SuspendLayout();
            // 
            // txtDishName
            // 
            txtDishName.BackColor = Color.Transparent;
            txtDishName.BorderColor = Color.FromArgb(180, 180, 180);
            txtDishName.EdgeColor = Color.White;
            txtDishName.Font = new Font("Tahoma", 11F);
            txtDishName.ForeColor = Color.DimGray;
            txtDishName.Location = new Point(245, 307);
            txtDishName.MaxLength = 32767;
            txtDishName.Multiline = false;
            txtDishName.Name = "txtDishName";
            txtDishName.ReadOnly = false;
            txtDishName.Size = new Size(202, 37);
            txtDishName.TabIndex = 0;
            txtDishName.Text = "DISH NAME";
            txtDishName.TextAlignment = HorizontalAlignment.Left;
            txtDishName.UseSystemPasswordChar = false;
            // 
            // txtImagePath
            // 
            txtImagePath.BackColor = Color.Transparent;
            txtImagePath.BorderColor = Color.FromArgb(180, 180, 180);
            txtImagePath.EdgeColor = Color.White;
            txtImagePath.Font = new Font("Tahoma", 11F);
            txtImagePath.ForeColor = Color.DimGray;
            txtImagePath.Location = new Point(402, 567);
            txtImagePath.MaxLength = 32767;
            txtImagePath.Multiline = false;
            txtImagePath.Name = "txtImagePath";
            txtImagePath.ReadOnly = false;
            txtImagePath.Size = new Size(202, 37);
            txtImagePath.TabIndex = 1;
            txtImagePath.Text = "IMAGE PATH";
            txtImagePath.TextAlignment = HorizontalAlignment.Left;
            txtImagePath.UseSystemPasswordChar = false;
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.Transparent;
            btnBrowse.Font = new Font("Segoe UI", 12F);
            btnBrowse.ForeColor = Color.FromArgb(234, 234, 234);
            btnBrowse.Image = null;
            btnBrowse.ImageAlign = ContentAlignment.MiddleLeft;
            btnBrowse.InactiveColorA = Color.FromArgb(0, 176, 231);
            btnBrowse.InactiveColorB = Color.FromArgb(0, 152, 224);
            btnBrowse.Location = new Point(652, 564);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.PressedColorA = Color.FromArgb(0, 118, 176);
            btnBrowse.PressedColorB = Color.FromArgb(0, 149, 222);
            btnBrowse.PressedContourColorA = Color.FromArgb(0, 118, 176);
            btnBrowse.PressedContourColorB = Color.FromArgb(0, 118, 176);
            btnBrowse.Size = new Size(162, 40);
            btnBrowse.TabIndex = 3;
            btnBrowse.Text = "BROWSE";
            btnBrowse.TextAlignment = StringAlignment.Center;
            btnBrowse.Click += btnBrowse_Click_1;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.Font = new Font("Segoe UI", 12F);
            btnSave.ForeColor = Color.FromArgb(234, 234, 234);
            btnSave.Image = null;
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.InactiveColorA = Color.FromArgb(0, 176, 231);
            btnSave.InactiveColorB = Color.FromArgb(0, 152, 224);
            btnSave.Location = new Point(411, 869);
            btnSave.Name = "btnSave";
            btnSave.PressedColorA = Color.FromArgb(0, 118, 176);
            btnSave.PressedColorB = Color.FromArgb(0, 149, 222);
            btnSave.PressedContourColorA = Color.FromArgb(0, 118, 176);
            btnSave.PressedContourColorB = Color.FromArgb(0, 118, 176);
            btnSave.Size = new Size(249, 60);
            btnSave.TabIndex = 4;
            btnSave.Text = "SAVE";
            btnSave.TextAlignment = StringAlignment.Center;
            btnSave.Click += btnSave_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.Font = new Font("Segoe UI", 12F);
            btnCancel.ForeColor = Color.FromArgb(234, 234, 234);
            btnCancel.Image = null;
            btnCancel.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancel.InactiveColorA = Color.FromArgb(0, 176, 231);
            btnCancel.InactiveColorB = Color.FromArgb(0, 152, 224);
            btnCancel.Location = new Point(717, 869);
            btnCancel.Name = "btnCancel";
            btnCancel.PressedColorA = Color.FromArgb(0, 118, 176);
            btnCancel.PressedColorB = Color.FromArgb(0, 149, 222);
            btnCancel.PressedContourColorA = Color.FromArgb(0, 118, 176);
            btnCancel.PressedContourColorB = Color.FromArgb(0, 118, 176);
            btnCancel.Size = new Size(249, 60);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "CANCEL";
            btnCancel.TextAlignment = StringAlignment.Center;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // cmbMealType
            // 
            cmbMealType.BackColor = Color.FromArgb(37, 52, 68);
            cmbMealType.ColorArrow = Color.FromArgb(29, 200, 238);
            cmbMealType.ColorBackground = Color.FromArgb(37, 52, 68);
            cmbMealType.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            cmbMealType.ColorItemHover = Color.FromArgb(50, 70, 90);
            cmbMealType.ColorPen_1 = Color.FromArgb(29, 200, 238);
            cmbMealType.ColorPen_2 = Color.FromArgb(37, 52, 68);
            cmbMealType.CyberComboBoxStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            cmbMealType.DrawMode = DrawMode.OwnerDrawFixed;
            cmbMealType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMealType.FlatStyle = FlatStyle.Flat;
            cmbMealType.Font = new Font("Arial", 11F);
            cmbMealType.ForeColor = Color.FromArgb(245, 245, 245);
            cmbMealType.FormattingEnabled = true;
            cmbMealType.ItemHeight = 28;
            cmbMealType.Location = new Point(435, 200);
            cmbMealType.Name = "cmbMealType";
            cmbMealType.RGB = false;
            cmbMealType.Size = new Size(182, 34);
            cmbMealType.TabIndex = 6;
            cmbMealType.Timer_RGB = 300;
            cmbMealType.SelectedIndexChanged += cmbMealType_SelectedIndexChanged_1;
            // 
            // cmbDayOfWeek
            // 
            cmbDayOfWeek.BackColor = Color.FromArgb(37, 52, 68);
            cmbDayOfWeek.ColorArrow = Color.FromArgb(29, 200, 238);
            cmbDayOfWeek.ColorBackground = Color.FromArgb(37, 52, 68);
            cmbDayOfWeek.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            cmbDayOfWeek.ColorItemHover = Color.FromArgb(50, 70, 90);
            cmbDayOfWeek.ColorPen_1 = Color.FromArgb(29, 200, 238);
            cmbDayOfWeek.ColorPen_2 = Color.FromArgb(37, 52, 68);
            cmbDayOfWeek.CyberComboBoxStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            cmbDayOfWeek.DrawMode = DrawMode.OwnerDrawFixed;
            cmbDayOfWeek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDayOfWeek.FlatStyle = FlatStyle.Flat;
            cmbDayOfWeek.Font = new Font("Arial", 11F);
            cmbDayOfWeek.ForeColor = Color.FromArgb(245, 245, 245);
            cmbDayOfWeek.FormattingEnabled = true;
            cmbDayOfWeek.ItemHeight = 28;
            cmbDayOfWeek.Location = new Point(435, 127);
            cmbDayOfWeek.Name = "cmbDayOfWeek";
            cmbDayOfWeek.RGB = false;
            cmbDayOfWeek.Size = new Size(182, 34);
            cmbDayOfWeek.TabIndex = 7;
            cmbDayOfWeek.Timer_RGB = 300;
            cmbDayOfWeek.SelectedIndexChanged += cmbDayOfWeek_SelectedIndexChanged;
            // 
            // nudPrice
            // 
            nudPrice.BaseColor = Color.FromArgb(45, 47, 49);
            nudPrice.ButtonColorA = Color.FromArgb(35, 168, 109);
            nudPrice.ButtonColorB = Color.White;
            nudPrice.ButtonColorC = Color.White;
            nudPrice.Font = new Font("Segoe UI", 10F);
            nudPrice.ForeColor = Color.Silver;
            nudPrice.Location = new Point(522, 704);
            nudPrice.Maximum = 100L;
            nudPrice.Minimum = 0L;
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(112, 30);
            nudPrice.TabIndex = 9;
            nudPrice.Text = "foreverNumeric1";
            nudPrice.Value = 0L;
            // 
            // pictureBoxPreview
            // 
            pictureBoxPreview.Location = new Point(522, 307);
            pictureBoxPreview.Name = "pictureBoxPreview";
            pictureBoxPreview.Size = new Size(318, 228);
            pictureBoxPreview.TabIndex = 10;
            pictureBoxPreview.TabStop = false;
            // 
            // dungeonLabel1
            // 
            dungeonLabel1.AutoSize = true;
            dungeonLabel1.BackColor = Color.Transparent;
            dungeonLabel1.Font = new Font("Segoe UI", 11F);
            dungeonLabel1.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonLabel1.Location = new Point(360, 704);
            dungeonLabel1.Name = "dungeonLabel1";
            dungeonLabel1.Size = new Size(110, 30);
            dungeonLabel1.TabIndex = 11;
            dungeonLabel1.Text = "SET PRICE";
            // 
            // dungeonLabel2
            // 
            dungeonLabel2.AutoSize = true;
            dungeonLabel2.BackColor = Color.Transparent;
            dungeonLabel2.Font = new Font("Segoe UI", 11F);
            dungeonLabel2.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonLabel2.Location = new Point(127, 131);
            dungeonLabel2.Name = "dungeonLabel2";
            dungeonLabel2.Size = new Size(285, 30);
            dungeonLabel2.TabIndex = 12;
            dungeonLabel2.Text = "CHOOSE DAY OF THE WEEK";
            // 
            // dungeonLabel3
            // 
            dungeonLabel3.AutoSize = true;
            dungeonLabel3.BackColor = Color.Transparent;
            dungeonLabel3.Font = new Font("Segoe UI", 11F);
            dungeonLabel3.ForeColor = Color.FromArgb(76, 76, 77);
            dungeonLabel3.Location = new Point(162, 199);
            dungeonLabel3.Name = "dungeonLabel3";
            dungeonLabel3.Size = new Size(214, 30);
            dungeonLabel3.TabIndex = 13;
            dungeonLabel3.Text = "CHOOSE MEAL TYPE";
            // 
            // AddMenuItemForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(dungeonLabel3);
            Controls.Add(dungeonLabel2);
            Controls.Add(dungeonLabel1);
            Controls.Add(pictureBoxPreview);
            Controls.Add(nudPrice);
            Controls.Add(cmbDayOfWeek);
            Controls.Add(cmbMealType);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnBrowse);
            Controls.Add(txtImagePath);
            Controls.Add(txtDishName);
            Name = "AddMenuItemForm";
            Text = "AddMenuItemForm";
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.DungeonTextBox txtDishName;
        private ReaLTaiizor.Controls.DungeonTextBox txtImagePath;
        private ReaLTaiizor.Controls.ChatButtonRight btnBrowse;
        private ReaLTaiizor.Controls.ChatButtonRight btnSave;
        private ReaLTaiizor.Controls.ChatButtonRight btnCancel;
        private ReaLTaiizor.Controls.CyberComboBox cmbMealType;
        private ReaLTaiizor.Controls.CyberComboBox cmbDayOfWeek;
        private ReaLTaiizor.Controls.ForeverNumeric nudPrice;
        private PictureBox pictureBoxPreview;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel2;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel3;
    }
}