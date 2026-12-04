using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class CustomerData
    {
        public static string FilePath = Application.StartupPath + "\\Data\\customers.csv";

        // Loyalty points rules
        public const int RupeesPerPoint = 100;        // Rs 100 spent earns 1 point
        public const int PointValueInRupees = 1;      // 1 point is worth Rs 1
        public const int MinimumRedeemPoints = 100;   // smallest redemption is 100 points

        public static List<Customer> LoadCustomers()
        {
            List<Customer> customerList = new List<Customer>();

            if (File.Exists(FilePath) == false)
            {
                CreateDefaultFile();
            }

            StreamReader reader = new StreamReader(FilePath);
            string line = reader.ReadLine();

            while (line != null)
            {
                if (line.Trim() != "")
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 4)
                    {
                        int customerId = Convert.ToInt32(parts[0]);
                        string name = parts[1].Trim();
                        string phone = parts[2].Trim();
                        string address = parts[3].Trim();
                        int pointsRedeemed = 0;

                        if (parts.Length >= 5)
                        {
                            if (int.TryParse(parts[4].Trim(), out pointsRedeemed) == false)
                            {
                                pointsRedeemed = 0;
                            }
                        }

                        if (pointsRedeemed < 0)
                        {
                            pointsRedeemed = 0;
                        }

                        Customer customer = new Customer(customerId, name, phone, address, pointsRedeemed);
                        customerList.Add(customer);
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return customerList;
        }

        public static void SaveCustomers(List<Customer> customerList)
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);

            for (int i = 0; i < customerList.Count; i++)
            {
                Customer customer = customerList[i];

                string line = customer.CustomerId + "," + customer.Name + "," + customer.Phone + ","
                    + customer.Address + "," + customer.PointsRedeemed;

                writer.WriteLine(line);
            }
            writer.Close();
        }

        public static int GetNextId(List<Customer> customerList)
        {
            int highestId = 0;

            for (int i = 0; i < customerList.Count; i++)
            {
                if (customerList[i].CustomerId > highestId)
                {
                    highestId = customerList[i].CustomerId;
                }
            }

            return highestId + 1;
        }

        public static double GetTotalSpent(List<Sale> saleList, List<SaleReturn> returnList, int customerId)
        {
            double total = 0;

            for (int i = 0; i < saleList.Count; i++)
            {
                if (saleList[i].CustomerId == customerId)
                {
                    total = total + saleList[i].TotalAmount;
                }
            }

            for (int i = 0; i < returnList.Count; i++)
            {
                int saleIndex = FindSaleIndex(saleList, returnList[i].SaleId);

                if (saleIndex != -1 && saleList[saleIndex].CustomerId == customerId)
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

        public static int GetEarnedPoints(double totalSpent)
        {
            int points = (int)(totalSpent / RupeesPerPoint);

            if (points < 0)
            {
                points = 0;
            }

            return points;
        }

        public static int GetLoyaltyBalance(Customer customer, int earnedPoints)
        {
            int balance = earnedPoints - customer.PointsRedeemed;

            if (balance < 0)
            {
                balance = 0;
            }

            return balance;
        }

        public static string GetTier(double totalSpent)
        {
            if (totalSpent >= 10000)
            {
                return "Gold";
            }

            if (totalSpent >= 2500)
            {
                return "Silver";
            }

            return "Bronze";
        }

        private static int FindSaleIndex(List<Sale> saleList, int saleId)
        {
            for (int i = 0; i < saleList.Count; i++)
            {
                if (saleList[i].SaleId == saleId)
                {
                    return i;
                }
            }

            return -1;
        }

        private static void CreateDefaultFile()
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);
            writer.WriteLine("1,Walk In Customer,0000000000,Shop Counter,0");
            writer.WriteLine("2,Ali Raza,03001234567,Sector B Lahore,0");
            writer.WriteLine("3,Sara Khan,03219876543,Model Town Lahore,0");
            writer.Close();
        }
    }
}
