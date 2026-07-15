namespace OOPS_project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            checkBox2 = new CheckBox();
            button1 = new Button();
            linkLabel1 = new LinkLabel();
            textBox4 = new TextBox();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            EMAIL = new TextBox();
            textBox3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 179);
            label1.Name = "label1";
            label1.Size = new Size(404, 57);
            label1.TabIndex = 1;
            label1.Text = "WELCOME BACK ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("SimSun", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(41, 293);
            label2.Name = "label2";
            label2.Size = new Size(571, 44);
            label2.TabIndex = 0;
            label2.Text = "PLEASE LOGIN TO CONTINUE";
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.BackColor = Color.PaleGreen;
            checkBox2.Location = new Point(328, 813);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(159, 29);
            checkBox2.TabIndex = 8;
            checkBox2.Text = "REMEMBER ME";
            checkBox2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 128, 0);
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(486, 893);
            button1.Name = "button1";
            button1.Size = new Size(300, 50);
            button1.TabIndex = 13;
            button1.Text = "LOGIN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = SystemColors.ActiveCaption;
            linkLabel1.BorderStyle = BorderStyle.FixedSingle;
            linkLabel1.ForeColor = SystemColors.ActiveCaptionText;
            linkLabel1.LinkColor = Color.White;
            linkLabel1.Location = new Point(778, 813);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(187, 27);
            linkLabel1.TabIndex = 19;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "FORGET PASSWORD?";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(0, 0);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 31);
            textBox4.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(364, 369);
            label3.Name = "label3";
            label3.Size = new Size(556, 60);
            label3.TabIndex = 21;
            label3.Text = "WANT TO LOGIN AS?";
            label3.Click += label3_Click_1;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.WhatsApp_Image_2026_04_23_at_8_03_36_PM__2_;
            pictureBox2.Location = new Point(818, 494);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(112, 83);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 23;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            pictureBox2.MouseEnter += pictureBox2_MouseEnter_1;
            pictureBox2.MouseLeave += pictureBox2_MouseLeave_1;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.WhatsApp_Image_2026_04_23_at_8_03_36_PM__1_;
            pictureBox3.Location = new Point(554, 494);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Padding = new Padding(5);
            pictureBox3.Size = new Size(119, 83);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 25;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            pictureBox3.MouseEnter += pictureBox3_MouseEnter;
            pictureBox3.MouseLeave += pictureBox3_MouseLeave;
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.Fixed3D;
            pictureBox4.Image = Properties.Resources.WhatsApp_Image_2026_04_23_at_8_03_36_PM;
            pictureBox4.Location = new Point(288, 494);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(117, 83);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 27;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            pictureBox4.MouseEnter += pictureBox4_MouseEnter;
            pictureBox4.MouseLeave += pictureBox4_MouseLeave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(311, 597);
            label4.Name = "label4";
            label4.Size = new Size(54, 25);
            label4.TabIndex = 29;
            label4.Text = "USER";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(584, 597);
            label5.Name = "label5";
            label5.Size = new Size(71, 25);
            label5.TabIndex = 31;
            label5.Text = "ADMIN";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(803, 597);
            label6.Name = "label6";
            label6.Size = new Size(162, 25);
            label6.TabIndex = 33;
            label6.Text = "CHEF SUPERVISOR";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = Properties.Resources.WhatsApp_Image_2026_04_21_at_12_021;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1478, 1050);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // EMAIL
            // 
            EMAIL.Location = new Point(476, 659);
            EMAIL.Name = "EMAIL";
            EMAIL.PlaceholderText = "EMAIL";
            EMAIL.Size = new Size(300, 31);
            EMAIL.TabIndex = 38;
            EMAIL.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(476, 731);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(300, 31);
            textBox3.TabIndex = 40;
            textBox3.Text = "PASSWORD";
            textBox3.TextChanged += textBox3_TextChanged_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1478, 1050);
            Controls.Add(textBox3);
            Controls.Add(EMAIL);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(label3);
            Controls.Add(linkLabel1);
            Controls.Add(button1);
            Controls.Add(checkBox2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mess Management System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private CheckBox checkBox2;
        private Button button1;
        private LinkLabel linkLabel1;
        private TextBox textBox4;
        private Label label3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Label label4;
        private Label label5;
        private Label label6;
        private PictureBox pictureBox1;
        private TextBox EMAIL;
        private TextBox textBox3;
    }
}
