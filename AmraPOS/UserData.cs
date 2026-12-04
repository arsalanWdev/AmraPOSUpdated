using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AmraPOS
{
    public static class UserData
    {
        public static string FilePath = Application.StartupPath + "\\Data\\users.csv";

        public static List<User> LoadUsers()
        {
            List<User> userList = new List<User>();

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
                        try
                        {
                            int userId = Convert.ToInt32(parts[0]);
                            string userName = parts[1].Trim();
                            string password = parts[2].Trim();
                            string role = parts[3].Trim();

                            User user = new User(userId, userName, password, role);
                            userList.Add(user);
                        }
                        catch
                        {
                        }
                    }
                }
                line = reader.ReadLine();
            }
            reader.Close();

            return userList;
        }

        public static void SaveUsers(List<User> userList)
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);

            for (int i = 0; i < userList.Count; i++)
            {
                User user = userList[i];
                string line = user.UserId + "," + user.UserName + "," + user.Password + "," + user.Role;
                writer.WriteLine(line);
            }
            writer.Close();
        }

        public static int GetNextId(List<User> userList)
        {
            int highestId = 0;

            for (int i = 0; i < userList.Count; i++)
            {
                if (userList[i].UserId > highestId)
                {
                    highestId = userList[i].UserId;
                }
            }

            return highestId + 1;
        }

        private static void CreateDefaultFile()
        {
            string dataFolder = Application.StartupPath + "\\Data";

            if (Directory.Exists(dataFolder) == false)
            {
                Directory.CreateDirectory(dataFolder);
            }

            StreamWriter writer = new StreamWriter(FilePath);
            writer.WriteLine("1,admin,admin123,Admin");
            writer.WriteLine("2,cashier,cashier123,Cashier");
            writer.Close();
        }
    }
}
