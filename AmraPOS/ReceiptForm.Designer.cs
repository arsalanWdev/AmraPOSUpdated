namespace AmraPOS
{
    partial class ReceiptForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtReceipt;
        private System.Windows.Forms.Button btnPrint58;
        private System.Windows.Forms.Button btnPrint80;
        private System.Windows.Forms.Button btnSaveReceipt;
        private System.Windows.Forms.Button btnClose;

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
            this.txtReceipt = new System.Windows.Forms.TextBox();
            this.btnPrint58 = new System.Windows.Forms.Button();
            this.btnPrint80 = new System.Windows.Forms.Button();
            this.btnSaveReceipt = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(520, 25);
            this.lblTitle.Text = "Sale Receipt";
            this.txtReceipt.Font = new System.Drawing.Font("Courier New", 9F);
            this.txtReceipt.Location = new System.Drawing.Point(20, 48);
            this.txtReceipt.Multiline = true;
            this.txtReceipt.Name = "txtReceipt";
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceipt.Size = new System.Drawing.Size(520, 380);
            this.txtReceipt.WordWrap = false;
            this.btnPrint58.Location = new System.Drawing.Point(20, 440);
            this.btnPrint58.Name = "btnPrint58";
            this.btnPrint58.Size = new System.Drawing.Size(160, 35);
            this.btnPrint58.Text = "Print (58mm)";
            this.btnPrint58.UseVisualStyleBackColor = true;
            this.btnPrint58.Click += new System.EventHandler(this.btnPrint58_Click);
            this.btnPrint80.Location = new System.Drawing.Point(190, 440);
            this.btnPrint80.Name = "btnPrint80";
            this.btnPrint80.Size = new System.Drawing.Size(160, 35);
            this.btnPrint80.Text = "Print (80mm)";
            this.btnPrint80.UseVisualStyleBackColor = true;
            this.btnPrint80.Click += new System.EventHandler(this.btnPrint80_Click);
            this.btnSaveReceipt.Location = new System.Drawing.Point(360, 440);
            this.btnSaveReceipt.Name = "btnSaveReceipt";
            this.btnSaveReceipt.Size = new System.Drawing.Size(180, 35);
            this.btnSaveReceipt.Text = "Save Receipt as File";
            this.btnSaveReceipt.UseVisualStyleBackColor = true;
            this.btnSaveReceipt.Click += new System.EventHandler(this.btnSaveReceipt_Click);
            this.btnClose.Location = new System.Drawing.Point(20, 487);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(160, 35);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.lblStatus.Location = new System.Drawing.Point(20, 530);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(520, 40);
            this.ClientSize = new System.Drawing.Size(560, 580);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtReceipt);
            this.Controls.Add(this.btnPrint58);
            this.Controls.Add(this.btnPrint80);
            this.Controls.Add(this.btnSaveReceipt);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ReceiptForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Receipt";
            this.ResumeLayout(false);
        }
    }
}
