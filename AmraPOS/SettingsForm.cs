using System;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class SettingsForm : Form
    {
        private User currentUser = null;

        public SettingsForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            try
            {
                ShopSettings settings = SettingsData.LoadSettings();
                txtShopName.Text = settings.ShopName;
                txtAddress.Text = settings.Address;
                txtPhone.Text = settings.Phone;
                txtCurrency.Text = settings.Currency;
                txtFooter.Text = settings.ReceiptFooter;
                lblStatus.Text = "Settings loaded";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading settings: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtShopName.Text.Trim() == "")
                {
                    MessageBox.Show("Shop name is required");
                    return;
                }

                if (txtCurrency.Text.Trim() == "")
                {
                    MessageBox.Show("Currency is required, for example PKR");
                    return;
                }

                ShopSettings settings = new ShopSettings();
                settings.ShopName = txtShopName.Text.Trim();
                settings.Address = txtAddress.Text.Trim();
                settings.Phone = txtPhone.Text.Trim(); 
                settings.Currency = txtCurrency.Text.Trim();
                settings.ReceiptFooter = txtFooter.Text.Trim();

                SettingsData.SaveSettings(settings);

                string userName = "";

                if (currentUser != null)
                {
                    userName = currentUser.UserName;
                }

                ActivityData.Log(userName, "Shop settings updated");
                lblStatus.Text = "Settings saved successfully";
                MessageBox.Show("Shop settings saved successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving settings: " + ex.Message);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadSettings();
        }
    }
}
