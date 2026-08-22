using System;
using System.Collections.Generic;
using System.Data;
using System.Collections;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace manager_ioop
{


    internal class Ingredient
    {
        private string ingredientId;
        private string ingredientName;
        private int currentStock;
        private int minThreshold;

        static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["myCS"].ToString());

        public Ingredient(string id, string name, int stock, int min)
        {
            ingredientId = id;
            ingredientName = name;
            currentStock = stock;
            minThreshold = min;
        }

        public string addIngredient()
        {
            string status;
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO Ingredient (IngredientID, IngredientName, CurrentStockQuantity, MinStockLevel) VALUES (@id, @name, @stock, @min)", con);

                cmd.Parameters.AddWithValue("@id", ingredientId); //[cite: 12]
                cmd.Parameters.AddWithValue("@name", ingredientName);
                cmd.Parameters.AddWithValue("@stock", currentStock);
                cmd.Parameters.AddWithValue("@min", minThreshold);

                int i = cmd.ExecuteNonQuery();

                if (i != 0) //[cite: 12]
                    status = "Ingredient Added Successfully.";
                else
                    status = "Unable to add ingredient.";
            }
            catch (Exception ex)
            {
                status = "Database Error: " + ex.Message;
            }
            finally
            {
                con.Close();
            }

            return status; //[cite: 12]
        }


        public static DataTable viewAllIngredients()
        {
            DataTable dt = new DataTable();
            try
            {
                con.Open();
               
                SqlCommand cmd = new SqlCommand("SELECT IngredientID, IngredientName, CurrentStockQuantity, MinStockLevel FROM Ingredient", con);

                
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



        
        public static DataTable viewLowStock()
        {
            DataTable dt = new DataTable();
            try
            {
                con.Open();
               
                SqlCommand cmd = new SqlCommand("SELECT IngredientID, IngredientName, CurrentStockQuantity, MinStockLevel FROM Ingredient WHERE CurrentStockQuantity <= MinStockLevel", con);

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

        public string updateStock()
        {
            string status;
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Ingredient SET CurrentStockQuantity = @stock, MinStockLevel = @min WHERE IngredientID = @id", con);

                cmd.Parameters.AddWithValue("@id", ingredientId);
                cmd.Parameters.AddWithValue("@stock", currentStock);
                cmd.Parameters.AddWithValue("@min", minThreshold);

                int i = cmd.ExecuteNonQuery();

                if (i != 0)
                    status = "Stock Updated Successfully.";
                else
                    status = "Ingredient ID not found.";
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
    
