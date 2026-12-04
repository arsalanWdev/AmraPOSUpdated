using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = txtUserName.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (userName == "" || password == "")
                {
                    lblMessage.Text = "User name and password are required";
                    return;
                }

                List<User> userList = UserData.LoadUsers();
                User foundUser = null;

                for (int i = 0; i < userList.Count; i++)
                {
                    if (userList[i].UserName.ToLower() == userName.ToLower() && userList[i].Password == password)
                    {
                        foundUser = userList[i];
                    }
                }

                if (foundUser == null)
                {
                    lblMessage.Text = "Wrong user name or password";
                }
                else
                {
                    ActivityData.Log(foundUser.UserName, "Login");

                    MainForm mainForm = new MainForm();
                    mainForm.SetUser(foundUser);
                    mainForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
