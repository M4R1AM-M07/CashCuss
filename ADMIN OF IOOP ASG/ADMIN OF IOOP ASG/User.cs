using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ADMIN_OF_IOOP_ASG
{
    public class User
    {
        private string userID;
        private string username;
        private string password;
        private string role;
        private decimal ewallet;

        private static string connString = ConfigurationManager.ConnectionStrings["myCS"].ToString();

        public string UserID
        {
            get { return userID; }
            set { userID = value; }
        }

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string Role
        {
            get { return role; }
            set { role = value; }
        }

        public decimal Ewallet
        {
            get { return ewallet; }
            set { ewallet = value; }
        }

        public User() { }

        public User(string id, string username, string password, string role)
        {
            this.userID = id;
            this.username = username;
            this.password = password;
            this.role = role;
            this.ewallet = 0;
        }

        public static DataTable GetAllUsers()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT UserID, Username, Password, Role, Ewallet FROM Users", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();
            return dt;
        }

        // check existing id
        public static bool IsUserIDExists(string id)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE UserID = @id", con);
            cmd.Parameters.AddWithValue("@id", id);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();
            return count > 0;
        }

        public bool AddUser()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("INSERT INTO Users (UserID, Username, Password, Role, Ewallet) VALUES (@id, @user, @pass, @role, 0)", con);
            cmd.Parameters.AddWithValue("@role", this.role);
            cmd.Parameters.AddWithValue("@id", this.userID);
            cmd.Parameters.AddWithValue("@user", this.username);
            cmd.Parameters.AddWithValue("@pass", this.password);

            int result = cmd.ExecuteNonQuery();

            con.Close();
            return result > 0;
        }

        public bool UpdateUser()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("UPDATE Users SET Username = @user, Password = @pass, Role = @role WHERE UserID = @id", con);
            cmd.Parameters.AddWithValue("@role", this.role);
            cmd.Parameters.AddWithValue("@user", this.username);
            cmd.Parameters.AddWithValue("@pass", this.password);
            cmd.Parameters.AddWithValue("@id", this.userID);

            int result = cmd.ExecuteNonQuery();

            con.Close();
            return result > 0;
        }

        public static bool RemoveUser(string id)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE UserID = @id", con);
            cmd.Parameters.AddWithValue("@id", id);

            int result = cmd.ExecuteNonQuery();

            con.Close();
            return result > 0;
        }
    }
}