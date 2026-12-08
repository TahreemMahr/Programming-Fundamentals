using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;

namespace CafeOrderingSystem.Products
{
    public class ProductRepository
    {
        string dbconn = "Server=.\\SQLEXPRESS;Database=CafeOrderingSystem;Integrated Security=True;TrustServerCertificate=True;";

        public bool SaveProduct(ProductModel product)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "INSERT INTO Products (FoodName, FoodPrice, FoodStock, FilterProduct, FoodCategory) VALUES (@FoodName, @FoodPrice, @FoodStock, @FilterProduct, @FoodCategory)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FoodName", product.FOODNAME);
                    cmd.Parameters.AddWithValue("@FoodPrice", product.FOODPRICE);
                    cmd.Parameters.AddWithValue("@FoodStock", product.FOODSTOCK);
                    cmd.Parameters.AddWithValue("@FilterProduct", product.FILTERPRODUCT);
                    cmd.Parameters.AddWithValue("@FoodCategory", product.FOODCATEGORY);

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
                using StreamWriter file = new StreamWriter("productlog.txt", true);
                file.WriteLine("Error occurred while saving product: " + ex.Message);
            }

            return false;
        }

        public void SaveProducts(List<ProductModel> products)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM Products";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.ExecuteNonQuery();

                    foreach (ProductModel product in products)
                    {
                        string query = "INSERT INTO Products (FoodName, FoodPrice, FoodStock, FilterProduct, FoodCategory) VALUES (@FoodName, @FoodPrice, @FoodStock, @FilterProduct, @FoodCategory)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@FoodName", product.FOODNAME);
                        cmd.Parameters.AddWithValue("@FoodPrice", product.FOODPRICE);
                        cmd.Parameters.AddWithValue("@FoodStock", product.FOODSTOCK);
                        cmd.Parameters.AddWithValue("@FilterProduct", product.FILTERPRODUCT);
                        cmd.Parameters.AddWithValue("@FoodCategory", product.FOODCATEGORY);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("productlog.txt", true);
                file.WriteLine("Error occurred while saving products: " + ex.Message);
            }
        }

        public List<ProductModel> LoadProducts()
        {
            List<ProductModel> products = new List<ProductModel>();

            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "SELECT FoodName, FoodPrice, FoodStock, FilterProduct, FoodCategory FROM Products";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string name = reader["FoodName"].ToString();
                        int price = Convert.ToInt32(reader["FoodPrice"]);
                        int stock = Convert.ToInt32(reader["FoodStock"]);
                        string filterproducts = reader["FilterProduct"].ToString();
                        string category = reader["FoodCategory"].ToString();

                        ProductModel product = new ProductModel(name, price, category, stock, filterproducts);
                        products.Add(product);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("productlog.txt", true);
                file.WriteLine("Error occurred while retrieving products: " + ex.Message);
            }

            return products;
        }

        public ProductModel GetProductByName(string name)
        {
            ProductModel product = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "SELECT FoodName, FoodPrice, FoodStock, FilterProduct, FoodCategory FROM Products WHERE FoodName = @FoodName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FoodName", name);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int price = Convert.ToInt32(reader["FoodPrice"]);
                        int stock = Convert.ToInt32(reader["FoodStock"]);
                        string filterproducts = reader["FilterProduct"].ToString();
                        string category = reader["FoodCategory"].ToString();

                        product = new ProductModel(name, price, category, stock, filterproducts);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("productlog.txt", true);
                file.WriteLine("Error occurred while retrieving product: " + ex.Message);
            }

            return product;
        }

        public bool DeleteProduct(string name)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "DELETE FROM Products WHERE FoodName = @FoodName";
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
                using StreamWriter file = new StreamWriter("productlog.txt", true);
                file.WriteLine("Error occurred while deleting product: " + ex.Message);
            }

            return false;
        }
    }
}
