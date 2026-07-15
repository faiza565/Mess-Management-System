namespace OOPS_project
{
    partial class ExtraServices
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
            flowLayoutPanelExtra = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flowLayoutPanelExtra
            // 
            flowLayoutPanelExtra.AutoScroll = true;
            flowLayoutPanelExtra.Dock = DockStyle.Fill;
            flowLayoutPanelExtra.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelExtra.Location = new Point(0, 0);
            flowLayoutPanelExtra.Name = "flowLayoutPanelExtra";
            flowLayoutPanelExtra.Size = new Size(1924, 1050);
            flowLayoutPanelExtra.TabIndex = 0;
            flowLayoutPanelExtra.WrapContents = false;
            // 
            // ExtraServices
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(flowLayoutPanelExtra);
            Name = "ExtraServices";
            Text = "ExtraServices";
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanelExtra;
    }
}