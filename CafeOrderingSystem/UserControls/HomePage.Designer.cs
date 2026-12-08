namespace CafeOrderingSystem.UserControls
{
    partial class HomePage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.panelProducts = new System.Windows.Forms.Panel();
            this.lblProductsCount = new System.Windows.Forms.Label();
            this.lblProductsTitle = new System.Windows.Forms.Label();
            this.panelCustomers = new System.Windows.Forms.Panel();
            this.lblCustomersCount = new System.Windows.Forms.Label();
            this.lblCustomersTitle = new System.Windows.Forms.Label();
            this.panelCart = new System.Windows.Forms.Panel();
            this.lblCartTotal = new System.Windows.Forms.Label();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.panelOrders = new System.Windows.Forms.Panel();
            this.lblOrdersCount = new System.Windows.Forms.Label();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSales = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.panelProducts.SuspendLayout();
            this.panelCustomers.SuspendLayout();
            this.panelCart.SuspendLayout();
            this.panelOrders.SuspendLayout();
            this.SuspendLayout();

            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWelcome.Location = new System.Drawing.Point(30, 30);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(430, 50);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "☕  Cafe Ordering System";

            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblSub.ForeColor = System.Drawing.Color.Gray;
            this.lblSub.Location = new System.Drawing.Point(34, 85);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(300, 25);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Good food, simple ordering";

            this.panelProducts.BackColor = System.Drawing.Color.White;
            this.panelProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelProducts.Controls.Add(this.lblProductsCount);
            this.panelProducts.Controls.Add(this.lblProductsTitle);
            this.panelProducts.Location = new System.Drawing.Point(34, 140);
            this.panelProducts.Name = "panelProducts";
            this.panelProducts.Size = new System.Drawing.Size(300, 110);
            this.panelProducts.TabIndex = 2;

            this.lblProductsTitle.AutoSize = true;
            this.lblProductsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblProductsTitle.Location = new System.Drawing.Point(15, 15);
            this.lblProductsTitle.Name = "lblProductsTitle";
            this.lblProductsTitle.Size = new System.Drawing.Size(90, 25);
            this.lblProductsTitle.TabIndex = 0;
            this.lblProductsTitle.Text = "Products";

            this.lblProductsCount.AutoSize = true;
            this.lblProductsCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblProductsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblProductsCount.Location = new System.Drawing.Point(15, 45);
            this.lblProductsCount.Name = "lblProductsCount";
            this.lblProductsCount.Size = new System.Drawing.Size(45, 54);
            this.lblProductsCount.TabIndex = 1;
            this.lblProductsCount.Text = "0";

            this.panelCustomers.BackColor = System.Drawing.Color.White;
            this.panelCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCustomers.Controls.Add(this.lblCustomersCount);
            this.panelCustomers.Controls.Add(this.lblCustomersTitle);
            this.panelCustomers.Location = new System.Drawing.Point(360, 140);
            this.panelCustomers.Name = "panelCustomers";
            this.panelCustomers.Size = new System.Drawing.Size(300, 110);
            this.panelCustomers.TabIndex = 3;

            this.lblCustomersTitle.AutoSize = true;
            this.lblCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCustomersTitle.Location = new System.Drawing.Point(15, 15);
            this.lblCustomersTitle.Name = "lblCustomersTitle";
            this.lblCustomersTitle.Size = new System.Drawing.Size(105, 25);
            this.lblCustomersTitle.TabIndex = 0;
            this.lblCustomersTitle.Text = "Customers";

            this.lblCustomersCount.AutoSize = true;
            this.lblCustomersCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblCustomersCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblCustomersCount.Location = new System.Drawing.Point(15, 45);
            this.lblCustomersCount.Name = "lblCustomersCount";
            this.lblCustomersCount.Size = new System.Drawing.Size(45, 54);
            this.lblCustomersCount.TabIndex = 1;
            this.lblCustomersCount.Text = "0";

            this.panelCart.BackColor = System.Drawing.Color.White;
            this.panelCart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCart.Controls.Add(this.lblCartTotal);
            this.panelCart.Controls.Add(this.lblCartTitle);
            this.panelCart.Location = new System.Drawing.Point(34, 270);
            this.panelCart.Name = "panelCart";
            this.panelCart.Size = new System.Drawing.Size(300, 110);
            this.panelCart.TabIndex = 4;

            this.lblCartTitle.AutoSize = true;
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCartTitle.Location = new System.Drawing.Point(15, 15);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(90, 25);
            this.lblCartTitle.TabIndex = 0;
            this.lblCartTitle.Text = "Cart Total";

            this.lblCartTotal.AutoSize = true;
            this.lblCartTotal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblCartTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblCartTotal.Location = new System.Drawing.Point(15, 50);
            this.lblCartTotal.Name = "lblCartTotal";
            this.lblCartTotal.Size = new System.Drawing.Size(110, 46);
            this.lblCartTotal.TabIndex = 1;
            this.lblCartTotal.Text = "Rs. 0";

            this.panelOrders.BackColor = System.Drawing.Color.White;
            this.panelOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelOrders.Controls.Add(this.lblOrdersCount);
            this.panelOrders.Controls.Add(this.lblOrdersTitle);
            this.panelOrders.Location = new System.Drawing.Point(360, 270);
            this.panelOrders.Name = "panelOrders";
            this.panelOrders.Size = new System.Drawing.Size(300, 110);
            this.panelOrders.TabIndex = 5;

            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.Location = new System.Drawing.Point(15, 15);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(70, 25);
            this.lblOrdersTitle.TabIndex = 0;
            this.lblOrdersTitle.Text = "Orders";

            this.lblOrdersCount.AutoSize = true;
            this.lblOrdersCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblOrdersCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblOrdersCount.Location = new System.Drawing.Point(15, 45);
            this.lblOrdersCount.Name = "lblOrdersCount";
            this.lblOrdersCount.Size = new System.Drawing.Size(45, 54);
            this.lblOrdersCount.TabIndex = 1;
            this.lblOrdersCount.Text = "0";

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(34, 410);
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 40);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "↻  Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);


            this.lblSales.AutoSize = true;
            this.lblSales.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSales.Location = new System.Drawing.Point(34, 470);
            this.lblSales.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(200, 28);
            this.lblSales.TabIndex = 7;
            this.lblSales.Text = "Total Sales: Rs. 0";
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(60)))), ((int)(((byte)(50)))));
            this.lblLowStock.Location = new System.Drawing.Point(34, 505);
            this.lblLowStock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(200, 28);
            this.lblLowStock.TabIndex = 8;
            this.lblLowStock.Text = "Low stock items: 0";

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.lblLowStock);
            this.Controls.Add(this.lblSales);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.panelOrders);
            this.Controls.Add(this.panelCart);
            this.Controls.Add(this.panelCustomers);
            this.Controls.Add(this.panelProducts);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblWelcome);
            this.Name = "HomePage";
            this.Size = new System.Drawing.Size(770, 650);
            this.panelProducts.ResumeLayout(false);
            this.panelProducts.PerformLayout();
            this.panelCustomers.ResumeLayout(false);
            this.panelCustomers.PerformLayout();
            this.panelCart.ResumeLayout(false);
            this.panelCart.PerformLayout();
            this.panelOrders.ResumeLayout(false);
            this.panelOrders.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel panelProducts;
        private System.Windows.Forms.Label lblProductsCount;
        private System.Windows.Forms.Label lblProductsTitle;
        private System.Windows.Forms.Panel panelCustomers;
        private System.Windows.Forms.Label lblCustomersCount;
        private System.Windows.Forms.Label lblCustomersTitle;
        private System.Windows.Forms.Panel panelCart;
        private System.Windows.Forms.Label lblCartTotal;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.Panel panelOrders;
        private System.Windows.Forms.Label lblOrdersCount;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSales;
        private System.Windows.Forms.Label lblLowStock;
    }
}
