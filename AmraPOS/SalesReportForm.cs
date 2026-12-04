using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class SalesReportForm : Form
    {
        private List<Sale> saleList = new List<Sale>();
        private List<SaleItem> allItemList = new List<SaleItem>();
        private List<Product> productList = new List<Product>();
        private List<Expense> expenseList = new List<Expense>();
        private List<SaleReturn> returnList = new List<SaleReturn>();

        public SalesReportForm()
        {
            InitializeComponent();
        }

        private void SalesReportForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            LoadSalesData();
        }

        private void LoadSalesData()
        {
            try
            {
                saleList = SaleData.LoadSales();
                allItemList = SaleData.LoadSaleItems();
                productList = ProductData.LoadProducts();
                expenseList = ExpenseData.LoadExpenses();
                returnList = SaleReturnData.LoadReturns();

                SortByDateNewestFirst(saleList);
                ShowReport(saleList, new DateTime(2000, 1, 1), DateTime.Today);
                dgvItems.Rows.Clear();
                lblHint.Text = "Click on a bill row to see its items below";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sales data could not be loaded: " + ex.Message);
            }
        }

        private void SortByDateNewestFirst(List<Sale> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - 1 - i; j++)
                {
                    if (list[j].SaleDate < list[j + 1].SaleDate)
                    {
                        Sale temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        private void ShowReport(List<Sale> list, DateTime fromDate, DateTime toDate)
        {
            dgvSales.Rows.Clear();
            double totalSales = 0;

            for (int i = 0; i < list.Count; i++)
            {
                Sale sale = list[i];
                totalSales = totalSales + sale.TotalAmount;

                dgvSales.Rows.Add(sale.SaleId.ToString(), sale.CustomerName,
                    sale.SaleDate.ToString("dd-MM-yyyy HH:mm"), sale.PaymentMethod,
                    sale.TotalAmount.ToString("0.00"));
            }

            double refundTotal = GetRefundTotal(fromDate, toDate);
            double expenseTotal = GetExpenseTotal(fromDate, toDate);
            double grossProfit = GetGrossProfit(list);
            double netProfit = grossProfit - expenseTotal - refundTotal;

            lblSummary.Text = "Bills: " + list.Count + "     Total Sales: Rs " + totalSales.ToString("0.00");
            lblRefunds.Text = "Total Refunds: Rs " + refundTotal.ToString("0.00");
            lblExpenses.Text = "Total Expenses: Rs " + expenseTotal.ToString("0.00");
            lblGrossProfit.Text = "Gross Profit (selling price - purchase price): Rs " + grossProfit.ToString("0.00");
            lblNetProfit.Text = "Net Profit (gross - expenses - refunds): Rs " + netProfit.ToString("0.00");
        }

        private double GetGrossProfit(List<Sale> list)
        {
            double grossProfit = 0;

            for (int i = 0; i < allItemList.Count; i++)
            {
                if (IsSaleInList(allItemList[i].SaleId, list))
                {
                    int productIndex = FindProductIndex(allItemList[i].ProductId);

                    if (productIndex != -1)
                    {
                        double difference = allItemList[i].Price - productList[productIndex].PurchasePrice;
                        grossProfit = grossProfit + (difference * allItemList[i].Quantity);
                    }
                }
            }

            return grossProfit;
        }

        private bool IsSaleInList(int saleId, List<Sale> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].SaleId == saleId)
                {
                    return true;
                }
            }

            return false;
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

        private double GetRefundTotal(DateTime fromDate, DateTime toDate)
        {
            double refundTotal = 0;

            for (int i = 0; i < returnList.Count; i++)
            {
                if (returnList[i].ReturnDate.Date >= fromDate && returnList[i].ReturnDate.Date <= toDate)
                {
                    refundTotal = refundTotal + returnList[i].RefundAmount;
                }
            }

            return refundTotal;
        }

        private double GetExpenseTotal(DateTime fromDate, DateTime toDate)
        {
            double expenseTotal = 0;

            for (int i = 0; i < expenseList.Count; i++)
            {
                if (expenseList[i].ExpenseDate.Date >= fromDate && expenseList[i].ExpenseDate.Date <= toDate)
                {
                    expenseTotal = expenseTotal + expenseList[i].Amount;
                }
            }

            return expenseTotal;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("From date must be less than or equal to To date");
                return;
            }

            List<Sale> filteredList = new List<Sale>();

            for (int i = 0; i < saleList.Count; i++)
            {
                if (saleList[i].SaleDate.Date >= fromDate && saleList[i].SaleDate.Date <= toDate)
                {
                    filteredList.Add(saleList[i]);
                }
            }

            ShowReport(filteredList, fromDate, toDate);
            dgvItems.Rows.Clear();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            ShowReport(saleList, new DateTime(2000, 1, 1), DateTime.Today);
            dgvItems.Rows.Clear();
        }

        private void dgvSales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSales.CurrentRow == null)
            {
                return;
            }

            int saleId = Convert.ToInt32(dgvSales.CurrentRow.Cells[0].Value);
            dgvItems.Rows.Clear();

            for (int i = 0; i < allItemList.Count; i++)
            {
                if (allItemList[i].SaleId == saleId)
                {
                    SaleItem item = allItemList[i];
                    dgvItems.Rows.Add(item.ProductName, item.Price.ToString("0.00"),
                        item.Quantity.ToString(), item.Total.ToString("0.00"));
                }
            }

            lblHint.Text = "Items of Bill No " + saleId + " are shown below";
        }
    }
}
