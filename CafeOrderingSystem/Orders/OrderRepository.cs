using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;

namespace CafeOrderingSystem.Orders
{
    public class OrderRepository
    {
        string dbconn = "Server=.\\SQLEXPRESS;Database=CafeOrderingSystem;Integrated Security=True;TrustServerCertificate=True;";

        public bool SaveOrder(OrderModel order)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "INSERT INTO Orders (OrderId, CustomerId, ProductName, Quantity, TotalAmount) VALUES (@OrderId, @CustomerId, @ProductName, @Quantity, @TotalAmount)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@OrderId", order.OrderId);
                    cmd.Parameters.AddWithValue("@CustomerId", order.CustomerId);
                    cmd.Parameters.AddWithValue("@ProductName", order.ProductName);
                    cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                    cmd.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);

                    conn.Open();
                    int row = cmd.ExecuteNonQuery();

                    if (row > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("orderlog.txt", true);
                file.WriteLine("Error occurred while saving order: " + ex.Message);
            }

            return false;
        }

        public void SaveOrders(List<OrderModel> orders)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM Orders";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.ExecuteNonQuery();

                    foreach (OrderModel order in orders)
                    {
                        string query = "INSERT INTO Orders (OrderId, CustomerId, ProductName, Quantity, TotalAmount) VALUES (@OrderId, @CustomerId, @ProductName, @Quantity, @TotalAmount)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@OrderId", order.OrderId);
                        cmd.Parameters.AddWithValue("@CustomerId", order.CustomerId);
                        cmd.Parameters.AddWithValue("@ProductName", order.ProductName);
                        cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                        cmd.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("orderlog.txt", true);
                file.WriteLine("Error occurred while saving orders: " + ex.Message);
            }
        }

        public List<OrderModel> LoadOrders()
        {
            List<OrderModel> orders = new List<OrderModel>();

            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "SELECT OrderId, CustomerId, ProductName, Quantity, TotalAmount FROM Orders";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        OrderModel order = new OrderModel();
                        order.OrderId = Convert.ToInt32(reader["OrderId"]);
                        order.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                        order.ProductName = reader["ProductName"].ToString();
                        order.Quantity = Convert.ToInt32(reader["Quantity"]);
                        order.TotalAmount = Convert.ToDecimal(reader["TotalAmount"]);

                        orders.Add(order);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("orderlog.txt", true);
                file.WriteLine("Error occurred while retrieving orders: " + ex.Message);
            }

            return orders;
        }

        public bool DeleteOrder(int orderId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "DELETE FROM Orders WHERE OrderId = @OrderId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    conn.Open();
                    int row = cmd.ExecuteNonQuery();

                    if (row > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("orderlog.txt", true);
                file.WriteLine("Error occurred while deleting order: " + ex.Message);
            }

            return false;
        }
    }
}
