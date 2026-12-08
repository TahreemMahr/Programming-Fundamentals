using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;

namespace CafeOrderingSystem.Customers
{
    public class CustomerRepository
    {
        string dbconn = "Server=.\\SQLEXPRESS;Database=CafeOrderingSystem;Integrated Security=True;TrustServerCertificate=True;";

        public bool SaveCustomer(CustomerModel customer)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "INSERT INTO Customers (CustomerId, CustomerName, CustomerPhoneNo, CustomerAddress) VALUES (@CustomerId, @CustomerName, @CustomerPhoneNo, @CustomerAddress)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerId", customer.Customerid);
                    cmd.Parameters.AddWithValue("@CustomerName", customer.CustomerName);
                    cmd.Parameters.AddWithValue("@CustomerPhoneNo", customer.CustomerPhoneNo);
                    cmd.Parameters.AddWithValue("@CustomerAddress", customer.CustomerAddress);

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
                using StreamWriter file = new StreamWriter("customerlog.txt", true);
                file.WriteLine("Error occurred while saving customer: " + ex.Message);
            }

            return false;
        }

        public void SaveCustomers(List<CustomerModel> customers)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM Customers";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.ExecuteNonQuery();

                    foreach (CustomerModel customer in customers)
                    {
                        string query = "INSERT INTO Customers (CustomerId, CustomerName, CustomerPhoneNo, CustomerAddress) VALUES (@CustomerId, @CustomerName, @CustomerPhoneNo, @CustomerAddress)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@CustomerId", customer.Customerid);
                        cmd.Parameters.AddWithValue("@CustomerName", customer.CustomerName);
                        cmd.Parameters.AddWithValue("@CustomerPhoneNo", customer.CustomerPhoneNo);
                        cmd.Parameters.AddWithValue("@CustomerAddress", customer.CustomerAddress);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("customerlog.txt", true);
                file.WriteLine("Error occurred while saving customers: " + ex.Message);
            }
        }

        public List<CustomerModel> LoadCustomers()
        {
            List<CustomerModel> customers = new List<CustomerModel>();

            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "SELECT CustomerId, CustomerName, CustomerPhoneNo, CustomerAddress FROM Customers";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        CustomerModel customer = new CustomerModel
                        {
                            Customerid = Convert.ToInt32(reader["CustomerId"]),
                            CustomerName = reader["CustomerName"].ToString(),
                            CustomerPhoneNo = reader["CustomerPhoneNo"].ToString(),
                            CustomerAddress = reader["CustomerAddress"].ToString()
                        };

                        customers.Add(customer);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("customerlog.txt", true);
                file.WriteLine("Error occurred while retrieving customers: " + ex.Message);
            }

            return customers;
        }

        public CustomerModel GetCustomerById(int customerId)
        {
            CustomerModel customer = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "SELECT CustomerId, CustomerName, CustomerPhoneNo, CustomerAddress FROM Customers WHERE CustomerId = @CustomerId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        customer = new CustomerModel
                        {
                            Customerid = Convert.ToInt32(reader["CustomerId"]),
                            CustomerName = reader["CustomerName"].ToString(),
                            CustomerPhoneNo = reader["CustomerPhoneNo"].ToString(),
                            CustomerAddress = reader["CustomerAddress"].ToString()
                        };
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                using StreamWriter file = new StreamWriter("customerlog.txt", true);
                file.WriteLine("Error occurred while retrieving customer: " + ex.Message);
            }

            return customer;
        }

        public bool DeleteCustomer(int customerId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(dbconn))
                {
                    string query = "DELETE FROM Customers WHERE CustomerId = @CustomerId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);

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
                using StreamWriter file = new StreamWriter("customerlog.txt", true);
                file.WriteLine("Error occurred while deleting customer: " + ex.Message);
            }

            return false;
        }
    }
}
