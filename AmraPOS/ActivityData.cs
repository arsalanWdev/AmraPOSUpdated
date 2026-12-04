using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class ActivityData
    {
        public static string FilePath = Application.StartupPath + "\\Data\\activitylog.csv";

        public static void Log(string userName, string action)
        {
            try
            {
                string dataFolder = Application.StartupPath + "\\Data";

                if (Directory.Exists(dataFolder) == false)
                {
                    Directory.CreateDirectory(dataFolder);
                }

                StreamWriter writer = new StreamWriter(FilePath, true);
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "," + userName + "," + action;
                writer.WriteLine(line);
                writer.Close();
            }
            catch
            {
            }
        }

        public static List<ActivityLog> LoadLogs()
        {
            List<ActivityLog> logList = new List<ActivityLog>();

            if (File.Exists(FilePath) == false)
            {
                return logList;
            }

            StreamReader reader = new StreamReader(FilePath);
            string line = reader.ReadLine();

            while (line != null)
            {
                if (line.Trim() != "")
                {
                    string[] parts = line.Split(',');

                    if (parts.Length >= 3)
                    {
                        try
                        {
                            DateTime logTime = Convert.ToDateTime(parts[0]);
                            string userName = parts[1].Trim();
                            string action = parts[2].Trim();

                            ActivityLog log = new ActivityLog(logTime, userName, action);
                            logList.Add(log);
                        }
                        catch
                        {
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return logList;
        }
    }
}
