using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ADMIN_OF_IOOP_ASG
{
    public partial class OwnProfile : Form
    {
        public OwnProfile()
        {
            InitializeComponent();
        }

        private void OwnProfile_Load(object sender, EventArgs e)
        {
            // default mode
            txtOldPassword.PasswordChar = '*';
            txtNewPassword.PasswordChar = '*';

            lblWarning.Text = "";
            lblMention.Text = ""; 
        }
        private void RefreshGrid(string userId)
        {
            if (!string.IsNullOrWhiteSpace(userId))
            {
                dgvOwn.DataSource = UserProfile.GetUserProfileById(userId);
            }
        }

        // cbVisible control Current Password
        private void cbVisible_CheckedChanged(object sender, EventArgs e)
        {
            txtOldPassword.PasswordChar = cbVisible.Checked ? '\0' : '*';
        }

        // cbVisibleNew control New Password
        private void cbVisibleNew_CheckedChanged(object sender, EventArgs e)
        {
            txtNewPassword.PasswordChar = cbVisibleNew.Checked ? '\0' : '*';
        }

        // validate length
        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            ValidateNewPasswordLength();
        }

        private bool ValidateNewPasswordLength()
        {
            if (txtNewPassword.Text.Length > 10)
            {
                lblMention.Text = "Warning: New password cannot exceed 10 characters!";
                lblMention.ForeColor = Color.Red;
                return false;
            }
            else
            {
                lblMention.Text = "";
                return true;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string id = txtOwnId.Text.Trim();
            string currentPw = txtOldPassword.Text.Trim();
            string newUsername = txtOwnName.Text.Trim();
            string newPw = txtNewPassword.Text.Trim();

            // must input user id and password
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(currentPw))
            {
                SetResultText("Please enter User ID and Current Password!", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(newUsername) && string.IsNullOrWhiteSpace(newPw))
            {
                SetResultText("Empty input! Please enter a new username or new password to update.", Color.Red);
                return;
            }

            // validate length
            if (!string.IsNullOrWhiteSpace(newPw) && !ValidateNewPasswordLength())
            {
                SetResultText("Update failed: New password exceeds 10 characters limit!", Color.Red);
                return;
            }

            // validate role
            if (!UserProfile.ValidateAdminCredential(id, currentPw, out string dbUsername))
            {
                SetResultText("Invalid User ID, Password, or user is not an Admin!", Color.Red);
                return;
            }

            // update
            bool isUserUpdated = false;
            bool isPwUpdated = false;

            bool success = UserProfile.UpdateAdminProfile(id, newUsername, newPw, out isUserUpdated, out isPwUpdated);

            if (success)
            {
                if (isUserUpdated && isPwUpdated)
                {
                    SetResultText("Username and Password update success!", Color.Green);
                }
                else if (isUserUpdated)
                {
                    SetResultText("Username update success!", Color.Green);
                }
                else if (isPwUpdated)
                {
                    SetResultText("Password update success!", Color.Green);
                }

                // show own profile
                RefreshGrid(id);
                ClearInputs();
            }
            else
            {
                SetResultText("Update failed! Please try again.", Color.Red);
            }
        }

        private void SetResultText(string msg, Color color)
        {
            lblWarning.Text = msg;
            lblWarning.ForeColor = color;
        }

        private void ClearInputs()
        {
            txtOldPassword.Clear();
            txtOwnName.Clear();
            txtNewPassword.Clear();
            lblMention.Text = "";
        }
    }
}