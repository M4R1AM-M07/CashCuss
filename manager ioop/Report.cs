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
    internal class Report
    {
        public static DataTable getSalesData(string month, string year, string category)
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());
            DataTable dt = new DataTable();

            try
            {
                con.Open();


                string query = @"SELECT o.OrderID, o.OrderDate, m.DishName, m.Category, od.Quantity, od.Subtotal
                                 FROM Orders o
                                 INNER JOIN OrderDetails od ON o.OrderID = od.OrderID
                                 INNER JOIN Menu m ON od.MenuID = m.MenuID
                                 WHERE 1=1 ";

                if (!string.IsNullOrEmpty(month)) query += " AND MONTH(o.OrderDate) = @month";
                if (!string.IsNullOrEmpty(year)) query += " AND YEAR(o.OrderDate) = @year";
                if (!string.IsNullOrEmpty(category)) query += " AND m.Category = @category";

                SqlCommand cmd = new SqlCommand(query, con);

                if (!string.IsNullOrEmpty(month)) cmd.Parameters.AddWithValue("@month", month);
                if (!string.IsNullOrEmpty(year)) cmd.Parameters.AddWithValue("@year", year);
                if (!string.IsNullOrEmpty(category)) cmd.Parameters.AddWithValue("@category", category);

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
    }
}
            

