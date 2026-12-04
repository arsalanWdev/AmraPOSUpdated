using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class ChangePasswordForm : Form
    {
        private User currentUser = null;

        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
            lblUserName.Text = "User: " + user.UserName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentUser == null)
                {
                    MessageBox.Show("No user is logged in");
                    return;
                }

                string oldPassword = txtOldPassword.Text.Trim();
                string newPassword = txtNewPassword.Text.Trim();
                string confirmPassword = txtConfirmPassword.Text.Trim();

                if (oldPassword == "" || newPassword == "" || confirmPassword == "")
                {
                    lblMessage.Text = "All three fields are required";
                    return;
                }

                if (newPassword.Length < 5)
                {
                    lblMessage.Text = "New password must be at least 5 characters";
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    lblMessage.Text = "New password and confirm password do not match";
                    return;
                }

                List<User> userList = UserData.LoadUsers();
                int userIndex = FindUserIndex(userList, currentUser.UserName);

                if (userIndex == -1)
                {
                    MessageBox.Show("User not found in users file");
                    return;
                }

                if (userList[userIndex].Password != oldPassword)
                {
                    lblMessage.Text = "Old password is not correct";
                    return;
                }

                userList[userIndex].Password = newPassword;
                UserData.SaveUsers(userList);
                currentUser.Password = newPassword;

                ActivityData.Log(currentUser.UserName, "Password changed");
                lblMessage.Text = "Password changed successfully";
                MessageBox.Show("Password changed successfully");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while changing password: " + ex.Message);
            }
        }

        private int FindUserIndex(List<User> userList, string userName)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                if (userList[i].UserName.ToLower() == userName.ToLower())
                {
                    return i;
                }
            }

            return -1;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
