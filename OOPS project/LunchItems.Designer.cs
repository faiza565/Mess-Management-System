namespace OOPS_project
{
    partial class LunchItems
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
            flowLayoutPanelLunch = new FlowLayoutPanel();
            btnBack = new ReaLTaiizor.Controls.AirButton();
            flowLayoutPanelLunch.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanelLunch
            // 
            flowLayoutPanelLunch.AutoScroll = true;
            flowLayoutPanelLunch.Controls.Add(btnBack);
            flowLayoutPanelLunch.Dock = DockStyle.Fill;
            flowLayoutPanelLunch.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelLunch.Location = new Point(0, 0);
            flowLayoutPanelLunch.Name = "flowLayoutPanelLunch";
            flowLayoutPanelLunch.Size = new Size(1924, 1050);
            flowLayoutPanelLunch.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnBack.Font = new Font("Segoe UI", 9F);
            btnBack.Image = null;
            btnBack.Location = new Point(3, 3);
            btnBack.Name = "btnBack";
            btnBack.NoRounding = false;
            btnBack.Size = new Size(213, 56);
            btnBack.TabIndex = 0;
            btnBack.Text = "<---- BACK TO MENU";
            btnBack.Transparent = false;
           
            // 
            // LunchItems
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(flowLayoutPanelLunch);
            Name = "LunchItems";
            Text = "LunchItems";
            flowLayoutPanelLunch.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanelLunch;
        private ReaLTaiizor.Controls.AirButton btnBack;
    }
}