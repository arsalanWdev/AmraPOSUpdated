using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class CustomerHistoryForm : Form
    {
        private List<Sale> saleList = new List<Sale>();
        private List<SaleItem> allItemList = new List<SaleItem>();
        private int customerId = 0;
        private string customerName = "";

        public CustomerHistoryForm()
        {
            InitializeComponent();
        }

        public void SetCustomer(int selectedCustomerId, string selectedCustomerName)
        {
            customerId = selectedCustomerId;
            customerName = selectedCustomerName;
            lblTitle.Text = "Purchase History of " + selectedCustomerName;
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                saleList = SaleData.LoadSales();
                allItemList = SaleData.LoadSaleItems();
                dgvHistory.Rows.Clear();

                double totalSpent = 0;
                int billCount = 0;

                for (int i = 0; i < saleList.Count; i++)
                {
                    if (saleList[i].CustomerId == customerId)
                    {
                        int itemCount = CountItems(saleList[i].SaleId);
                        totalSpent = totalSpent + saleList[i].TotalAmount;
                        billCount = billCount + 1;

                        dgvHistory.Rows.Add(saleList[i].SaleId.ToString(),
                            saleList[i].SaleDate.ToString("dd-MM-yyyy HH:mm"),
                            itemCount.ToString(), saleList[i].PaymentMethod,
                            saleList[i].TotalAmount.ToString("0.00"));
                    }
                }

                lblSummary.Text = "Total Bills: " + billCount + "     Total Spent: Rs "
                    + totalSpent.ToString("0.00");

                if (billCount == 0)
                {
                    lblSummary.Text = "This customer has no bills yet";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading purchase history: " + ex.Message);
            }
        }

        private int CountItems(int saleId)
        {
            int itemCount = 0;

            for (int i = 0; i < allItemList.Count; i++)
            {
                if (allItemList[i].SaleId == saleId)
                {
                    itemCount = itemCount + 1;
                }
            }

            return itemCount;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
