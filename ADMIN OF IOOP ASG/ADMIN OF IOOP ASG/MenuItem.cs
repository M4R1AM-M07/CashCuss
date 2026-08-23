using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace ADMIN_OF_IOOP_ASG
{
    public class MenuItem
    {
        private string menuID;
        private string dishName;
        private string category;

        private static string connString = ConfigurationManager.ConnectionStrings["myCS"].ToString();

        public string MenuID { get { return menuID; } set { menuID = value; } }
        public string DishName { get { return dishName; } set { dishName = value; } }
        public string Category { get { return category; } set { category = value; } }

        public MenuItem() { }

        public MenuItem(string id, string name, string cat)
        {
            this.menuID = id;
            this.dishName = name;
            this.category = cat;
        }

        public static bool IsExists(string id)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM [Menu] WHERE MenuID = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return count > 0;
        }

        // check MenuID is using in MenuIngredient or not
        public static bool IsMenuUsedInMenuIngredient(string menuId)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM MenuIngredient WHERE MenuID = @id", con);
            cmd.Parameters.AddWithValue("@id", menuId);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return count > 0;
        }

        public bool AddMenu()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO [Menu] (MenuID, DishName, Category, Price, Availability) VALUES (@id, @name, @cat, 0, 1)", con);
            cmd.Parameters.AddWithValue("@id", this.menuID);
            cmd.Parameters.AddWithValue("@name", this.dishName);
            cmd.Parameters.AddWithValue("@cat", this.category);
            int rows = cmd.ExecuteNonQuery();
            con.Close();
            return rows > 0;
        }

        public static bool RemoveMenu(string id)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM [Menu] WHERE MenuID = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();
            con.Close();
            return rows > 0;
        }

        public static List<string> GetAllMenuDisplay()
        {
            List<string> list = new List<string>();
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT MenuID, DishName, Category FROM [Menu]", con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(dr["MenuID"].ToString() + " - " + dr["DishName"].ToString() + " (" + dr["Category"].ToString() + ")");
            }
            dr.Close();
            con.Close();
            return list;
        }
    }
}