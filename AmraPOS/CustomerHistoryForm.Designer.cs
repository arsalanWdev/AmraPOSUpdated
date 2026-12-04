namespace AmraPOS
{
    partial class CustomerHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistBill;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistTotal;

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
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.colHistBill = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSummary = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(760, 25);
            this.lblTitle.Text = "Purchase History";
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHistBill,
            this.colHistDate,
            this.colHistItems,
            this.colHistPayment,
            this.colHistTotal});
            this.dgvHistory.Location = new System.Drawing.Point(20, 50);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new System.Drawing.Size(760, 290);
            this.colHistBill.FillWeight = 50F;
            this.colHistBill.HeaderText = "Bill No";
            this.colHistBill.Name = "colHistBill";
            this.colHistBill.ReadOnly = true;
            this.colHistDate.FillWeight = 95F;
            this.colHistDate.HeaderText = "Date";
            this.colHistDate.Name = "colHistDate";
            this.colHistDate.ReadOnly = true;
            this.colHistItems.FillWeight = 50F;
            this.colHistItems.HeaderText = "Items";
            this.colHistItems.Name = "colHistItems";
            this.colHistItems.ReadOnly = true;
            this.colHistPayment.FillWeight = 90F;
            this.colHistPayment.HeaderText = "Payment";
            this.colHistPayment.Name = "colHistPayment";
            this.colHistPayment.ReadOnly = true;
            this.colHistTotal.FillWeight = 70F;
            this.colHistTotal.HeaderText = "Total";
            this.colHistTotal.Name = "colHistTotal";
            this.colHistTotal.ReadOnly = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Location = new System.Drawing.Point(20, 355);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(760, 25);
            this.lblSummary.Text = "Total Bills: 0     Total Spent: Rs 0.00";
            this.btnClose.Location = new System.Drawing.Point(660, 395);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 30);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.ClientSize = new System.Drawing.Size(800, 440);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "CustomerHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Purchase History";
            this.ResumeLayout(false);
        }
    }
}
