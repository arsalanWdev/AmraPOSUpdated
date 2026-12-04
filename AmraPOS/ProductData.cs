using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class ProductData
    {
        public static string FilePath = Application.StartupPath + "\\Data\\products.csv";

        public static List<Product> LoadProducts()
        {
            List<Product> productList = new List<Product>();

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

                    if (parts.Length >= 5)
                    {
                        try
                        {
                            int productId = Convert.ToInt32(parts[0]);
                            string name = parts[1].Trim();
                            string category = parts[2].Trim();
                            double price = Convert.ToDouble(parts[3]);
                            int stock = Convert.ToInt32(parts[4]);

                            string barcode = "";
                            double purchasePrice = 0;
                            int minStockLevel = 5;

                            if (parts.Length >= 8)
                            {
                                barcode = parts[5].Trim();
                                purchasePrice = Convert.ToDouble(parts[6]);
                                minStockLevel = Convert.ToInt32(parts[7]);
                            }

                            Product product = new Product(productId, name, category, price, stock,
                                barcode, purchasePrice, minStockLevel);
                            productList.Add(product);
                        }
                        catch
                        {
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return productList;
        }

        public static void SaveProducts(List<Product> productList)
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);

            for (int i = 0; i < productList.Count; i++)
            {
                Product product = productList[i];

                string line = product.ProductId + "," + product.Name + "," + product.Category + ","
                    + product.Price + "," + product.Stock + "," + product.Barcode + ","
                    + product.PurchasePrice + "," + product.MinStockLevel;

                writer.WriteLine(line);
            }
            writer.Close();
        }

        public static int GetNextId(List<Product> productList)
        {
            int highestId = 0;

            for (int i = 0; i < productList.Count; i++)
            {
                if (productList[i].ProductId > highestId)
                {
                    highestId = productList[i].ProductId;
                }
            }

            return highestId + 1;
        }

        public static bool IsBarcodeUsed(List<Product> productList, string barcode, int productId)
        {
            if (barcode == "")
            {
                return false;
            }

            for (int i = 0; i < productList.Count; i++)
            {
                if (productList[i].Barcode == barcode && productList[i].ProductId != productId)
                {
                    return true;
                }
            }

            return false;
        }

        private static void CreateDefaultFile()
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);
            writer.WriteLine("1,Milk Pack,Daily,180,25,1001,150,10");
            writer.WriteLine("2,Bread Large,Bakery,120,15,1002,95,8");
            writer.WriteLine("3,Rice Bag 5KG,Grocery,1450,10,1003,1250,5");
            writer.WriteLine("4,Cooking Oil 1L,Grocery,520,8,1004,450,6");
            writer.WriteLine("5,Tea Pack 250G,Grocery,340,40,1005,300,10");
            writer.WriteLine("6,Soap Bar,Cleaning,95,3,1006,70,5");
            writer.Close();
        }
    }
}
