using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class ExpenseData
    {
        public static string FilePath = Application.StartupPath + "\\Data\\expenses.csv";

        public static List<Expense> LoadExpenses()
        {
            List<Expense> expenseList = new List<Expense>();

            if (File.Exists(FilePath) == false)
            {
                return expenseList;
            }

            StreamReader reader = new StreamReader(FilePath);
            string line = reader.ReadLine();

            while (line != null)
            {
                if (line.Trim() != "")
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 5)
                    {
                        try
                        {
                            int expenseId = Convert.ToInt32(parts[0]);
                            DateTime expenseDate = Convert.ToDateTime(parts[1]);
                            string category = parts[2].Trim();
                            double amount = Convert.ToDouble(parts[3]);
                            string description = parts[4].Trim();

                            Expense expense = new Expense(expenseId, expenseDate, category, amount, description);
                            expenseList.Add(expense);
                        }
                        catch
                        {
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return expenseList;
        }

        public static void SaveExpenses(List<Expense> expenseList)
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);

            for (int i = 0; i < expenseList.Count; i++)
            {
                Expense expense = expenseList[i];

                string line = expense.ExpenseId + "," + expense.ExpenseDate.ToString("yyyy-MM-dd") + ","
                    + expense.Category + "," + expense.Amount + "," + expense.Description;

                writer.WriteLine(line);
            }
            writer.Close();
        }

        public static int GetNextId(List<Expense> expenseList)
        {
            int highestId = 0;

            for (int i = 0; i < expenseList.Count; i++)
            {
                if (expenseList[i].ExpenseId > highestId)
                {
                    highestId = expenseList[i].ExpenseId;
                }
            }

            return highestId + 1;
        }
    }
}
