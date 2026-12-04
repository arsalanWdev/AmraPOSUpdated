using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class SettingsData
    {
        public static string FilePath = Application.StartupPath + "\\Data\\settings.csv";


        public static ShopSettings LoadSettings()
        {
            ShopSettings settings = new ShopSettings();

            if (File.Exists(FilePath) == false)
            {
                CreateDefaultFile();
                return settings;
            }
            StreamReader reader = new StreamReader(FilePath);
            string line = reader.ReadLine();
            //ShopName,Address,Phone,Currency,ReceiptFooter
            //   AmraPOS,234,244,334   

            while (line != null)
            {
                if (line.Trim() != "")
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 2)
                    {
                        string key = parts[0].Trim();
                        string value = parts[1].Trim();

                        if (key == "shopName")
                        {
                            settings.ShopName = value;
                        }
                        else if (key == "address")
                        {
                            settings.Address = value;
                        }
                        else if (key == "phone")
                        {
                            settings.Phone = value;
                        }
                        else if (key == "currency")
                        {
                            settings.Currency = value;
                        }
                        else if (key == "receiptFooter")
                        {
                            settings.ReceiptFooter = value;
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return settings;
        }

        public static void SaveSettings(ShopSettings settings)
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);
            writer.WriteLine("shopName," + settings.ShopName);
            writer.WriteLine("address," + settings.Address);
            writer.WriteLine("phone," + settings.Phone);
            writer.WriteLine("currency," + settings.Currency);
            writer.WriteLine("receiptFooter," + settings.ReceiptFooter);
            writer.Close();
        }

        private static void CreateDefaultFile()
        {
            ShopSettings settings = new ShopSettings();
            SaveSettings(settings);
        }
    }
}
