namespace AmraPOS
{
    partial class CashClosingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblOpening;
        private System.Windows.Forms.Label lblActual;
        private System.Windows.Forms.Label lblCashSales;
        private System.Windows.Forms.Label lblRefunds;
        private System.Windows.Forms.Label lblExpected;
        private System.Windows.Forms.TextBox txtOpeningCash;
        private System.Windows.Forms.TextBox txtActualCash;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dgvClosings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseOpening;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseRefunds;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseExpected;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseActual;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCloseDiff;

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
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblOpening = new System.Windows.Forms.Label();
            this.txtOpeningCash = new System.Windows.Forms.TextBox();
            this.lblActual = new System.Windows.Forms.Label();
            this.txtActualCash = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblCashSales = new System.Windows.Forms.Label();
            this.lblRefunds = new System.Windows.Forms.Label();
            this.lblExpected = new System.Windows.Forms.Label();
            this.dgvClosings = new System.Windows.Forms.DataGridView();
            this.colCloseId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCloseDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCloseUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCloseOpening = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCloseSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCloseRefunds = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCloseExpected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCloseActual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCloseDiff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClosings)).BeginInit();
            this.SuspendLayout();
            this.lblInfo.Location = new System.Drawing.Point(20, 15);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(760, 35);
            this.lblInfo.Text = "Enter the opening cash of the drawer, press Calculate to see the expected closing cash, then enter the actual cash counted.";
            this.lblOpening.Location = new System.Drawing.Point(20, 60);
            this.lblOpening.Name = "lblOpening";
            this.lblOpening.Size = new System.Drawing.Size(120, 22);
            this.lblOpening.Text = "Opening Cash:";
            this.txtOpeningCash.Location = new System.Drawing.Point(145, 56);
            this.txtOpeningCash.Name = "txtOpeningCash";
            this.txtOpeningCash.Size = new System.Drawing.Size(120, 25);
            this.btnCalculate.Location = new System.Drawing.Point(285, 54);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(120, 30);
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            this.lblCashSales.Location = new System.Drawing.Point(20, 100);
            this.lblCashSales.Name = "lblCashSales";
            this.lblCashSales.Size = new System.Drawing.Size(400, 22);
            this.lblCashSales.Text = "Cash Sales Today: Rs 0.00";
            this.lblRefunds.Location = new System.Drawing.Point(20, 125);
            this.lblRefunds.Name = "lblRefunds";
            this.lblRefunds.Size = new System.Drawing.Size(400, 22);
            this.lblRefunds.Text = "Cash Refunds Today: Rs 0.00";
            this.lblExpected.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblExpected.Location = new System.Drawing.Point(20, 150);
            this.lblExpected.Name = "lblExpected";
            this.lblExpected.Size = new System.Drawing.Size(400, 22);
            this.lblExpected.Text = "Expected Closing Cash: Rs 0.00";
            this.lblActual.Location = new System.Drawing.Point(20, 190);
            this.lblActual.Name = "lblActual";
            this.lblActual.Size = new System.Drawing.Size(120, 22);
            this.lblActual.Text = "Actual Cash:";
            this.txtActualCash.Location = new System.Drawing.Point(145, 186);
            this.txtActualCash.Name = "txtActualCash";
            this.txtActualCash.Size = new System.Drawing.Size(120, 25);
            this.btnSave.Location = new System.Drawing.Point(285, 184);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 30);
            this.btnSave.Text = "Save Closing";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.dgvClosings.AllowUserToAddRows = false;
            this.dgvClosings.AllowUserToDeleteRows = false;
            this.dgvClosings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClosings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClosings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCloseId,
            this.colCloseDate,
            this.colCloseUser,
            this.colCloseOpening,
            this.colCloseSales,
            this.colCloseRefunds,
            this.colCloseExpected,
            this.colCloseActual,
            this.colCloseDiff});
            this.dgvClosings.Location = new System.Drawing.Point(20, 235);
            this.dgvClosings.MultiSelect = false;
            this.dgvClosings.Name = "dgvClosings";
            this.dgvClosings.ReadOnly = true;
            this.dgvClosings.RowHeadersVisible = false;
            this.dgvClosings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClosings.Size = new System.Drawing.Size(760, 200);
            this.colCloseId.FillWeight = 35F;
            this.colCloseId.HeaderText = "ID";
            this.colCloseId.Name = "colCloseId";
            this.colCloseId.ReadOnly = true;
            this.colCloseDate.FillWeight = 85F;
            this.colCloseDate.HeaderText = "Date";
            this.colCloseDate.Name = "colCloseDate";
            this.colCloseDate.ReadOnly = true;
            this.colCloseUser.FillWeight = 65F;
            this.colCloseUser.HeaderText = "User";
            this.colCloseUser.Name = "colCloseUser";
            this.colCloseUser.ReadOnly = true;
            this.colCloseOpening.FillWeight = 60F;
            this.colCloseOpening.HeaderText = "Opening";
            this.colCloseOpening.Name = "colCloseOpening";
            this.colCloseOpening.ReadOnly = true;
            this.colCloseSales.FillWeight = 55F;
            this.colCloseSales.HeaderText = "Sales";
            this.colCloseSales.Name = "colCloseSales";
            this.colCloseSales.ReadOnly = true;
            this.colCloseRefunds.FillWeight = 55F;
            this.colCloseRefunds.HeaderText = "Refunds";
            this.colCloseRefunds.Name = "colCloseRefunds";
            this.colCloseRefunds.ReadOnly = true;
            this.colCloseExpected.FillWeight = 60F;
            this.colCloseExpected.HeaderText = "Expected";
            this.colCloseExpected.Name = "colCloseExpected";
            this.colCloseExpected.ReadOnly = true;
            this.colCloseActual.FillWeight = 55F;
            this.colCloseActual.HeaderText = "Actual";
            this.colCloseActual.Name = "colCloseActual";
            this.colCloseActual.ReadOnly = true;
            this.colCloseDiff.FillWeight = 60F;
            this.colCloseDiff.HeaderText = "Difference";
            this.colCloseDiff.Name = "colCloseDiff";
            this.colCloseDiff.ReadOnly = true;
            this.ClientSize = new System.Drawing.Size(800, 455);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblOpening);
            this.Controls.Add(this.txtOpeningCash);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.lblCashSales);
            this.Controls.Add(this.lblRefunds);
            this.Controls.Add(this.lblExpected);
            this.Controls.Add(this.lblActual);
            this.Controls.Add(this.txtActualCash);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgvClosings);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "CashClosingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daily Cash Closing";
            this.Load += new System.EventHandler(this.CashClosingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClosings)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
