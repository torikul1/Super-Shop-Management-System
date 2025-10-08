using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SuperShopManagementSystem
{
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
            LoadCustomers();
        }
        private void LoadCustomers()
        {
            customerGridView.DataSource = DatabaseHelper.GetAllCustomers();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtCategory_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            DatabaseHelper.AddCustomer(txtCustomerName.Text, txtPhoneNumber.Text, txtEmail.Text, txtAddress.Text);
            MessageBox.Show("Customer Added Successfully!");
            LoadCustomers();
            ClearForm();


        }

        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerID.Text))
            {
                MessageBox.Show("Please select a customer to update.");
                return;
            }

            DatabaseHelper.UpdateCustomer(
                Convert.ToInt32(txtCustomerID.Text),
                txtCustomerName.Text,
                txtPhoneNumber.Text,
                txtEmail.Text,
                txtAddress.Text
            );

            MessageBox.Show("Customer Updated Successfully!");
            LoadCustomers();
            ClearForm();
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerID.Text))
            {
                MessageBox.Show("Please select a customer to delete.");
                return;
            }

            DatabaseHelper.DeleteCustomer(Convert.ToInt32(txtCustomerID.Text));
            MessageBox.Show("Customer Deleted Successfully!");
            LoadCustomers();
            ClearForm();
        }




        private void ClearForm()
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }

        private void customerGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = customerGridView.Rows[e.RowIndex];
                txtCustomerID.Text = row.Cells["CustomerID"].Value.ToString();
                txtCustomerName.Text = row.Cells["Name"].Value.ToString();
                txtPhoneNumber.Text = row.Cells["Phone"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
            }
        }

        private void btnProductManagement_Click(object sender, EventArgs e)
        {
            ProductForm pf = new ProductForm(); // create object of ProductForm
            pf.Show();                          // show product form
            this.Hide();                        // hide current form (optional)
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

        private void btnAddNewCashier_Click(object sender, EventArgs e)
        {
            AddNewCashierForm ancf = new AddNewCashierForm(); // create object of ProductForm
            ancf.Show();                          // show product form
            this.Hide();
        }
    }
}
