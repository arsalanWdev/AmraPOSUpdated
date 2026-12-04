using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class ActivityLogForm : Form
    {
        private List<ActivityLog> logList = new List<ActivityLog>();

        public ActivityLogForm()
        {
            InitializeComponent();
        }

        private void ActivityLogForm_Load(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void LoadLogs()
        {
            try
            {
                logList = ActivityData.LoadLogs();
                dgvLogs.Rows.Clear();

                for (int i = logList.Count - 1; i >= 0; i--)
                {
                    dgvLogs.Rows.Add(logList[i].LogTime.ToString("dd-MM-yyyy HH:mm:ss"),
                        logList[i].UserName, logList[i].Action);
                }

                lblCount.Text = "Total Log Entries: " + logList.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading activity log: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLogs();
        }
    }
}
