using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace manager_ioop
{
    internal class Profile
    {
        private string userId;
        private string newPassword;

        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());

        public Profile(string id, string pwd)
        {
            userId = id;
            newPassword = pwd;
        }

        public string updatePassword()
        {
            string status;
            try
            {
                con.Open();

                
                SqlCommand cmd = new SqlCommand("UPDATE Users SET Password = @pwd WHERE UserID = @id", con);

                cmd.Parameters.AddWithValue("@pwd", newPassword);
                cmd.Parameters.AddWithValue("@id", userId);

              
                int i = cmd.ExecuteNonQuery();

                if (i != 0)
                    status = "Password Updated Successfully! Please remember your new password.";
                else
                    status = "Update failed. User ID not found.";
            }
            catch (Exception ex)
            {
                status = "Database Error: " + ex.Message;
            }
            finally
            {
                con.Close();
            }

            return status;
        }
    }
}
    
