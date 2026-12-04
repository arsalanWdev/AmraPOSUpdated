using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class SaleReturnData
    {
        public static string FilePath = Application.StartupPath + "\\Data\\returns.csv";

        public static List<SaleReturn> LoadReturns()
        {
            List<SaleReturn> returnList = new List<SaleReturn>();

            if (File.Exists(FilePath) == false)
            {
                return returnList;
            }

            StreamReader reader = new StreamReader(FilePath);
            string line = reader.ReadLine();

            while (line != null)
            {
                if (line.Trim() != "")
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 11)
                    {
                        try
                        {
                            int returnId = Convert.ToInt32(parts[0]);
                            int saleId = Convert.ToInt32(parts[1]);
                            string customerName = parts[2].Trim();
                            DateTime returnDate = Convert.ToDateTime(parts[3]);
                            int productId = Convert.ToInt32(parts[4]);
                            string productName = parts[5].Trim();
                            int quantity = Convert.ToInt32(parts[6]);
                            double price = Convert.ToDouble(parts[7]);
                            double refundAmount = Convert.ToDouble(parts[8]);
                            string reason = parts[9].Trim();
                            string userName = parts[10].Trim();

                            SaleReturn saleReturn = new SaleReturn(returnId, saleId, customerName,
                                returnDate, productId, productName, quantity, price, refundAmount,
                                reason, userName);

                            returnList.Add(saleReturn);
                        }
                        catch
                        {
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return returnList;
        }

        public static void SaveReturns(List<SaleReturn> returnList)
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);

            for (int i = 0; i < returnList.Count; i++)
            {
                SaleReturn saleReturn = returnList[i];

                string line = saleReturn.ReturnId + "," + saleReturn.SaleId + ","
                    + saleReturn.CustomerName + "," + saleReturn.ReturnDate.ToString("yyyy-MM-dd HH:mm") + ","
                    + saleReturn.ProductId + "," + saleReturn.ProductName + ","
                    + saleReturn.Quantity + "," + saleReturn.Price + "," + saleReturn.RefundAmount + ","
                    + saleReturn.Reason + "," + saleReturn.UserName;

                writer.WriteLine(line);
            }
            writer.Close();
        }

        public static int GetNextId(List<SaleReturn> returnList)
        {
            int highestId = 0;

            for (int i = 0; i < returnList.Count; i++)
            {
                if (returnList[i].ReturnId > highestId)
                {
                    highestId = returnList[i].ReturnId;
                }
            }

            return highestId + 1;
        }
    }
}
