using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace ADMIN_OF_IOOP_ASG
{
    public class Ingredient
    {
        private string ingredientID;
        private string ingredientName;

        private static string connString = ConfigurationManager.ConnectionStrings["myCS"].ToString();

        public string IngredientID { get { return ingredientID; } set { ingredientID = value; } }
        public string IngredientName { get { return ingredientName; } set { ingredientName = value; } }

        public Ingredient() { }

        public Ingredient(string id, string name)
        {
            this.ingredientID = id;
            this.ingredientName = name;
        }

        public static bool IsExists(string id)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Ingredient WHERE IngredientID = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return count > 0;
        }

        // check IngredientID is using in MenuIngredient or not
        public static bool IsIngredientUsedInMenuIngredient(string ingredientId)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM MenuIngredient WHERE IngredientID = @id", con);
            cmd.Parameters.AddWithValue("@id", ingredientId);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return count > 0;
        }

        public bool AddIngredient()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Ingredient (IngredientID, IngredientName, CurrentStockQuantity, MinStockLevel) VALUES (@id, @name, 0, 0)", con);
            cmd.Parameters.AddWithValue("@id", this.ingredientID);
            cmd.Parameters.AddWithValue("@name", this.ingredientName);
            int rows = cmd.ExecuteNonQuery();
            con.Close();
            return rows > 0;
        }

        public static bool RemoveIngredient(string id)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Ingredient WHERE IngredientID = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            int rows = cmd.ExecuteNonQuery();
            con.Close();
            return rows > 0;
        }

        public static List<string> GetAllIngredientDisplay()
        {
            List<string> list = new List<string>();
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT IngredientID, IngredientName FROM Ingredient", con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(dr["IngredientID"].ToString() + " - " + dr["IngredientName"].ToString());
            }
            dr.Close();
            con.Close();
            return list;
        }
    }
}