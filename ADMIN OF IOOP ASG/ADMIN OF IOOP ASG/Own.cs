using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ADMIN_OF_IOOP_ASG
{
    public class UserProfile
    {
        private static string connString = ConfigurationManager.ConnectionStrings["myCS"].ToString();

        // validate Admin UserID, Current Password and Role
        public static bool ValidateAdminCredential(string userId, string currentPassword, out string currentUsername)
        {
            currentUsername = "";
            bool isValid = false;

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                // exists id，correct password, Role is admin
                string query = "SELECT Username FROM Users WHERE UserID = @id AND Password = @pw AND LOWER(Role) = 'admin'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.Parameters.AddWithValue("@pw", currentPassword);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        currentUsername = result.ToString();
                        isValid = true;
                    }
                }
            }
            return isValid;
        }

        // update Username or Password
        public static bool UpdateAdminProfile(string userId, string newUsername, string newPassword, out bool isUserUpdated, out bool isPwUpdated)
        {
            isUserUpdated = false;
            isPwUpdated = false;

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                //update two version
                if (!string.IsNullOrWhiteSpace(newUsername) && !string.IsNullOrWhiteSpace(newPassword))
                {
                    string query = "UPDATE Users SET Username = @u, Password = @p WHERE UserID = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", newUsername);
                        cmd.Parameters.AddWithValue("@p", newPassword);
                        cmd.Parameters.AddWithValue("@id", userId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            isUserUpdated = true;
                            isPwUpdated = true;
                        }
                    }
                }
                // update Username only
                else if (!string.IsNullOrWhiteSpace(newUsername))
                {
                    string query = "UPDATE Users SET Username = @u WHERE UserID = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", newUsername);
                        cmd.Parameters.AddWithValue("@id", userId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0) isUserUpdated = true;
                    }
                }
                // update Password only
                else if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    string query = "UPDATE Users SET Password = @p WHERE UserID = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@p", newPassword);
                        cmd.Parameters.AddWithValue("@id", userId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0) isPwUpdated = true;
                    }
                }
            }

            return isUserUpdated || isPwUpdated;
        }

        // Users data all show in DataGridView
        public static DataTable GetUserProfileById(string userId)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();
                string query = "SELECT UserID, Username, Password, Role, Ewallet FROM Users WHERE UserID = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", userId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}