using System;
using System.Data;
using System.Windows.Forms;

namespace SuperShopManagementSystem
{
    public partial class ProductForm : Form
    {
        public ProductForm()
        {
            InitializeComponent();

            // Ensure events are wired even if Designer didn’t generate them
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // Make selection behavior predictable
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            LoadProducts();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            DataTable dt = DatabaseHelper.GetAllProducts();
            dataGridView1.DataSource = dt;

            // optional: auto size
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ---- Helpers ----
        private bool TryGetInputs(out string name, out string category, out int stockQty, out decimal price)
        {
            name = txtName.Text.Trim();
            category = txtCategory.Text.Trim();

            bool qtyOk = int.TryParse(txtStockQty.Text.Trim(), out stockQty);
            bool priceOk = decimal.TryParse(txtPrice.Text.Trim(), out price);

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Name and Category are required.");
                return false;
            }
            if (!qtyOk || stockQty < 0)
            {
                MessageBox.Show("StockQty must be a non-negative whole number.");
                return false;
            }
            if (!priceOk || price < 0)
            {
                MessageBox.Show("Price must be a non-negative number.");
                return false;
            }
            return true;
        }

        private int? GetSelectedProductId()
        {
            if (dataGridView1.CurrentRow != null &&
                dataGridView1.CurrentRow.Cells["ProductID"] != null &&
                dataGridView1.CurrentRow.Cells["ProductID"].Value != null)
            {
                return Convert.ToInt32(dataGridView1.CurrentRow.Cells["ProductID"].Value);
            }
            if (!string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                if (int.TryParse(txtProductID.Text, out int id)) return id;
            }
            return null;
        }

        private void ClearFields()
        {
            txtProductID.Clear();
            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
           //txtStockQty.Clear();
        }

        // ---- Events ----

        // Add
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryGetInputs(out string name, out string category, out int stockQty, out decimal price))
                    return;

                // ProductID is IDENTITY → not supplied on insert
                DatabaseHelper.AddProduct(name, category, stockQty, price);

                MessageBox.Show("Product added successfully!");
                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
        }

        // Update
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int? productId = GetSelectedProductId();
                if (productId == null)
                {
                    MessageBox.Show("Please select a product row first.");
                    return;
                }

                if (!TryGetInputs(out string name, out string category, out int stockQty, out decimal price))
                    return;

                DatabaseHelper.UpdateProduct(productId.Value, name, category, stockQty, price);

                MessageBox.Show("Product updated successfully!");
                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message);
            }
        }

        // Delete
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int? productId = GetSelectedProductId();
                if (productId == null)
                {
                    MessageBox.Show("Please select a product row first.");
                    return;
                }

                var confirm = MessageBox.Show("Delete this product?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteProduct(productId.Value);
                    MessageBox.Show("Product deleted successfully!");
                    LoadProducts();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting product: " + ex.Message);
            }
        }

        // Populate fields when a row is clicked
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];
            txtProductID.Text = row.Cells["ProductID"].Value?.ToString() ?? "";
            // txtName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
            txtCategory.Text = row.Cells["Category"].Value?.ToString() ?? "";
            txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
            txtStockQty.Text = row.Cells["StockQty"].Value?.ToString() ?? "";
            //txtBrand.Text = row.Cells["BrandName"].Value.ToString();
        }

        // If you accidentally left this in the designer, keep it empty
        private void txtCategory_TextChanged(object sender, EventArgs e) 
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
