namespace OOPS_project
{
    partial class DessertsForm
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
            flowLayoutPanelDesserts = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flowLayoutPanelDesserts
            // 
            flowLayoutPanelDesserts.AutoScroll = true;
            flowLayoutPanelDesserts.Dock = DockStyle.Fill;
            flowLayoutPanelDesserts.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelDesserts.Location = new Point(0, 0);
            flowLayoutPanelDesserts.Name = "flowLayoutPanelDesserts";
            flowLayoutPanelDesserts.Size = new Size(1924, 1050);
            flowLayoutPanelDesserts.TabIndex = 0;
            // 
            // DessertsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1924, 1050);
            Controls.Add(flowLayoutPanelDesserts);
            Name = "DessertsForm";
            Text = "DessertsForm";
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanelDesserts;
    }
}