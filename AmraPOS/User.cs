using System;

namespace AmraPOS
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public User(int userId, string userName, string password, string role)
        {
            UserId = userId;
            UserName = userName;
            Password = password;
            Role = role;
        }
    }
}
