using System;
using System.Data;
using System.Data.SqlClient;

namespace Flavor_Crave_System___Chef_Dashboard
{
    internal class DatabaseHelper
    {
        private static readonly string ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FlavorCraveManagementSystem;Integrated Security=True";

        public static DataTable ExecuteQuery(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        public static int ExecuteNonQuery(string sql)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ExecuteNonQueryParam(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool UpdateOrderAndDeductStock(string orderId, string newStatus)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string updateOrderSql = "UPDATE Orders SET OrderStatus=@status WHERE OrderID=@oid";
                        using (SqlCommand cmd1 = new SqlCommand(updateOrderSql, conn, tran))
                        {
                            cmd1.Parameters.AddWithValue("@status", newStatus);
                            cmd1.Parameters.AddWithValue("@oid", orderId);
                            cmd1.ExecuteNonQuery();
                        }

                        if (newStatus == "Completed")
                        {
                            string deductSql = @"
UPDATE ing
SET ing.CurrentStockQuantity = ing.CurrentStockQuantity - (mi.Quantity * od.Quantity)
FROM Ingredient ing
INNER JOIN MenuIngredient mi ON ing.IngredientID = mi.IngredientID
INNER JOIN OrderDetails od ON mi.MenuID = od.MenuID
WHERE od.OrderID=@oid
";
                            using (SqlCommand cmd2 = new SqlCommand(deductSql, conn, tran))
                            {
                                cmd2.Parameters.AddWithValue("@oid", orderId);
                                cmd2.ExecuteNonQuery();
                            }
                        }
                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        tran.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}
