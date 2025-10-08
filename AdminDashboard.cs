using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShopManagementSystem
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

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
            this.Hide();                        // hide current form (optional)
        }

        private void btnCustomerManagement_Click(object sender, EventArgs e)
        {
            CustomerForm cf = new CustomerForm(); // create object of ProductForm
            cf.Show();                          // show product form
            this.Hide();                        // hide current form (optional)
        }

        private void btnAddNewCashier_Click(object sender, EventArgs e)
        {
            AddNewCashierForm ancf = new AddNewCashierForm(); // create object of ProductForm
            ancf.Show();                          // show product form
            this.Hide();
        }
    }
}
