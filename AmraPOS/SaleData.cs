using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class SaleData
    {
        public static string SalesFilePath = Application.StartupPath + "\\Data\\sales.csv";
        public static string SaleItemsFilePath = Application.StartupPath + "\\Data\\saleitems.csv";

        public static List<Sale> LoadSales()
        {
            List<Sale> saleList = new List<Sale>();

            if (File.Exists(SalesFilePath) == false)
            {
                return saleList;
            }

            StreamReader reader = new StreamReader(SalesFilePath);
            string line = reader.ReadLine();

            while (line != null)
            {
                if (line.Trim() != "")
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 10)
                    {
                        try
                        {
                            int saleId = Convert.ToInt32(parts[0]);
                            int customerId = Convert.ToInt32(parts[1]);
                            string customerName = parts[2].Trim();
                            DateTime saleDate = Convert.ToDateTime(parts[3]);

                            Sale sale = new Sale(saleId, customerId, customerName, saleDate);
                            sale.DiscountPercent = Convert.ToDouble(parts[4]);
                            sale.TaxPercent = Convert.ToDouble(parts[5]);
                            sale.SubTotal = Convert.ToDouble(parts[6]);
                            sale.DiscountAmount = Convert.ToDouble(parts[7]);
                            sale.TaxAmount = Convert.ToDouble(parts[8]);
                            sale.TotalAmount = Convert.ToDouble(parts[9]);

                            if (parts.Length >= 13)
                            {
                                sale.PaymentMethod = parts[10].Trim();
                                sale.AmountReceived = Convert.ToDouble(parts[11]);
                                sale.ChangeReturned = Convert.ToDouble(parts[12]);
                            }

                            saleList.Add(sale);
                        }
                        catch
                        {
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return saleList;
        }

        public static List<SaleItem> LoadSaleItems()
        {
            List<SaleItem> itemList = new List<SaleItem>();

            if (File.Exists(SaleItemsFilePath) == false)
            {
                return itemList;
            }

            StreamReader reader = new StreamReader(SaleItemsFilePath);
            string line = reader.ReadLine();

            while (line != null)
            {
                if (line.Trim() != "")
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 6)
                    {
                        try
                        {
                            int saleId = Convert.ToInt32(parts[0]);
                            int productId = Convert.ToInt32(parts[1]);
                            string productName = parts[2].Trim();
                            double price = Convert.ToDouble(parts[3]);
                            int quantity = Convert.ToInt32(parts[4]);
                            double total = Convert.ToDouble(parts[5]);

                            SaleItem saleItem = new SaleItem(productId, productName, price, quantity, total);
                            saleItem.SaleId = saleId;
                            itemList.Add(saleItem);
                        }
                        catch
                        {
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return itemList;
        }

        public static int GetNextSaleId(List<Sale> saleList)
        {
            int highestId = 0;

            for (int i = 0; i < saleList.Count; i++)
            {
                if (saleList[i].SaleId > highestId)
                {
                    highestId = saleList[i].SaleId;
                }
            }

            return highestId + 1;
        }

        public static void SaveSale(Sale sale)
        {
            CreateDataFolder();

            StreamWriter writer = new StreamWriter(SalesFilePath, true);

            string line = sale.SaleId + "," + sale.CustomerId + "," + sale.CustomerName + ","
                + sale.SaleDate.ToString("yyyy-MM-dd HH:mm") + "," + sale.DiscountPercent + ","
                + sale.TaxPercent + "," + sale.SubTotal + "," + sale.DiscountAmount + ","
                + sale.TaxAmount + "," + sale.TotalAmount + "," + sale.PaymentMethod + ","
                + sale.AmountReceived + "," + sale.ChangeReturned;

            writer.WriteLine(line);
            writer.Close();
        }

        public static void SaveSaleItems(List<SaleItem> itemList, int saleId)
        {
            CreateDataFolder();

            StreamWriter writer = new StreamWriter(SaleItemsFilePath, true);

            for (int i = 0; i < itemList.Count; i++)
            {
                SaleItem item = itemList[i];

                string line = saleId + "," + item.ProductId + "," + item.ProductName + ","
                    + item.Price + "," + item.Quantity + "," + item.Total;

                writer.WriteLine(line);
            }
            writer.Close();
        }

        private static void CreateDataFolder()
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }
        }
    }
}
