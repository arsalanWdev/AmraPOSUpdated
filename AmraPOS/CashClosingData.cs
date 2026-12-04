using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class CashClosingData
    {
        public static string FilePath = Application.StartupPath + "\\Data\\cashclosing.csv";

        public static List<CashClosing> LoadClosings()
        {
            List<CashClosing> closingList = new List<CashClosing>();

            if (File.Exists(FilePath) == false)
            {
                return closingList;
            }

            StreamReader reader = new StreamReader(FilePath);
            string line = reader.ReadLine();

            while (line != null)
            {
                if (line.Trim() != "")
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 9)
                    {
                        try
                        {
                            int closingId = Convert.ToInt32(parts[0]);
                            DateTime closingDate = Convert.ToDateTime(parts[1]);
                            string userName = parts[2].Trim();

                            CashClosing closing = new CashClosing(closingId, closingDate, userName);
                            closing.OpeningCash = Convert.ToDouble(parts[3]);
                            closing.CashSales = Convert.ToDouble(parts[4]);
                            closing.RefundTotal = Convert.ToDouble(parts[5]);
                            closing.ExpectedCash = Convert.ToDouble(parts[6]);
                            closing.ActualCash = Convert.ToDouble(parts[7]);
                            closing.Difference = Convert.ToDouble(parts[8]);

                            closingList.Add(closing);
                        }
                        catch
                        {
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return closingList;
        }

        public static void SaveClosings(List<CashClosing> closingList)
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);

            for (int i = 0; i < closingList.Count; i++)
            {
                CashClosing closing = closingList[i];

                string line = closing.ClosingId + "," + closing.ClosingDate.ToString("yyyy-MM-dd HH:mm") + ","
                    + closing.UserName + "," + closing.OpeningCash + "," + closing.CashSales + ","
                    + closing.RefundTotal + "," + closing.ExpectedCash + "," + closing.ActualCash + ","
                    + closing.Difference;

                writer.WriteLine(line);
            }
            writer.Close();
        }

        public static int GetNextId(List<CashClosing> closingList)
        {
            int highestId = 0;

            for (int i = 0; i < closingList.Count; i++)
            {
                if (closingList[i].ClosingId > highestId)
                {
                    highestId = closingList[i].ClosingId;
                }
            }

            return highestId + 1;
        }
    }
}
