using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShopManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Check if user entered something
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password!");
                return;
            }

            // Use DatabaseHelper to get connection
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open(); // Open the connection

                    // SQL query to check user credentials
                    string query = "SELECT Role FROM Users WHERE Username=@username AND Password=@password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    object roleObj = cmd.ExecuteScalar(); // Execute query

                    if (roleObj != null)
                    {
                        string role = roleObj.ToString();
                        // MessageBox.Show("Login Successful! Role: " + role);
                        // Open dashboard based on role
                        if (role == "Admin")
                        {
                            AdminDashboard adminDash = new AdminDashboard();
                            adminDash.Show();
                        }
                        else if (role == "Cashier")
                        {
                            CashierDashboard cashierDash = new CashierDashboard();
                            cashierDash.Show();
                        }

                        this.Hide(); // Hide the login form
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }







        private void button1_Click(object sender, EventArgs e)
        {

        }



      
    }
}

