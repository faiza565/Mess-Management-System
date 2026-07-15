namespace OOPS_project
{
    partial class CartForm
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
            dgvCart = new DataGridView();
            lblTotal = new Label();
            btnPlaceOrder = new ReaLTaiizor.Controls.AirButton();
            btnRefresh = new ReaLTaiizor.Controls.AirButton();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(258, 33);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersWidth = 62;
            dgvCart.Size = new Size(842, 424);
            dgvCart.TabIndex = 0;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(287, 475);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(61, 25);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "TOTAL";
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnPlaceOrder.Font = new Font("Segoe UI", 9F);
            btnPlaceOrder.Image = null;
            btnPlaceOrder.Location = new Point(356, 564);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.NoRounding = false;
            btnPlaceOrder.Size = new Size(150, 68);
            btnPlaceOrder.TabIndex = 2;
            btnPlaceOrder.Text = "PLACE ORDER";
            btnPlaceOrder.Transparent = false;
            btnPlaceOrder.Click += btnPlaceOrder_Click_1;
            // 
            // btnRefresh
            // 
            btnRefresh.Customization = "7e3t//Ly8v/r6+v/5ubm/+vr6//f39//p6en/zw8PP8UFBT/gICA/w==";
            btnRefresh.Font = new Font("Segoe UI", 9F);
            btnRefresh.Image = null;
            btnRefresh.Location = new Point(706, 564);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.NoRounding = false;
            btnRefresh.Size = new Size(150, 68);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "REFRESH";
            btnRefresh.Transparent = false;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // CartForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1050);
            Controls.Add(btnRefresh);
            Controls.Add(btnPlaceOrder);
            Controls.Add(lblTotal);
            Controls.Add(dgvCart);
            Name = "CartForm";
            Text = "CartForm";
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCart;
        private Label lblTotal;
        private ReaLTaiizor.Controls.AirButton btnPlaceOrder;
        private ReaLTaiizor.Controls.AirButton btnRefresh;
    }
}