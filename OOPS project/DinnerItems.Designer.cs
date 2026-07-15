namespace OOPS_project
{
    partial class DinnerItems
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
            flowLayoutPanelDinner = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flowLayoutPanelDinner
            // 
            flowLayoutPanelDinner.AutoScroll = true;
            flowLayoutPanelDinner.Dock = DockStyle.Fill;
            flowLayoutPanelDinner.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelDinner.Location = new Point(0, 0);
            flowLayoutPanelDinner.Name = "flowLayoutPanelDinner";
            flowLayoutPanelDinner.Size = new Size(1924, 1050);
            flowLayoutPanelDinner.TabIndex = 0;
            flowLayoutPanelDinner.WrapContents = false;
            // 
            // DinnerItems
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(flowLayoutPanelDinner);
            Name = "DinnerItems";
            Text = "DinnerItems";
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanelDinner;
    }
}