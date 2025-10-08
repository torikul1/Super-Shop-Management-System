using System.Data;
using System.Data.SqlClient;

namespace SuperShopManagementSystem
{
    public class DatabaseHelper
    {
        // Connection string
        public static string connectionString = @"Server=.\SQLEXPRESS;Database=SuperShopDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            return conn;
        }

        // ✅ Add Product (ProductID auto-increment, so not included in INSERT)
        public static void AddProduct(string name, string category, int stockQty, decimal price)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Products (Name, Category, Price, StockQty) VALUES (@Name, @Category, @Price, @StockQty)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@StockQty", stockQty);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Update Product
        public static void UpdateProduct(int productId, string name, string category, int stockQty, decimal price)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Products SET Name=@Name, Category=@Category, Price=@Price, StockQty=@StockQty WHERE ProductID=@ProductID";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@StockQty", stockQty);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Delete Product
        public static void DeleteProduct(int productId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Products WHERE ProductID=@ProductID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Get All Products
        public static DataTable GetAllProducts()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Inside DatabaseHelper.cs
        public static void AddCustomer(string name, string phone, string email, string address)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Customers (Name, Phone, Email, Address, CreatedDate) " +
                               "VALUES (@Name, @Phone, @Email, @Address, GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Address", address);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        public static void UpdateCustomer(int customerId, string name, string phone, string email, string address)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Customers
                         SET Name=@Name, Phone=@Phone, Email=@Email, Address=@Address
                         WHERE CustomerID=@CustomerID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Address", address);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public static void DeleteCustomer(int customerId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Customers WHERE CustomerID=@CustomerID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        public static DataTable GetAllCustomers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT c.CustomerID, c.Name, c.Phone, c.Email, c.Address, 
                   c.CreatedDate, u.UserName AS CreatedByUser
            FROM Customers c
            LEFT JOIN Users u ON c.CreatedBy = u.UserID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }






    }
}
