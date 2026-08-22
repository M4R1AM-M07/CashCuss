using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Flavor_Crave_System___Chef_Dashboard
{
    public partial class UpdateProfileForm : Form
    {
        public string CurrentUserID { get; set; }

        public UpdateProfileForm()
        {
            InitializeComponent();
        }

        private void UpdateProfileForm_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentUserID)) return;

            string sql = "SELECT UserID,LoginID FROM Users WHERE UserID=@uid";
            SqlParameter p1 = new SqlParameter("@uid", CurrentUserID);
            DataTable dt = DatabaseHelper.ExecuteQuery(sql);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtUserID.Text = row["UserID"].ToString();
                txtLoginID.Text = row["LoginID"].ToString();
            }
        }

        private void btnConfirmUpdate_Click(object sender, EventArgs e)
        {
            string newPwd = txtNewPassword.Text.Trim();
            string confirmPwd = txtConfirmPassword.Text.Trim();

            if (newPwd != confirmPwd)
            {
                MessageBox.Show("New password and confirm password do not match");
                return;
            }
            if (string.IsNullOrWhiteSpace(newPwd))
            {
                MessageBox.Show("Password cannot be empty");
                return;
            }

            string updateSql = "UPDATE Users SET Password=@pwd WHERE UserID=@uid";
            SqlParameter[] paras =
            {
                new SqlParameter("@pwd", newPwd),
                new SqlParameter("@uid", CurrentUserID)
            };

            int affected = DatabaseHelper.ExecuteNonQueryParam(updateSql, paras);
            if (affected > 0)
            {
                MessageBox.Show("Password updated successfully");
                this.Close();
            }
            else
            {
                MessageBox.Show("Update failed");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
