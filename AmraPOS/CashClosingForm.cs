using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class CashClosingForm : Form
    {
        private List<Sale> saleList = new List<Sale>();
        private List<SaleReturn> returnList = new List<SaleReturn>();
        private List<CashClosing> closingList = new List<CashClosing>();
        private User currentUser = null;

        public CashClosingForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        private void CashClosingForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                saleList = SaleData.LoadSales();
                returnList = SaleReturnData.LoadReturns();
                closingList = CashClosingData.LoadClosings();
                ShowClosings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading cash data: " + ex.Message);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double openingCash = 0;

            if (double.TryParse(txtOpeningCash.Text.Trim(), out openingCash) == false)
            {
                MessageBox.Show("Please enter a valid opening cash amount");
                return;
            }

            double cashSales = GetTodayCashSales();
            double refundTotal = GetTodayRefunds();
            double expectedCash = openingCash + cashSales - refundTotal;

            lblCashSales.Text = "Cash Sales Today: Rs " + cashSales.ToString("0.00");
            lblRefunds.Text = "Cash Refunds Today: Rs " + refundTotal.ToString("0.00");
            lblExpected.Text = "Expected Closing Cash: Rs " + expectedCash.ToString("0.00");
        }

        private double GetTodayCashSales()
        {
            double cashSales = 0;

            for (int i = 0; i < saleList.Count; i++)
            {
                if (saleList[i].SaleDate.Date == DateTime.Today && saleList[i].PaymentMethod == "Cash")
                {
                    cashSales = cashSales + saleList[i].TotalAmount;
                }
            }

            return cashSales;
        }

        private double GetTodayRefunds()
        {
            double refundTotal = 0;

            for (int i = 0; i < returnList.Count; i++)
            {
                if (returnList[i].ReturnDate.Date == DateTime.Today)
                {
                    refundTotal = refundTotal + returnList[i].RefundAmount;
                }
            }

            return refundTotal;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                double openingCash = 0;
                double actualCash = 0;

                if (double.TryParse(txtOpeningCash.Text.Trim(), out openingCash) == false)
                {
                    MessageBox.Show("Please enter a valid opening cash amount");
                    return;
                }

                if (double.TryParse(txtActualCash.Text.Trim(), out actualCash) == false)
                {
                    MessageBox.Show("Please enter a valid actual cash amount");
                    return;
                }

                CashClosing closing = new CashClosing(CashClosingData.GetNextId(closingList),
                    DateTime.Now, GetUserName());

                closing.OpeningCash = openingCash;
                closing.CashSales = GetTodayCashSales();
                closing.RefundTotal = GetTodayRefunds();
                closing.ExpectedCash = closing.OpeningCash + closing.CashSales - closing.RefundTotal;
                closing.ActualCash = actualCash;
                closing.Difference = closing.ActualCash - closing.ExpectedCash;

                closingList.Add(closing);
                CashClosingData.SaveClosings(closingList);

                ActivityData.Log(GetUserName(), "Cash closing saved with difference " + closing.Difference.ToString("0.00"));
                ShowClosings();
                MessageBox.Show("Cash closing saved. Difference: Rs " + closing.Difference.ToString("0.00"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving cash closing: " + ex.Message);
            }
        }

        private void ShowClosings()
        {
            dgvClosings.Rows.Clear();

            for (int i = 0; i < closingList.Count; i++)
            {
                CashClosing closing = closingList[i];

                dgvClosings.Rows.Add(closing.ClosingId.ToString(),
                    closing.ClosingDate.ToString("dd-MM-yyyy HH:mm"), closing.UserName,
                    closing.OpeningCash.ToString("0.00"), closing.CashSales.ToString("0.00"),
                    closing.RefundTotal.ToString("0.00"), closing.ExpectedCash.ToString("0.00"),
                    closing.ActualCash.ToString("0.00"), closing.Difference.ToString("0.00"));
            }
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
