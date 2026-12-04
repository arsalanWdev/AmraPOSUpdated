using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class ReturnsForm : Form
    {
        private List<Sale> saleList = new List<Sale>();
        private List<SaleItem> allItemList = new List<SaleItem>();
        private List<SaleReturn> returnList = new List<SaleReturn>();
        private List<Product> productList = new List<Product>();
        private Sale currentSale = null;
        private User currentUser = null;

        public ReturnsForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        private void ReturnsForm_Load(object sender, EventArgs e)
        {
            if (cboReason.Items.Count > 0)
            {
                cboReason.SelectedIndex = 0;
            }

            saleList = SaleData.LoadSales();
            allItemList = SaleData.LoadSaleItems();
            returnList = SaleReturnData.LoadReturns();
            productList = ProductData.LoadProducts();
            ShowReturns();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                int saleId = 0;

                if (int.TryParse(txtSaleId.Text.Trim(), out saleId) == false)
                {
                    MessageBox.Show("Please enter a valid bill number");
                    return;
                }

                currentSale = null;
                dgvSaleItems.Rows.Clear();

                for (int i = 0; i < saleList.Count; i++)
                {
                    if (saleList[i].SaleId == saleId)
                    {
                        currentSale = saleList[i];
                    }
                }

                if (currentSale == null)
                {
                    lblCustomer.Text = "Bill not found";
                    return;
                }

                lblCustomer.Text = "Customer: " + currentSale.CustomerName + "    Date: "
                    + currentSale.SaleDate.ToString("dd-MM-yyyy HH:mm") + "    Total: Rs "
                    + currentSale.TotalAmount.ToString("0.00");

                for (int i = 0; i < allItemList.Count; i++)
                {
                    if (allItemList[i].SaleId == saleId)
                    {
                        dgvSaleItems.Rows.Add(allItemList[i].ProductName,
                            allItemList[i].Price.ToString("0.00"), allItemList[i].Quantity.ToString());
                    }
                }

                lblMessage.Text = "Select an item, enter the return quantity and press Return Item";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while searching bill: " + ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentSale == null)
                {
                    MessageBox.Show("Please find a bill first");
                    return;
                }

                if (dgvSaleItems.CurrentRow == null)
                {
                    MessageBox.Show("Please select an item from the bill");
                    return;
                }

                int quantity = 0;

                if (int.TryParse(txtReturnQty.Text.Trim(), out quantity) == false)
                {
                    MessageBox.Show("Please enter a valid return quantity");
                    return;
                }

                if (quantity <= 0)
                {
                    MessageBox.Show("Return quantity must be 1 or more");
                    return;
                }

                int rowIndex = dgvSaleItems.CurrentRow.Index;
                List<SaleItem> billItems = GetBillItems(currentSale.SaleId);

                if (rowIndex < 0 || rowIndex >= billItems.Count)
                {
                    MessageBox.Show("Item not found in this bill");
                    return;
                }

                SaleItem item = billItems[rowIndex];
                int alreadyReturned = GetReturnedQuantity(currentSale.SaleId, item.ProductId);
                int allowedQuantity = item.Quantity - alreadyReturned;

                if (allowedQuantity <= 0)
                {
                    MessageBox.Show("This item has already been returned");
                    return;
                }

                if (quantity > allowedQuantity)
                {
                    MessageBox.Show("You can return at most " + allowedQuantity + " item(s)");
                    return;
                }

                double refundAmount = item.Price * quantity;
                int newId = SaleReturnData.GetNextId(returnList);

                SaleReturn saleReturn = new SaleReturn(newId, currentSale.SaleId,
                    currentSale.CustomerName, DateTime.Now, item.ProductId, item.ProductName,
                    quantity, item.Price, refundAmount, cboReason.SelectedItem.ToString(), GetUserName());

                returnList.Add(saleReturn);
                SaleReturnData.SaveReturns(returnList);

                int productIndex = FindProductIndex(item.ProductId);

                if (productIndex != -1)
                {
                    productList[productIndex].Stock = productList[productIndex].Stock + quantity;
                    ProductData.SaveProducts(productList);
                }

                ActivityData.Log(GetUserName(), "Return of " + item.ProductName + " quantity " + quantity);
                ShowReturns();
                btnFind_Click(sender, e);
                txtReturnQty.Text = "";
                lblMessage.Text = "Refund of Rs " + refundAmount.ToString("0.00") + " processed and stock restored";
                MessageBox.Show("Item returned successfully. Refund: Rs " + refundAmount.ToString("0.00"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while processing return: " + ex.Message);
            }
        }

        private List<SaleItem> GetBillItems(int saleId)
        {
            List<SaleItem> billItems = new List<SaleItem>();

            for (int i = 0; i < allItemList.Count; i++)
            {
                if (allItemList[i].SaleId == saleId)
                {
                    billItems.Add(allItemList[i]);
                }
            }

            return billItems;
        }

        private int GetReturnedQuantity(int saleId, int productId)
        {
            int totalReturned = 0;

            for (int i = 0; i < returnList.Count; i++)
            {
                if (returnList[i].SaleId == saleId && returnList[i].ProductId == productId)
                {
                    totalReturned = totalReturned + returnList[i].Quantity;
                }
            }

            return totalReturned;
        }

        private int FindProductIndex(int productId)
        {
            for (int i = 0; i < productList.Count; i++)
            {
                if (productList[i].ProductId == productId)
                {
                    return i;
                }
            }

            return -1;
        }

        private void ShowReturns()
        {
            dgvReturns.Rows.Clear();
            double totalRefund = 0;

            for (int i = 0; i < returnList.Count; i++)
            {
                SaleReturn saleReturn = returnList[i];
                totalRefund = totalRefund + saleReturn.RefundAmount;

                dgvReturns.Rows.Add(saleReturn.ReturnId.ToString(), saleReturn.SaleId.ToString(),
                    saleReturn.ProductName, saleReturn.Quantity.ToString(),
                    saleReturn.RefundAmount.ToString("0.00"), saleReturn.Reason,
                    saleReturn.ReturnDate.ToString("dd-MM-yyyy HH:mm"));
            }

            lblRefundTotal.Text = "Total Refunds: Rs " + totalRefund.ToString("0.00");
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
