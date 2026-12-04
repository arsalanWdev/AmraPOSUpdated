using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class ExpenseForm : Form
    {
        private List<Expense> expenseList = new List<Expense>();
        private User currentUser = null;

        public ExpenseForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        private void ExpenseForm_Load(object sender, EventArgs e)
        {
            dtpDate.Value = DateTime.Today;

            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }

            LoadExpenseList();
        }

        private void LoadExpenseList()
        {
            expenseList = ExpenseData.LoadExpenses();
            ShowExpenses();
            ClearFields();
        }

        private void ShowExpenses()
        {
            dgvExpenses.Rows.Clear();
            double totalAmount = 0;

            for (int i = 0; i < expenseList.Count; i++)
            {
                Expense expense = expenseList[i];
                totalAmount = totalAmount + expense.Amount;

                dgvExpenses.Rows.Add(expense.ExpenseId.ToString(),
                    expense.ExpenseDate.ToString("dd-MM-yyyy"), expense.Category,
                    expense.Amount.ToString("0.00"), expense.Description);
            }

            lblTotal.Text = "Total Expenses: Rs " + totalAmount.ToString("0.00");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboCategory.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select an expense category");
                    return;
                }

                double amount = 0;

                if (double.TryParse(txtAmount.Text.Trim(), out amount) == false)
                {
                    MessageBox.Show("Please enter a valid amount");
                    return;
                }

                if (amount <= 0)
                {
                    MessageBox.Show("Amount must be greater than 0");
                    return;
                }

                int newId = ExpenseData.GetNextId(expenseList);
                Expense expense = new Expense(newId, dtpDate.Value.Date,
                    cboCategory.SelectedItem.ToString(), amount, txtDescription.Text.Trim());

                expenseList.Add(expense);
                ExpenseData.SaveExpenses(expenseList);

                string userName = "";

                if (currentUser != null)
                {
                    userName = currentUser.UserName;
                }

                ActivityData.Log(userName, "Expense added of Rs " + amount);
                LoadExpenseList();
                MessageBox.Show("Expense added successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while adding expense: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvExpenses.CurrentRow == null)
                {
                    MessageBox.Show("Please select an expense from the grid first");
                    return;
                }

                int index = dgvExpenses.CurrentRow.Index;

                if (index < 0 || index >= expenseList.Count)
                {
                    return;
                }

                DialogResult answer = MessageBox.Show("Do you want to delete this expense?", "Confirm",
                    MessageBoxButtons.OKCancel);

                if (answer != DialogResult.OK)
                {
                    return;
                }

                expenseList.RemoveAt(index);
                ExpenseData.SaveExpenses(expenseList);
                LoadExpenseList();
                MessageBox.Show("Expense deleted successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting expense: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtAmount.Text = "";
            txtDescription.Text = "";
            dtpDate.Value = DateTime.Today;
        }
    }
}
