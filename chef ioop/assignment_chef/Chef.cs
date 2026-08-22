using System;
using System.Data;
using System.Data.SqlClient;

namespace assignment_chef
{
    public class Chef
    {
        private readonly string _connectionString;

        public Chef(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable GetAllPendingOrders()
        {
            string sql = "SELECT OrderID, CustomerID, OrderDate, TotalCost, OrderStatus FROM Orders WHERE OrderStatus='Pending'";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool UpdateOrderStatus(string orderId, string newStatus)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                string sql = "UPDATE Orders SET OrderStatus=@status WHERE OrderID=@oid";
                SqlCommand cmd = new SqlCommand(sql, conn, tran);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@oid", orderId);
                cmd.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
        }

        public bool DeductIngredientStock(string orderId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                string stockSql = @"UPDATE Ingredient 
                                    SET CurrentStockQuantity = CurrentStockQuantity - mi.Quantity 
                                    FROM Ingredient i 
                                    INNER JOIN MenuIngredient mi ON i.IngredientID = mi.IngredientID 
                                    INNER JOIN OrderDetails od ON mi.MenuID = od.MenuID 
                                    WHERE od.OrderID=@oid";

                SqlCommand cmd = new SqlCommand(stockSql, conn, tran);
                cmd.Parameters.AddWithValue("@oid", orderId);
                cmd.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
        }

        public DataTable GetAllIngredientInventory()
        {
            string sql = "SELECT IngredientID,IngredientName,CurrentStockQuantity,MinStockLevel FROM Ingredient";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetOrderDishes(string orderId)
        {
            string sql = @"SELECT od.MenuID,m.DishName,od.Quantity,od.Subtotal 
                           FROM OrderDetails od 
                           JOIN Menu m ON od.MenuID = m.MenuID 
                           WHERE od.OrderID = @oid";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@oid", orderId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
