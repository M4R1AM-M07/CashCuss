using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace manager_ioop
{
    internal class Menu
    {
        private string menuId;
        private decimal price;
        private int availability;

       
        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());

        
        public Menu(string id, decimal p, int avail)
        {
            menuId = id;
            price = p;
            availability = avail;
        }

        
        public static DataTable viewMenu()
        {
            DataTable dt = new DataTable();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MenuID, DishName, Category, Price, Availability FROM Menu", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Database Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }

       
        public string updateMenu()
        {
            string status;
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Menu SET Price = @price, Availability = @avail WHERE MenuID = @id", con);

                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@avail", availability);
                cmd.Parameters.AddWithValue("@id", menuId);

                int i = cmd.ExecuteNonQuery();
                if (i != 0)
                    status = "Menu Updated Successfully.";
                else
                    status = "Menu ID not found.";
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

        
        

        public static string addMenu(string id, string name, string cat, decimal price, int avail)
        {
            string status;
            SqlConnection dbCon = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());
            try
            {
                dbCon.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Menu (MenuID, DishName, Category, Price, Availability) VALUES (@id, @name, @cat, @price, @avail)", dbCon);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@cat", cat);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@avail", avail);

                cmd.ExecuteNonQuery();
                status = "Menu Added Successfully!";
            }
            catch (Exception ex)
            {
                status = "Database Error: " + ex.Message;
            }
            finally
            {
                dbCon.Close();
            }
            return status;
        }

        
        public static string removeMenu(string id)
        {
            string status;
            SqlConnection dbCon = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());
            try
            {
                dbCon.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Menu WHERE MenuID = @id", dbCon);
                cmd.Parameters.AddWithValue("@id", id);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                    status = "Menu Removed Successfully!";
                else
                    status = "Menu ID not found.";
            }
            catch (Exception ex)
            {
                status = "Database Error: " + ex.Message;
            }
            finally
            {
                dbCon.Close();
            }
            return status;
        }
    }
}
    

