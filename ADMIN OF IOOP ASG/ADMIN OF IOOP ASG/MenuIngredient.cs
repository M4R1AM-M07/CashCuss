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
    public class MenuIngredient
    {
        private string menuIngredientID;
        private string menuID;
        private string ingredientID;
        private int unit; // 对应数据库的 Unit 列（克数 gram）

        private static string connString = ConfigurationManager.ConnectionStrings["myCS"].ToString();

        public string MenuIngredientID { get { return menuIngredientID; } set { menuIngredientID = value; } }
        public string MenuID { get { return menuID; } set { menuID = value; } }
        public string IngredientID { get { return ingredientID; } set { ingredientID = value; } }
        public int Unit { get { return unit; } set { unit = value; } }

        public MenuIngredient() { }

        public MenuIngredient(string id, string menuId, string ingredientId, int unit)
        {
            this.menuIngredientID = id;
            this.menuID = menuId;
            this.ingredientID = ingredientId;
            this.unit = unit;
        }

        // 获取 Mapping 数据（匹配数据库 Unit 列名）
        public static DataTable GetAllMappings()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            string query = @"SELECT mi.MenuIngredientID, mi.MenuID, m.DishName, 
                             mi.IngredientID, i.IngredientName, mi.Unit 
                             FROM MenuIngredient mi
                             LEFT JOIN [Menu] m ON mi.MenuID = m.MenuID
                             LEFT JOIN Ingredient i ON mi.IngredientID = i.IngredientID";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();
            return dt;
        }

        public static bool IsExists(string id)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM MenuIngredient WHERE MenuIngredientID = @id", con);
            cmd.Parameters.AddWithValue("@id", id);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();

            return count > 0;
        }

        public static bool IsDuplicateMapping(string menuId, string ingredientId)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM MenuIngredient WHERE MenuID = @mId AND IngredientID = @iId", con);
            cmd.Parameters.AddWithValue("@mId", menuId);
            cmd.Parameters.AddWithValue("@iId", ingredientId);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();

            return count > 0;
        }

        // 插入 Unit 列
        public bool AddMapping()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("INSERT INTO MenuIngredient (MenuIngredientID, MenuID, IngredientID, Unit) VALUES (@id, @mId, @iId, @unit)", con);
            cmd.Parameters.AddWithValue("@id", this.menuIngredientID);
            cmd.Parameters.AddWithValue("@mId", this.menuID);
            cmd.Parameters.AddWithValue("@iId", this.ingredientID);
            cmd.Parameters.AddWithValue("@unit", this.unit);

            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows > 0;
        }

        // 更新 Unit 列
        public bool UpdateMapping()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("UPDATE MenuIngredient SET MenuID = @mId, IngredientID = @iId, Unit = @unit WHERE MenuIngredientID = @id", con);
            cmd.Parameters.AddWithValue("@id", this.menuIngredientID);
            cmd.Parameters.AddWithValue("@mId", this.menuID);
            cmd.Parameters.AddWithValue("@iId", this.ingredientID);
            cmd.Parameters.AddWithValue("@unit", this.unit);

            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows > 0;
        }

        public static bool RemoveMapping(string id)
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();

            SqlCommand cmd = new SqlCommand("DELETE FROM MenuIngredient WHERE MenuIngredientID = @id", con);
            cmd.Parameters.AddWithValue("@id", id);

            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows > 0;
        }
    }
}
