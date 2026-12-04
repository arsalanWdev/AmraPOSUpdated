using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AmraPOS
{
    public partial class UserForm : Form
    {
        private List<User> userList = new List<User>();
        private int selectedUserId = 0;
        private User currentUser = null;

        public UserForm()
        {
            InitializeComponent();
        }

        public void SetUser(User user)
        {
            currentUser = user;
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            if (cboRole.Items.Count > 0)
            {
                cboRole.SelectedIndex = 0;
            }

            LoadUserList();
        }

        private void LoadUserList()
        {
            userList = UserData.LoadUsers();
            dgvUsers.Rows.Clear();

            for (int i = 0; i < userList.Count; i++)
            {
                dgvUsers.Rows.Add(userList[i].UserId.ToString(), userList[i].UserName, userList[i].Role);
            }

            lblCount.Text = "Total Users: " + userList.Count;
            ClearFields();
        }

        private int FindUserIndex(int userId)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                if (userList[i].UserId == userId)
                {
                    return i;
                }
            }

            return -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = txtUserName.Text.Trim();
                string password = txtPassword.Text.Trim();
                string role = cboRole.SelectedItem.ToString();

                if (userName == "")
                {
                    MessageBox.Show("User name is required");
                    return;
                }

                if (password.Length < 5)
                {
                    MessageBox.Show("Password must be at least 5 characters");
                    return;
                }

                if (IsUserNameUsed(userName, 0))
                {
                    MessageBox.Show("This user name already exists");
                    return;
                }

                int newId = UserData.GetNextId(userList);
                User user = new User(newId, userName, password, role);
                userList.Add(user);
                UserData.SaveUsers(userList);

                ActivityData.Log(GetUserName(), "User created: " + userName);
                LoadUserList();
                MessageBox.Show("User added successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while adding user: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedUserId == 0)
                {
                    MessageBox.Show("Please select a user from the grid first");
                    return;
                }

                int index = FindUserIndex(selectedUserId);

                if (index == -1)
                {
                    MessageBox.Show("User not found in the list");
                    return;
                }

                string userName = txtUserName.Text.Trim();
                string password = txtPassword.Text.Trim();
                string role = cboRole.SelectedItem.ToString();

                if (userName == "")
                {
                    MessageBox.Show("User name is required");
                    return;
                }

                if (password.Length < 5)
                {
                    MessageBox.Show("Password must be at least 5 characters");
                    return;
                }

                if (IsUserNameUsed(userName, selectedUserId))
                {
                    MessageBox.Show("This user name already exists");
                    return;
                }

                userList[index].UserName = userName;
                userList[index].Password = password;
                userList[index].Role = role;
                UserData.SaveUsers(userList);

                ActivityData.Log(GetUserName(), "User updated: " + userName);
                LoadUserList();
                MessageBox.Show("User updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while updating user: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedUserId == 0)
                {
                    MessageBox.Show("Please select a user from the grid first");
                    return;
                }

                int index = FindUserIndex(selectedUserId);

                if (index == -1)
                {
                    MessageBox.Show("User not found in the list");
                    return;
                }

                if (userList[index].UserName.ToLower() == GetUserName().ToLower())
                {
                    MessageBox.Show("You cannot delete the user who is logged in");
                    return;
                }

                DialogResult answer = MessageBox.Show("Do you want to delete this user?", "Confirm",
                    MessageBoxButtons.OKCancel);

                if (answer != DialogResult.OK)
                {
                    return;
                }

                string deletedName = userList[index].UserName;
                userList.RemoveAt(index);
                UserData.SaveUsers(userList);

                ActivityData.Log(GetUserName(), "User deleted: " + deletedName);
                LoadUserList();
                MessageBox.Show("User deleted successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting user: " + ex.Message);
            }
        }

        private bool IsUserNameUsed(string userName, int userId)
        {
            for (int i = 0; i < userList.Count; i++)
            {
                if (userList[i].UserName.ToLower() == userName.ToLower() && userList[i].UserId != userId)
                {
                    return true;
                }
            }

            return false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtUserName.Text = "";
            txtPassword.Text = "";
            selectedUserId = 0;

            if (cboRole.Items.Count > 0)
            {
                cboRole.SelectedIndex = 0;
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value);
            int index = FindUserIndex(userId);

            if (index == -1)
            {
                return;
            }

            selectedUserId = userId;
            txtUserName.Text = userList[index].UserName;
            txtPassword.Text = userList[index].Password;

            if (userList[index].Role == "Admin")
            {
                cboRole.SelectedIndex = 0;
            }
            else
            {
                cboRole.SelectedIndex = 1;
            }
        }

        private string GetUserName()
        {
            if (currentUser == null)
            {
                return "Unknown";
            }

            return currentUser.UserName;
        }
    }
}
