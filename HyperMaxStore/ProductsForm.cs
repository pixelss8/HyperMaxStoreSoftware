using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HyperMaxStore
{
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();
            cmbCategory.Items.AddRange(new object[] { "Snacks", "Beverages", "Dairy", "Bakery" });
            LoadSuppliers();
            LoadProducts();
            dtpExpiry.Enabled = false;
        }

        private void LoadSuppliers()
        {
            DataTable s = Db.GetTable("SELECT SupplierID, SupplierName FROM Suppliers ORDER BY SupplierName");
            cmbSupplier.DataSource = s;
            cmbSupplier.DisplayMember = "SupplierName";
            cmbSupplier.ValueMember = "SupplierID";
        }

        // JOIN so the grid shows the supplier NAME, not just the ID (across two tables)
        private void LoadProducts()
        {
            string sql =
                "SELECT p.ProductID, p.ProductName, p.Category, p.Price, " +
                "p.StockQuantity, p.ExpiryDate, s.SupplierName " +
                "FROM Products p JOIN Suppliers s ON p.SupplierID = s.SupplierID " +
                "ORDER BY p.ProductID";
            dgvProducts.DataSource = Db.GetTable(sql);
        }

        private void btnRefresh_Click(object sender, EventArgs e) { LoadProducts(); }
        private void btnBack_Click(object sender, EventArgs e) { this.Close(); }
        private void chkExpiry_CheckedChanged(object sender, EventArgs e) { dtpExpiry.Enabled = chkExpiry.Checked; }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // ----- C# validation layer (friendly errors before the DB) -----
            if (txtName.Text.Trim() == "")
            { MessageBox.Show("Product name cannot be empty."); return; }

            if (cmbCategory.SelectedIndex < 0)
            { MessageBox.Show("Please choose a category."); return; }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price <= 0)
            { MessageBox.Show("Price must be a number greater than 0."); return; }

            int stock;
            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0)
            { MessageBox.Show("Stock must be a whole number of 0 or more."); return; }

            if (cmbSupplier.SelectedValue == null)
            { MessageBox.Show("Please choose a supplier."); return; }

            object expiry = DBNull.Value;                       // NULL allowed
            if (chkExpiry.Checked) expiry = dtpExpiry.Value.Date;

            // ----- INSERT (this is DML for P3; parameters = M2 security) -----
            string sql =
                "INSERT INTO Products (ProductName, Category, Price, StockQuantity, ExpiryDate, SupplierID) " +
                "VALUES (@n, @c, @p, @s, @e, @sup)";
            try
            {
                Db.Execute(sql,
                    new SqlParameter("@n", txtName.Text.Trim()),
                    new SqlParameter("@c", cmbCategory.SelectedItem.ToString()),
                    new SqlParameter("@p", price),
                    new SqlParameter("@s", stock),
                    new SqlParameter("@e", expiry),
                    new SqlParameter("@sup", Convert.ToInt32(cmbSupplier.SelectedValue)));

                MessageBox.Show("Product added.");
                txtName.Clear(); txtPrice.Clear(); txtStock.Clear();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add product: " + ex.Message);
            }
        }
    }
}