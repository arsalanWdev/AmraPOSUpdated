namespace AmraPOS
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblTransactions;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.Label lblCustomers;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Label lblOutOfStock;
        private System.Windows.Forms.Label lblRecent;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.Label lblMonthly;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnNewSale;
        private System.Windows.Forms.Button btnReturns;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnExpenses;
        private System.Windows.Forms.Button btnCashClosing;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnActivityLog;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.DataGridView dgvTop;
        private System.Windows.Forms.DataGridView dgvMonthly;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentBill;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonthName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonthBills;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonthSales;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.lblTransactions = new System.Windows.Forms.Label();
            this.lblMonth = new System.Windows.Forms.Label();
            this.lblProducts = new System.Windows.Forms.Label();
            this.lblCustomers = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.lblOutOfStock = new System.Windows.Forms.Label();
            this.lblRecent = new System.Windows.Forms.Label();
            this.lblTop = new System.Windows.Forms.Label();
            this.lblMonthly = new System.Windows.Forms.Label();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnNewSale = new System.Windows.Forms.Button();
            this.btnReturns = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnExpenses = new System.Windows.Forms.Button();
            this.btnCashClosing = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnActivityLog = new System.Windows.Forms.Button();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.colRecentBill = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTop = new System.Windows.Forms.DataGridView();
            this.colTopProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMonthly = new System.Windows.Forms.DataGridView();
            this.colMonthName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonthBills = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonthSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonthly)).BeginInit();
            this.SuspendLayout();
            
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(352, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "AMRA POS";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(20, 48);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(560, 22);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome";
            
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.lblTotalRevenue.Location = new System.Drawing.Point(20, 78);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(480, 24);
            this.lblTotalRevenue.TabIndex = 2;
            this.lblTotalRevenue.Text = "Total Revenue: Rs 0.00";
            
            this.lblRevenue.Location = new System.Drawing.Point(20, 110);
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.Size = new System.Drawing.Size(480, 22);
            this.lblRevenue.TabIndex = 3;
            this.lblRevenue.Text = "Today Revenue: Rs 0.00";
            
            this.lblTransactions.Location = new System.Drawing.Point(20, 134);
            this.lblTransactions.Name = "lblTransactions";
            this.lblTransactions.Size = new System.Drawing.Size(480, 22);
            this.lblTransactions.TabIndex = 4;
            this.lblTransactions.Text = "Today Transactions: 0";
            
            this.lblMonth.Location = new System.Drawing.Point(20, 158);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(480, 22);
            this.lblMonth.TabIndex = 5;
            this.lblMonth.Text = "This Month Revenue: Rs 0.00";
            
            this.lblProducts.Location = new System.Drawing.Point(20, 182);
            this.lblProducts.Name = "lblProducts";
            this.lblProducts.Size = new System.Drawing.Size(480, 22);
            this.lblProducts.TabIndex = 6;
            this.lblProducts.Text = "Total Products: 0";
            
            this.lblCustomers.Location = new System.Drawing.Point(20, 206);
            this.lblCustomers.Name = "lblCustomers";
            this.lblCustomers.Size = new System.Drawing.Size(480, 22);
            this.lblCustomers.TabIndex = 7;
            this.lblCustomers.Text = "Total Customers: 0";
            
            this.lblLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(90)))), ((int)(((byte)(0)))));
            this.lblLowStock.Location = new System.Drawing.Point(20, 230);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(480, 22);
            this.lblLowStock.TabIndex = 8;
            this.lblLowStock.Text = "Low Stock Products: 0";
            
            this.lblOutOfStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblOutOfStock.Location = new System.Drawing.Point(20, 254);
            this.lblOutOfStock.Name = "lblOutOfStock";
            this.lblOutOfStock.Size = new System.Drawing.Size(480, 22);
            this.lblOutOfStock.TabIndex = 9;
            this.lblOutOfStock.Text = "Out of Stock Products: 0";
            
            this.lblRecent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRecent.Location = new System.Drawing.Point(20, 362);
            this.lblRecent.Name = "lblRecent";
            this.lblRecent.Size = new System.Drawing.Size(320, 22);
            this.lblRecent.TabIndex = 20;
            this.lblRecent.Text = "Recent Sales:";
            
            this.lblTop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTop.Location = new System.Drawing.Point(356, 362);
            this.lblTop.Name = "lblTop";
            this.lblTop.Size = new System.Drawing.Size(320, 22);
            this.lblTop.TabIndex = 22;
            this.lblTop.Text = "Top 5 Best Selling Products:";
            
            this.lblMonthly.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMonthly.Location = new System.Drawing.Point(692, 362);
            this.lblMonthly.Name = "lblMonthly";
            this.lblMonthly.Size = new System.Drawing.Size(312, 22);
            this.lblMonthly.TabIndex = 24;
            this.lblMonthly.Text = "Monthly Sales Summary (this year):";
            
            this.btnProducts.Location = new System.Drawing.Point(520, 82);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(210, 30);
            this.btnProducts.TabIndex = 10;
            this.btnProducts.Text = "Products and Inventory";
            this.btnProducts.UseVisualStyleBackColor = true;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            
            this.btnCustomers.Location = new System.Drawing.Point(520, 120);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(210, 30);
            this.btnCustomers.TabIndex = 11;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.UseVisualStyleBackColor = true;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
             
            this.btnNewSale.Location = new System.Drawing.Point(520, 158);
            this.btnNewSale.Name = "btnNewSale";
            this.btnNewSale.Size = new System.Drawing.Size(210, 30);
            this.btnNewSale.TabIndex = 12;
            this.btnNewSale.Text = "New Sale (Billing)";
            this.btnNewSale.UseVisualStyleBackColor = true;
            this.btnNewSale.Click += new System.EventHandler(this.btnNewSale_Click);
            
            this.btnReturns.Location = new System.Drawing.Point(520, 196);
            this.btnReturns.Name = "btnReturns";
            this.btnReturns.Size = new System.Drawing.Size(210, 30);
            this.btnReturns.TabIndex = 13;
            this.btnReturns.Text = "Sales Returns";
            this.btnReturns.UseVisualStyleBackColor = true;
            this.btnReturns.Click += new System.EventHandler(this.btnReturns_Click);
            
            this.btnReport.Location = new System.Drawing.Point(520, 234);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(210, 30);
            this.btnReport.TabIndex = 14;
            this.btnReport.Text = "Sales and Profit Report";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
           
            this.btnExpenses.Location = new System.Drawing.Point(520, 272);
            this.btnExpenses.Name = "btnExpenses";
            this.btnExpenses.Size = new System.Drawing.Size(210, 30);
            this.btnExpenses.TabIndex = 15;
            this.btnExpenses.Text = "Expenses";
            this.btnExpenses.UseVisualStyleBackColor = true;
            this.btnExpenses.Click += new System.EventHandler(this.btnExpenses_Click);
            
            this.btnCashClosing.Location = new System.Drawing.Point(520, 310);
            this.btnCashClosing.Name = "btnCashClosing";
            this.btnCashClosing.Size = new System.Drawing.Size(210, 30);
            this.btnCashClosing.TabIndex = 16;
            this.btnCashClosing.Text = "Cash Closing";
            this.btnCashClosing.UseVisualStyleBackColor = true;
            this.btnCashClosing.Click += new System.EventHandler(this.btnCashClosing_Click);
            
            this.btnUsers.Location = new System.Drawing.Point(770, 82);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(210, 30);
            this.btnUsers.TabIndex = 17;
            this.btnUsers.Text = "User Management";
            this.btnUsers.UseVisualStyleBackColor = true;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            
            this.btnSettings.Location = new System.Drawing.Point(770, 120);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(210, 30);
            this.btnSettings.TabIndex = 18;
            this.btnSettings.Text = "Shop Settings";
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            
            this.btnActivityLog.Location = new System.Drawing.Point(770, 158);
            this.btnActivityLog.Name = "btnActivityLog";
            this.btnActivityLog.Size = new System.Drawing.Size(210, 30);
            this.btnActivityLog.TabIndex = 19;
            this.btnActivityLog.Text = "Activity Log";
            this.btnActivityLog.UseVisualStyleBackColor = true;
            this.btnActivityLog.Click += new System.EventHandler(this.btnActivityLog_Click);
            
            this.btnBackup.Location = new System.Drawing.Point(770, 196);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(210, 30);
            this.btnBackup.TabIndex = 21;
            this.btnBackup.Text = "Backup and Restore";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
             
            this.btnChangePassword.Location = new System.Drawing.Point(770, 234);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(210, 30);
            this.btnChangePassword.TabIndex = 23;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            
            this.btnLogout.Location = new System.Drawing.Point(770, 272);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(210, 30);
            this.btnLogout.TabIndex = 25;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            
            this.dgvRecent.AllowUserToAddRows = false;
            this.dgvRecent.AllowUserToDeleteRows = false;
            this.dgvRecent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRecentBill,
            this.colRecentCustomer,
            this.colRecentDate,
            this.colRecentTotal});
            this.dgvRecent.Location = new System.Drawing.Point(20, 386);
            this.dgvRecent.MultiSelect = false;
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.ReadOnly = true;
            this.dgvRecent.RowHeadersVisible = false;
            this.dgvRecent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecent.Size = new System.Drawing.Size(320, 250);
            this.dgvRecent.TabIndex = 26;
            
            this.colRecentBill.FillWeight = 45F;
            this.colRecentBill.HeaderText = "Bill No";
            this.colRecentBill.Name = "colRecentBill";
            this.colRecentBill.ReadOnly = true;
           
            this.colRecentCustomer.FillWeight = 110F;
            this.colRecentCustomer.HeaderText = "Customer";
            this.colRecentCustomer.Name = "colRecentCustomer";
            this.colRecentCustomer.ReadOnly = true;
           
            this.colRecentDate.FillWeight = 95F;
            this.colRecentDate.HeaderText = "Date";
            this.colRecentDate.Name = "colRecentDate";
            this.colRecentDate.ReadOnly = true;
           
            this.colRecentTotal.FillWeight = 60F;
            this.colRecentTotal.HeaderText = "Total";
            this.colRecentTotal.Name = "colRecentTotal";
            this.colRecentTotal.ReadOnly = true;
            
            this.dgvTop.AllowUserToAddRows = false;
            this.dgvTop.AllowUserToDeleteRows = false;
            this.dgvTop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTopProduct,
            this.colTopQty,
            this.colTopSales});
            this.dgvTop.Location = new System.Drawing.Point(356, 386);
            this.dgvTop.MultiSelect = false;
            this.dgvTop.Name = "dgvTop";
            this.dgvTop.ReadOnly = true;
            this.dgvTop.RowHeadersVisible = false;
            this.dgvTop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTop.Size = new System.Drawing.Size(320, 250);
            this.dgvTop.TabIndex = 27;
           
            this.colTopProduct.FillWeight = 150F;
            this.colTopProduct.HeaderText = "Product";
            this.colTopProduct.Name = "colTopProduct";
            this.colTopProduct.ReadOnly = true;
            
            this.colTopQty.FillWeight = 55F;
            this.colTopQty.HeaderText = "Qty Sold";
            this.colTopQty.Name = "colTopQty";
            this.colTopQty.ReadOnly = true;
            
            this.colTopSales.FillWeight = 70F;
            this.colTopSales.HeaderText = "Sales";
            this.colTopSales.Name = "colTopSales";
            this.colTopSales.ReadOnly = true;
           
            this.dgvMonthly.AllowUserToAddRows = false;
            this.dgvMonthly.AllowUserToDeleteRows = false;
            this.dgvMonthly.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMonthly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMonthly.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMonthName,
            this.colMonthBills,
            this.colMonthSales});
            this.dgvMonthly.Location = new System.Drawing.Point(692, 386);
            this.dgvMonthly.MultiSelect = false;
            this.dgvMonthly.Name = "dgvMonthly";
            this.dgvMonthly.ReadOnly = true;
            this.dgvMonthly.RowHeadersVisible = false;
            this.dgvMonthly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMonthly.Size = new System.Drawing.Size(312, 250);
            this.dgvMonthly.TabIndex = 28;
            this.dgvMonthly.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMonthly_CellContentClick);
           
            this.colMonthName.FillWeight = 80F;
            this.colMonthName.HeaderText = "Month";
            this.colMonthName.Name = "colMonthName";
            this.colMonthName.ReadOnly = true;
            
            this.colMonthBills.FillWeight = 45F;
            this.colMonthBills.HeaderText = "Bills";
            this.colMonthBills.Name = "colMonthBills";
            this.colMonthBills.ReadOnly = true;
           
            this.colMonthSales.FillWeight = 80F;
            this.colMonthSales.HeaderText = "Sales";
            this.colMonthSales.Name = "colMonthSales";
            this.colMonthSales.ReadOnly = true;
          
            this.ClientSize = new System.Drawing.Size(1024, 660);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTotalRevenue);
            this.Controls.Add(this.lblRevenue);
            this.Controls.Add(this.lblTransactions);
            this.Controls.Add(this.lblMonth);
            this.Controls.Add(this.lblProducts);
            this.Controls.Add(this.lblCustomers);
            this.Controls.Add(this.lblLowStock);
            this.Controls.Add(this.lblOutOfStock);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnCustomers);
            this.Controls.Add(this.btnNewSale);
            this.Controls.Add(this.btnReturns);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.btnExpenses);
            this.Controls.Add(this.btnCashClosing);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnActivityLog);
            this.Controls.Add(this.btnBackup);
            this.Controls.Add(this.btnChangePassword);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblRecent);
            this.Controls.Add(this.dgvRecent);
            this.Controls.Add(this.lblTop);
            this.Controls.Add(this.dgvTop);
            this.Controls.Add(this.lblMonthly);
            this.Controls.Add(this.dgvMonthly);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Amra POS - Dashboard";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonthly)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
