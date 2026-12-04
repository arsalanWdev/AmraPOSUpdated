using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class MainForm : Form
    {
        private User currentUser = null;
        private bool loggingOut = false;

        public MainForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
            lblWelcome.Text = "Welcome " + user.UserName + "   (" + user.Role + ")";
            ApplyRole();
        }

        private void ApplyRole()
        {
            string role = "Cashier";

            if (currentUser != null)
            {
                role = currentUser.Role;
            }

            if (role == "Admin")
            {
                return;
            }

            btnProducts.Visible = false;
            btnCustomers.Visible = false;
            btnExpenses.Visible = false;
            btnUsers.Visible = false;
            btnSettings.Visible = false;
            btnActivityLog.Visible = false;
            btnBackup.Visible = false;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                List<Product> productList = ProductData.LoadProducts();
                List<Customer> customerList = CustomerData.LoadCustomers();
                List<Sale> saleList = SaleData.LoadSales();
                List<SaleItem> itemList = SaleData.LoadSaleItems();
                List<SaleReturn> returnList = SaleReturnData.LoadReturns();

                double totalRevenue = GetTotalRevenue(saleList, returnList);
                double todayRevenue = GetTodayRevenue(saleList, returnList);
                int todayTransactions = GetTodayTransactions(saleList);
                double monthRevenue = GetMonthRevenue(saleList, returnList);

                int lowStockCount = 0;
                int outOfStockCount = 0;

                for (int i = 0; i < productList.Count; i++)
                {
                    if (productList[i].Stock <= 0)
                    {
                        outOfStockCount = outOfStockCount + 1;
                    }
                    else if (productList[i].Stock <= productList[i].MinStockLevel)
                    {
                        lowStockCount = lowStockCount + 1;
                    }
                }

                lblTotalRevenue.Text = "Total Revenue: Rs " + totalRevenue.ToString("0.00");
                lblRevenue.Text = "Today Revenue: Rs " + todayRevenue.ToString("0.00");
                lblTransactions.Text = "Today Transactions: " + todayTransactions;
                lblMonth.Text = "This Month Revenue: Rs " + monthRevenue.ToString("0.00");
                lblProducts.Text = "Total Products: " + productList.Count;
                lblCustomers.Text = "Total Customers: " + customerList.Count;
                lblLowStock.Text = "Low Stock Products: " + lowStockCount;
                lblOutOfStock.Text = "Out of Stock Products: " + outOfStockCount;

                ShowRecentSales(saleList);
                ShowTopProducts(itemList);
                ShowMonthlySummary(saleList, returnList);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load dashboard: " + ex.Message);
            }
        }

        private double GetTotalRevenue(List<Sale> saleList, List<SaleReturn> returnList)
        {
            double total = 0;

            for (int i = 0; i < saleList.Count; i++)
            {
                total = total + saleList[i].TotalAmount;
            }

            for (int i = 0; i < returnList.Count; i++)
            {
                total = total - returnList[i].RefundAmount;
            }

            if (total < 0)
            {
                total = 0;
            }

            return total;
        }

        private double GetTodayRevenue(List<Sale> saleList, List<SaleReturn> returnList)
        {
            double total = 0;

            for (int i = 0; i < saleList.Count; i++)
            {
                if (saleList[i].SaleDate.Date == DateTime.Today)
                {
                    total = total + saleList[i].TotalAmount;
                }
            }

            for (int i = 0; i < returnList.Count; i++)
            {
                if (returnList[i].ReturnDate.Date == DateTime.Today)
                {
                    total = total - returnList[i].RefundAmount;
                }
            }

            if (total < 0)
            {
                total = 0;
            }

            return total;
        }

        private int GetTodayTransactions(List<Sale> saleList)
        {
            int transactions = 0;

            for (int i = 0; i < saleList.Count; i++)
            {
                if (saleList[i].SaleDate.Date == DateTime.Today)
                {
                    transactions = transactions + 1;
                }
            }

            return transactions;
        }

        private double GetMonthRevenue(List<Sale> saleList, List<SaleReturn> returnList)
        {
            double total = 0;

            for (int i = 0; i < saleList.Count; i++)
            {
                if (saleList[i].SaleDate.Year == DateTime.Today.Year
                    && saleList[i].SaleDate.Month == DateTime.Today.Month)
                {
                    total = total + saleList[i].TotalAmount;
                }
            }

            for (int i = 0; i < returnList.Count; i++)
            {
                if (returnList[i].ReturnDate.Year == DateTime.Today.Year
                    && returnList[i].ReturnDate.Month == DateTime.Today.Month)
                {
                    total = total - returnList[i].RefundAmount;
                }
            }

            if (total < 0)
            {
                total = 0;
            }

            return total;
        }

        private void ShowRecentSales(List<Sale> saleList)
        {
            List<Sale> sortedList = new List<Sale>();

            for (int i = 0; i < saleList.Count; i++)
            {
                sortedList.Add(saleList[i]);
            }

            SortSalesNewestFirst(sortedList);
            dgvRecent.Rows.Clear();
            int counter = 0;

            for (int i = 0; i < sortedList.Count; i++)
            {
                if (counter >= 5)
                {
                    break;
                }

                dgvRecent.Rows.Add(sortedList[i].SaleId.ToString(), sortedList[i].CustomerName,
                    sortedList[i].SaleDate.ToString("dd-MM-yyyy HH:mm"),
                    sortedList[i].TotalAmount.ToString("0.00"));

                counter = counter + 1;
            }
        }

        private void SortSalesNewestFirst(List<Sale> list)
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

        private void ShowTopProducts(List<SaleItem> itemList)
        {
            List<SaleItem> totalList = new List<SaleItem>();

            for (int i = 0; i < itemList.Count; i++)
            {
                int foundIndex = FindTotalIndex(totalList, itemList[i].ProductId);

                if (foundIndex == -1)
                {
                    SaleItem newTotal = new SaleItem(itemList[i].ProductId, itemList[i].ProductName,
                        itemList[i].Price, itemList[i].Quantity, itemList[i].Total);
                    totalList.Add(newTotal);
                }
                else
                {
                    totalList[foundIndex].Quantity = totalList[foundIndex].Quantity + itemList[i].Quantity;
                    totalList[foundIndex].Total = totalList[foundIndex].Total + itemList[i].Total;
                }
            }

            SortByQuantity(totalList);
            dgvTop.Rows.Clear();
            int counter = 0;

            for (int i = 0; i < totalList.Count; i++)
            {
                if (counter >= 5)
                {
                    break;
                }

                dgvTop.Rows.Add(totalList[i].ProductName, totalList[i].Quantity.ToString(),
                    totalList[i].Total.ToString("0.00"));

                counter = counter + 1;
            }
        }

        private int FindTotalIndex(List<SaleItem> totalList, int productId)
        {
            for (int i = 0; i < totalList.Count; i++)
            {
                if (totalList[i].ProductId == productId)
                {
                    return i;
                }
            }

            return -1;
        }

        private void SortByQuantity(List<SaleItem> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - 1 - i; j++)
                {
                    if (list[j].Quantity < list[j + 1].Quantity)
                    {
                        SaleItem temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        private void ShowMonthlySummary(List<Sale> saleList, List<SaleReturn> returnList)
        {
            dgvMonthly.Rows.Clear();

            for (int month = 1; month <= 12; month++)
            {
                double monthSales = 0;
                int billCount = 0;

                for (int i = 0; i < saleList.Count; i++)
                {
                    if (saleList[i].SaleDate.Year == DateTime.Today.Year
                        && saleList[i].SaleDate.Month == month)
                    {
                        monthSales = monthSales + saleList[i].TotalAmount;
                        billCount = billCount + 1;
                    }
                }

                for (int i = 0; i < returnList.Count; i++)
                {
                    if (returnList[i].ReturnDate.Year == DateTime.Today.Year
                        && returnList[i].ReturnDate.Month == month)
                    {
                        monthSales = monthSales - returnList[i].RefundAmount;
                    }
                }

                if (monthSales < 0)
                {
                    monthSales = 0;
                }

                DateTime monthDate = new DateTime(DateTime.Today.Year, month, 1);
                dgvMonthly.Rows.Add(monthDate.ToString("MMM yyyy"), billCount.ToString(),
                    monthSales.ToString("0.00"));
            }
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.SetUser(currentUser);
            productForm.ShowDialog();
            LoadDashboard();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            CustomerForm customerForm = new CustomerForm();
            customerForm.SetUser(currentUser);
            customerForm.ShowDialog();
            LoadDashboard();
        }

        private void btnNewSale_Click(object sender, EventArgs e)
        {
            BillingForm billingForm = new BillingForm();
            billingForm.SetUser(currentUser);
            billingForm.ShowDialog();
            LoadDashboard();
        }

        private void btnReturns_Click(object sender, EventArgs e)
        {
            ReturnsForm returnsForm = new ReturnsForm();
            returnsForm.SetUser(currentUser);
            returnsForm.ShowDialog();
            LoadDashboard();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            SalesReportForm reportForm = new SalesReportForm();
            reportForm.ShowDialog();
            LoadDashboard();
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            ExpenseForm expenseForm = new ExpenseForm();
            expenseForm.SetUser(currentUser);
            expenseForm.ShowDialog();
            LoadDashboard();
        }

        private void btnCashClosing_Click(object sender, EventArgs e)
        {
            CashClosingForm closingForm = new CashClosingForm();
            closingForm.SetUser(currentUser);
            closingForm.ShowDialog();
            LoadDashboard();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm();
            userForm.SetUser(currentUser);
            userForm.ShowDialog();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm();
            settingsForm.SetUser(currentUser);
            settingsForm.ShowDialog();
        }

        private void btnActivityLog_Click(object sender, EventArgs e)
        {
            ActivityLogForm logForm = new ActivityLogForm();
            logForm.ShowDialog();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            BackupForm backupForm = new BackupForm();
            backupForm.SetUser(currentUser);
            backupForm.ShowDialog();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm passwordForm = new ChangePasswordForm();
            passwordForm.SetUser(currentUser);
            passwordForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            loggingOut = true;

            string userName = "";

            if (currentUser != null)
            {
                userName = currentUser.UserName;
            }

            ActivityData.Log(userName, "Logout");

            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            string userName = "";

            if (currentUser != null)
            {
                userName = currentUser.UserName;
            }

            if (loggingOut == false)
            {
                DialogResult answer = MessageBox.Show(userName + " is logging out. Do you want to close the application?",
                    "Exit", MessageBoxButtons.OKCancel);

                if (answer != DialogResult.OK)
                {
                    e.Cancel = true;
                    return;
                }

                Application.Exit();
            }
        }

        private void dgvMonthly_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblMonthly_Click(object sender, EventArgs e)
        {

        }
    }
}
