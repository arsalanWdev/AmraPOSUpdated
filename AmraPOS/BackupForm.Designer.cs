namespace AmraPOS
{
    partial class BackupForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblFileInfo;
        private System.Windows.Forms.ListBox lstBackups;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnRefresh;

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
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblFileInfo = new System.Windows.Forms.Label();
            this.lstBackups = new System.Windows.Forms.ListBox();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Backup and Restore";
            this.lblInfo.Location = new System.Drawing.Point(20, 48);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(600, 50);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "The Backup button copies the CSV files of the Data folder into the Backup folder.\nThe Restore button brings an old backup back into the Data folder.";
            this.btnBackup.Location = new System.Drawing.Point(20, 110);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(170, 35);
            this.btnBackup.TabIndex = 2;
            this.btnBackup.Text = "Create Backup";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            this.btnRestore.Location = new System.Drawing.Point(200, 110);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(170, 35);
            this.btnRestore.TabIndex = 3;
            this.btnRestore.Text = "Restore Selected";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            this.btnRefresh.Location = new System.Drawing.Point(380, 110);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 35);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh List";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.lstBackups.FormattingEnabled = true;
            this.lstBackups.ItemHeight = 15;
            this.lstBackups.Location = new System.Drawing.Point(20, 160);
            this.lstBackups.Name = "lstBackups";
            this.lstBackups.Size = new System.Drawing.Size(600, 214);
            this.lstBackups.TabIndex = 5;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.lblStatus.Location = new System.Drawing.Point(20, 390);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(600, 45);
            this.lblStatus.TabIndex = 6;
            this.lblFileInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblFileInfo.Location = new System.Drawing.Point(20, 440);
            this.lblFileInfo.Name = "lblFileInfo";
            this.lblFileInfo.Size = new System.Drawing.Size(600, 45);
            this.lblFileInfo.TabIndex = 7;
            this.lblFileInfo.Text = "Backup files: users, products, customers, sales, saleitems, returns, expenses, cashclosing, settings, activitylog (all CSV)";
            this.ClientSize = new System.Drawing.Size(640, 500);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnBackup);
            this.Controls.Add(this.btnRestore);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lstBackups);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblFileInfo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "BackupForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Backup and Restore";
            this.Load += new System.EventHandler(this.BackupForm_Load);
            this.ResumeLayout(false);
        }
    }
}
