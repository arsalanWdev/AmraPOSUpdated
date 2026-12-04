namespace AmraPOS
{
    partial class ActivityLogForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvLogs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogAction;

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
            this.dgvLogs = new System.Windows.Forms.DataGridView();
            this.colLogTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLogUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLogAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(760, 25);
            this.lblTitle.Text = "User Activity Log";
            this.dgvLogs.AllowUserToAddRows = false;
            this.dgvLogs.AllowUserToDeleteRows = false;
            this.dgvLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLogs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLogTime,
            this.colLogUser,
            this.colLogAction});
            this.dgvLogs.Location = new System.Drawing.Point(20, 50);
            this.dgvLogs.MultiSelect = false;
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.ReadOnly = true;
            this.dgvLogs.RowHeadersVisible = false;
            this.dgvLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLogs.Size = new System.Drawing.Size(760, 350);
            this.colLogTime.FillWeight = 90F;
            this.colLogTime.HeaderText = "Date and Time";
            this.colLogTime.Name = "colLogTime";
            this.colLogTime.ReadOnly = true;
            this.colLogUser.FillWeight = 60F;
            this.colLogUser.HeaderText = "User";
            this.colLogUser.Name = "colLogUser";
            this.colLogUser.ReadOnly = true;
            this.colLogAction.FillWeight = 220F;
            this.colLogAction.HeaderText = "Action";
            this.colLogAction.Name = "colLogAction";
            this.colLogAction.ReadOnly = true;
            this.lblCount.Location = new System.Drawing.Point(180, 415);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(600, 22);
            this.lblCount.Text = "Total Log Entries: 0";
            this.btnRefresh.Location = new System.Drawing.Point(20, 410);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 30);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.ClientSize = new System.Drawing.Size(800, 455);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvLogs);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblCount);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ActivityLogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Activity Log";
            this.Load += new System.EventHandler(this.ActivityLogForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
