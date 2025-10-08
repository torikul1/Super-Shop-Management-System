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
    public partial class AddNewCashierForm : Form
    {
        public AddNewCashierForm()
        {
            InitializeComponent();
            LoadCashiers(); // Load data when form opens
        }
        // 🔹 Load all cashiers into DataGridView
        private void LoadCashiers()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT UserId, Name, Username, Password, Role FROM Users WHERE Role = 'Cashier'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtUserName.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Users (Name, Username, Password, Role) VALUES (@Name, @Username, @Password, 'Cashier')";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Username", txtUserName.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Cashier added successfully!");
                LoadCashiers(); // Refresh table
                ClearFields();
            }

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a cashier to remove.");
                return;
            }

            int userId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["UserId"].Value);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "DELETE FROM Users WHERE UserId=@UserId AND Role='Cashier'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Cashier removed successfully!");
                LoadCashiers();
            }

        }

        // 🔹 Clear input fields
        private void ClearFields()
        {
            txtName.Text = "";
            txtUserName.Text = "";
            txtPassword.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtName.Text = dataGridView1.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                txtUserName.Text = dataGridView1.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                txtPassword.Text = dataGridView1.Rows[e.RowIndex].Cells["Password"].Value.ToString();
            }
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
"Are you sure you want to logout?",
"Logout Confirmation",
MessageBoxButtons.YesNo,
MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }

        private void btnProductManagement_Click(object sender, EventArgs e)
        {
            ProductForm pf = new ProductForm(); // create object of ProductForm
            pf.Show();                          // show product form
            this.Hide();
        }

        private void btnCustomerManagement_Click(object sender, EventArgs e)
        {
            CustomerForm Cf = new CustomerForm(); // create object of ProductForm
            Cf.Show();                          // show product form
            this.Hide();
        }
    }
}
