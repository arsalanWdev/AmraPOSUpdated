using System;

namespace AmraPOS
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Category { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; }

        public Expense(int expenseId, DateTime expenseDate, string category, double amount, string description)
        {
            ExpenseId = expenseId;
            ExpenseDate = expenseDate;
            Category = category;
            Amount = amount;
            Description = description;
        }
    }
}
