namespace AmraPOS
{
    partial class ReturnsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSaleId;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblReturnQty;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblRefundTotal;
        private System.Windows.Forms.TextBox txtSaleId;
        private System.Windows.Forms.TextBox txtReturnQty;
        private System.Windows.Forms.ComboBox cboReason;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.DataGridView dgvSaleItems;
        private System.Windows.Forms.DataGridView dgvReturns;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRetId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRetBill;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRetProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRetQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRetRefund;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRetReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRetDate;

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
            this.lblSaleId = new System.Windows.Forms.Label();
            this.txtSaleId = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.dgvSaleItems = new System.Windows.Forms.DataGridView();
            this.colItemProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblReturnQty = new System.Windows.Forms.Label();
            this.txtReturnQty = new System.Windows.Forms.TextBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.cboReason = new System.Windows.Forms.ComboBox();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.dgvReturns = new System.Windows.Forms.DataGridView();
            this.colRetId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRetBill = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRetProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRetQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRetRefund = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRetReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRetDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRefundTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturns)).BeginInit();
            this.SuspendLayout();
            this.lblSaleId.Location = new System.Drawing.Point(20, 23);
            this.lblSaleId.Name = "lblSaleId";
            this.lblSaleId.Size = new System.Drawing.Size(80, 22);
            this.lblSaleId.Text = "Bill No:";
            this.txtSaleId.Location = new System.Drawing.Point(105, 19);
            this.txtSaleId.Name = "txtSaleId";
            this.txtSaleId.Size = new System.Drawing.Size(90, 25);
            this.btnFind.Location = new System.Drawing.Point(210, 17);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(120, 30);
            this.btnFind.Text = "Find Bill";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            this.lblCustomer.Location = new System.Drawing.Point(20, 60);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(855, 22);
            this.lblCustomer.Text = "Enter a bill number to search";
            this.dgvSaleItems.AllowUserToAddRows = false;
            this.dgvSaleItems.AllowUserToDeleteRows = false;
            this.dgvSaleItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSaleItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSaleItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemProduct,
            this.colItemPrice,
            this.colItemQty});
            this.dgvSaleItems.Location = new System.Drawing.Point(20, 88);
            this.dgvSaleItems.MultiSelect = false;
            this.dgvSaleItems.Name = "dgvSaleItems";
            this.dgvSaleItems.ReadOnly = true;
            this.dgvSaleItems.RowHeadersVisible = false;
            this.dgvSaleItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSaleItems.Size = new System.Drawing.Size(855, 150);
            this.colItemProduct.FillWeight = 160F;
            this.colItemProduct.HeaderText = "Product";
            this.colItemProduct.Name = "colItemProduct";
            this.colItemProduct.ReadOnly = true;
            this.colItemPrice.FillWeight = 70F;
            this.colItemPrice.HeaderText = "Price";
            this.colItemPrice.Name = "colItemPrice";
            this.colItemPrice.ReadOnly = true;
            this.colItemQty.FillWeight = 60F;
            this.colItemQty.HeaderText = "Sold Qty";
            this.colItemQty.Name = "colItemQty";
            this.colItemQty.ReadOnly = true;
            this.lblReturnQty.Location = new System.Drawing.Point(20, 255);
            this.lblReturnQty.Name = "lblReturnQty";
            this.lblReturnQty.Size = new System.Drawing.Size(105, 22);
            this.lblReturnQty.Text = "Return Qty:";
            this.txtReturnQty.Location = new System.Drawing.Point(130, 251);
            this.txtReturnQty.Name = "txtReturnQty";
            this.txtReturnQty.Size = new System.Drawing.Size(70, 25);
            this.lblReason.Location = new System.Drawing.Point(220, 255);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(60, 22);
            this.lblReason.Text = "Reason:";
            this.cboReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReason.Items.AddRange(new object[] {
            "Damaged",
            "Wrong Item",
            "Customer Changed Mind",
            "Expired",
            "Other"});
            this.cboReason.Location = new System.Drawing.Point(285, 251);
            this.cboReason.Name = "cboReason";
            this.cboReason.Size = new System.Drawing.Size(200, 25);
            this.btnReturn.Location = new System.Drawing.Point(505, 249);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(160, 32);
            this.btnReturn.Text = "Return and Refund";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.lblMessage.Location = new System.Drawing.Point(20, 292);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(855, 22);
            this.dgvReturns.AllowUserToAddRows = false;
            this.dgvReturns.AllowUserToDeleteRows = false;
            this.dgvReturns.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReturns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReturns.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRetId,
            this.colRetBill,
            this.colRetProduct,
            this.colRetQty,
            this.colRetRefund,
            this.colRetReason,
            this.colRetDate});
            this.dgvReturns.Location = new System.Drawing.Point(20, 320);
            this.dgvReturns.MultiSelect = false;
            this.dgvReturns.Name = "dgvReturns";
            this.dgvReturns.ReadOnly = true;
            this.dgvReturns.RowHeadersVisible = false;
            this.dgvReturns.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReturns.Size = new System.Drawing.Size(855, 170);
            this.colRetId.FillWeight = 40F;
            this.colRetId.HeaderText = "ID";
            this.colRetId.Name = "colRetId";
            this.colRetId.ReadOnly = true;
            this.colRetBill.FillWeight = 45F;
            this.colRetBill.HeaderText = "Bill No";
            this.colRetBill.Name = "colRetBill";
            this.colRetBill.ReadOnly = true;
            this.colRetProduct.FillWeight = 110F;
            this.colRetProduct.HeaderText = "Product";
            this.colRetProduct.Name = "colRetProduct";
            this.colRetProduct.ReadOnly = true;
            this.colRetQty.FillWeight = 45F;
            this.colRetQty.HeaderText = "Qty";
            this.colRetQty.Name = "colRetQty";
            this.colRetQty.ReadOnly = true;
            this.colRetRefund.FillWeight = 70F;
            this.colRetRefund.HeaderText = "Refund";
            this.colRetRefund.Name = "colRetRefund";
            this.colRetRefund.ReadOnly = true;
            this.colRetReason.FillWeight = 110F;
            this.colRetReason.HeaderText = "Reason";
            this.colRetReason.Name = "colRetReason";
            this.colRetReason.ReadOnly = true;
            this.colRetDate.FillWeight = 90F;
            this.colRetDate.HeaderText = "Date";
            this.colRetDate.Name = "colRetDate";
            this.colRetDate.ReadOnly = true;
            this.lblRefundTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRefundTotal.Location = new System.Drawing.Point(20, 500);
            this.lblRefundTotal.Name = "lblRefundTotal";
            this.lblRefundTotal.Size = new System.Drawing.Size(855, 25);
            this.lblRefundTotal.Text = "Total Refunds: Rs 0.00";
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.lblSaleId);
            this.Controls.Add(this.txtSaleId);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.dgvSaleItems);
            this.Controls.Add(this.lblReturnQty);
            this.Controls.Add(this.txtReturnQty);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.cboReason);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.dgvReturns);
            this.Controls.Add(this.lblRefundTotal);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ReturnsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sales Returns and Refunds";
            this.Load += new System.EventHandler(this.ReturnsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturns)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
