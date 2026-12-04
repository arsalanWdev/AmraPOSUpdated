using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class CustomerForm : Form
    {
        private List<Customer> customerList = new List<Customer>();
        private List<Sale> saleList = new List<Sale>();
        private List<SaleReturn> returnList = new List<SaleReturn>();
        private int selectedCustomerId = 0;
        private User currentUser = null;

        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomerList();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        private void LoadCustomerList()
        {
            customerList = CustomerData.LoadCustomers();
            saleList = SaleData.LoadSales();
            returnList = SaleReturnData.LoadReturns();
            SortByName(customerList);
            ShowCustomers(customerList);
            ClearFields();
        }

        private void SortByName(List<Customer> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - 1 - i; j++)
                {
                    if (list[j].Name.ToLower().CompareTo(list[j + 1].Name.ToLower()) > 0)
                    {
                        Customer temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        private void ShowCustomers(List<Customer> list)
        {
            dgvCustomers.Rows.Clear();

            for (int i = 0; i < list.Count; i++)
            {
                Customer customer = list[i];
                double totalSpent = CustomerData.GetTotalSpent(saleList, returnList, customer.CustomerId);
                int earnedPoints = CustomerData.GetEarnedPoints(totalSpent);
                int balance = CustomerData.GetLoyaltyBalance(customer, earnedPoints);

                dgvCustomers.Rows.Add(customer.CustomerId.ToString(), customer.Name,
                    customer.Phone, customer.Address, balance.ToString(),
                    CustomerData.GetTier(totalSpent));
            }

            lblCount.Text = "Total Customers: " + list.Count;
        }

        private int FindCustomerIndex(int customerId)
        {
            for (int i = 0; i < customerList.Count; i++)
            {
                if (customerList[i].CustomerId == customerId)
                {
                    return i;
                }
            }

            return -1;
        }

        private void ShowLoyaltyInfo(Customer customer)
        {
            if (customer == null)
            {
                lblLoyalty.Text = "Loyalty Points: select a customer from the grid";
                txtRedeemPoints.Text = "";
                btnRedeemPoints.Enabled = false;
                return;
            }

            double totalSpent = CustomerData.GetTotalSpent(saleList, returnList, customer.CustomerId);
            int earnedPoints = CustomerData.GetEarnedPoints(totalSpent);
            int balance = CustomerData.GetLoyaltyBalance(customer, earnedPoints);

            lblLoyalty.Text = "Loyalty Points: " + balance + " available   |   Earned: " + earnedPoints
                + "   |   Redeemed: " + customer.PointsRedeemed + "   |   Total Spent: Rs "
                + totalSpent.ToString("0.00") + "   |   Tier: " + CustomerData.GetTier(totalSpent);

            btnRedeemPoints.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string address = txtAddress.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Customer name is required");
                    return;
                }

                if (phone.Length < 7)
                {
                    MessageBox.Show("Please enter a valid phone number");
                    return;
                }

                int newId = CustomerData.GetNextId(customerList);
                Customer newCustomer = new Customer(newId, name, phone, address);
                customerList.Add(newCustomer);
                CustomerData.SaveCustomers(customerList);

                ActivityData.Log(GetUserName(), "Customer added: " + name);
                LoadCustomerList();
                MessageBox.Show("Customer added successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while adding customer: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedCustomerId == 0)
                {
                    MessageBox.Show("Please select a customer from the grid first");
                    return;
                }

                string name = txtName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string address = txtAddress.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Customer name is required");
                    return;
                }

                int index = FindCustomerIndex(selectedCustomerId);

                if (index == -1)
                {
                    MessageBox.Show("Customer not found in the list");
                    return;
                }

                customerList[index].Name = name;
                customerList[index].Phone = phone;
                customerList[index].Address = address;
                CustomerData.SaveCustomers(customerList);

                LoadCustomerList();
                MessageBox.Show("Customer updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while updating customer: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedCustomerId == 0)
                {
                    MessageBox.Show("Please select a customer from the grid first");
                    return;
                }

                int index = FindCustomerIndex(selectedCustomerId);

                if (index == -1)
                {
                    MessageBox.Show("Customer not found in the list");
                    return;
                }

                DialogResult answer = MessageBox.Show("Do you want to delete this customer?", "Confirm",
                    MessageBoxButtons.OKCancel);

                if (answer == DialogResult.OK)
                {
                    customerList.RemoveAt(index);
                    CustomerData.SaveCustomers(customerList);
                    LoadCustomerList();
                    MessageBox.Show("Customer deleted successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting customer: " + ex.Message);
            }
        }

        private void btnRedeemPoints_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedCustomerId == 0)
                {
                    MessageBox.Show("Please select a customer from the grid first");
                    return;
                }

                int index = FindCustomerIndex(selectedCustomerId);

                if (index == -1)
                {
                    MessageBox.Show("Customer not found in the list");
                    return;
                }

                int points = 0;

                if (int.TryParse(txtRedeemPoints.Text.Trim(), out points) == false)
                {
                    MessageBox.Show("Please enter a valid number of points");
                    return;
                }

                if (points < CustomerData.MinimumRedeemPoints)
                {
                    MessageBox.Show("Minimum redemption is " + CustomerData.MinimumRedeemPoints + " points");
                    return;
                }

                double totalSpent = CustomerData.GetTotalSpent(saleList, returnList,
                    customerList[index].CustomerId);
                int earnedPoints = CustomerData.GetEarnedPoints(totalSpent);
                int balance = CustomerData.GetLoyaltyBalance(customerList[index], earnedPoints);

                if (points > balance)
                {
                    MessageBox.Show("This customer has only " + balance + " points available");
                    return;
                }

                double discountValue = points * CustomerData.PointValueInRupees;

                DialogResult answer = MessageBox.Show("Redeem " + points + " points for Rs "
                    + discountValue.ToString("0.00") + " discount?", "Confirm", MessageBoxButtons.OKCancel);

                if (answer != DialogResult.OK)
                {
                    return;
                }

                customerList[index].PointsRedeemed = customerList[index].PointsRedeemed + points;
                CustomerData.SaveCustomers(customerList);

                ActivityData.Log(GetUserName(), "Loyalty points redeemed: " + points + " by "
                    + customerList[index].Name);

                LoadCustomerList();
                MessageBox.Show(points + " points redeemed for Rs " + discountValue.ToString("0.00")
                    + " discount value");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while redeeming points: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            selectedCustomerId = 0;
            ShowLoyaltyInfo(null);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (searchText == "")
            {
                ShowCustomers(customerList);
                return;
            }

            List<Customer> foundList = new List<Customer>();

            for (int i = 0; i < customerList.Count; i++)
            {
                string name = customerList[i].Name.ToLower();
                string phone = customerList[i].Phone.ToLower();

                if (name.Contains(searchText) || phone.Contains(searchText))
                {
                    foundList.Add(customerList[i]);
                }
            }

            ShowCustomers(foundList);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();
            List<Customer> foundList = new List<Customer>();

            for (int i = 0; i < customerList.Count; i++)
            {
                if (customerList[i].Name.ToLower().Contains(searchText))
                {
                    foundList.Add(customerList[i]);
                }
            }

            ShowCustomers(foundList);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer from the grid first");
                return;
            }

            int index = FindCustomerIndex(selectedCustomerId);

            if (index == -1)
            {
                MessageBox.Show("Customer not found in the list");
                return;
            }

            CustomerHistoryForm historyForm = new CustomerHistoryForm();
            historyForm.SetCustomer(selectedCustomerId, customerList[index].Name);
            historyForm.ShowDialog();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                return;
            }

            int customerId = Convert.ToInt32(dgvCustomers.CurrentRow.Cells[0].Value);
            int index = FindCustomerIndex(customerId);

            if (index == -1)
            {
                return;
            }

            selectedCustomerId = customerId;
            txtName.Text = customerList[index].Name;
            txtPhone.Text = customerList[index].Phone;
            txtAddress.Text = customerList[index].Address;
            ShowLoyaltyInfo(customerList[index]);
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
