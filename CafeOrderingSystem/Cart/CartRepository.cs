using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;

namespace CafeOrderingSystem.Cart
{
    public class CartRepository
    {
        string dbconn = "Server=.\\SQLEXPRESS;Database=CafeOrderingSystem;Integrated Security=True;TrustServerCertificate=True;";

        public bool SaveCartItem(CartModel item)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "INSERT INTO Cart (FoodName, FoodPrice, Quantity) VALUES (@FoodName, @FoodPrice, @Quantity)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FoodName", item.FOODNAME);
                    cmd.Parameters.AddWithValue("@FoodPrice", item.FOODPRICE);
                    cmd.Parameters.AddWithValue("@Quantity", item.FOODSTOCK);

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
                using StreamWriter file = new StreamWriter("cartlog.txt", true);
                file.WriteLine("Error occurred while saving cart item: " + ex.Message);
            }

            return false;
        }

        public void SaveCart(List<CartModel> cart)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM Cart";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.ExecuteNonQuery();

                    foreach (CartModel item in cart)
                    {
                        string query = "INSERT INTO Cart (FoodName, FoodPrice, Quantity) VALUES (@FoodName, @FoodPrice, @Quantity)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@FoodName", item.FOODNAME);
                        cmd.Parameters.AddWithValue("@FoodPrice", item.FOODPRICE);
                        cmd.Parameters.AddWithValue("@Quantity", item.FOODSTOCK);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("cartlog.txt", true);
                file.WriteLine("Error occurred while saving cart: " + ex.Message);
            }
        }

        public List<CartModel> LoadCart()
        {
            List<CartModel> cart = new List<CartModel>();

            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "SELECT FoodName, FoodPrice, Quantity FROM Cart";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string name = reader["FoodName"].ToString();
                        int price = Convert.ToInt32(reader["FoodPrice"]);
                        int quantity = Convert.ToInt32(reader["Quantity"]);

                        CartModel item = new CartModel(name, price, quantity);
                        cart.Add(item);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("cartlog.txt", true);
                file.WriteLine("Error occurred while retrieving cart: " + ex.Message);
            }

            return cart;
        }

        public bool DeleteCartItem(string name)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "DELETE FROM Cart WHERE FoodName = @FoodName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FoodName", name);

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
                using StreamWriter file = new StreamWriter("cartlog.txt", true);
                file.WriteLine("Error occurred while deleting cart item: " + ex.Message);
            }

            return false;
        }
    }
}
