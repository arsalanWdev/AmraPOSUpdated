using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class BackupForm : Form
    {
        private string dataFolder = Application.StartupPath + "\\Data";
        private string backupFolder = Application.StartupPath + "\\Backup";
        private User currentUser = null;

        public BackupForm()
        {
            InitializeComponent();
        }

        private void BackupForm_Load(object sender, EventArgs e)
        {
            LoadBackupList();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        private List<string> GetFileList()
        {
            List<string> fileList = new List<string>();
            fileList.Add("users.csv");
            fileList.Add("products.csv");
            fileList.Add("customers.csv");
            fileList.Add("sales.csv");
            fileList.Add("saleitems.csv");
            fileList.Add("returns.csv");
            fileList.Add("expenses.csv");
            fileList.Add("cashclosing.csv");
            fileList.Add("settings.csv");
            fileList.Add("activitylog.csv");
            return fileList;
        }

        private void LoadBackupList()
        {
            lstBackups.Items.Clear();

            if (Directory.Exists(backupFolder) == false)
            {
                lblStatus.Text = "No backup has been created yet";
                return;
            }

            string[] folderList = Directory.GetDirectories(backupFolder);

            for (int i = 0; i < folderList.Length; i++)
            {
                string folderName = folderList[i].Substring(backupFolder.Length + 1);
                lstBackups.Items.Add(folderName);
            }

            lblStatus.Text = "Total backups: " + lstBackups.Items.Count;
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                if (Directory.Exists(dataFolder) == false)
                {
                    MessageBox.Show("Data folder was not found. Please create some data first");
                    return;
                }

                if (Directory.Exists(backupFolder) == false)
                {
                    Directory.CreateDirectory(backupFolder);
                }

                string newBackupFolder = backupFolder + "\\backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                Directory.CreateDirectory(newBackupFolder);

                List<string> fileList = GetFileList();
                int copiedCount = 0;

                for (int i = 0; i < fileList.Count; i++)
                {
                    string sourcePath = dataFolder + "\\" + fileList[i];

                    if (File.Exists(sourcePath))
                    {
                        string targetPath = newBackupFolder + "\\" + fileList[i];
                        File.Copy(sourcePath, targetPath, true);
                        copiedCount = copiedCount + 1;
                    }
                }

                LoadBackupList();
                lblStatus.Text = copiedCount + " files backed up: " + newBackupFolder;
                ActivityData.Log(GetUserName(), "Backup created with " + copiedCount + " files");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Backup could not be created: " + ex.Message);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstBackups.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a backup from the list first");
                    return;
                }

                string selectedFolder = backupFolder + "\\" + lstBackups.SelectedItem.ToString();

                DialogResult answer = MessageBox.Show("Restoring will replace the current data. Do you want to continue?",
                    "Confirm Restore", MessageBoxButtons.OKCancel);

                if (answer != DialogResult.OK)
                {
                    return;
                }

                if (Directory.Exists(dataFolder) == false)
                {
                    Directory.CreateDirectory(dataFolder);
                }

                List<string> fileList = GetFileList();
                int restoredCount = 0;

                for (int i = 0; i < fileList.Count; i++)
                {
                    string sourcePath = selectedFolder + "\\" + fileList[i];

                    if (File.Exists(sourcePath))
                    {
                        string targetPath = dataFolder + "\\" + fileList[i];
                        File.Copy(sourcePath, targetPath, true);
                        restoredCount = restoredCount + 1;
                    }
                }

                lblStatus.Text = restoredCount + " files restored";
                ActivityData.Log(GetUserName(), "Backup restored from " + selectedFolder);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restore failed: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBackupList();
        }

        private string GetUserName()
        {
            if (currentUser == null)
            {
                return "Unknown";
            }

            return currentUser.UserName;
        }
    }
}
