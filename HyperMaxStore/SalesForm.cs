using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HyperMaxStore
{
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
            LoadProductsCombo();
            LoadCustomersCombo();
            LoadSales();
        }

        private void LoadProductsCombo()
        {
            DataTable p = Db.GetTable("SELECT ProductID, ProductName FROM Products ORDER BY ProductName");
            cmbProduct.DataSource = p;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
        }

        private void LoadCustomersCombo()
        {
            DataTable c = Db.GetTable("SELECT CustomerID, CustomerName FROM Customers ORDER BY CustomerName");
            DataRow walk = c.NewRow();          // a "Walk-in" choice = no customer (NULL)
            walk["CustomerID"] = 0;
            walk["CustomerName"] = "— Walk-in (no customer) —";
            c.Rows.InsertAt(walk, 0);
            cmbCustomer.DataSource = c;
            cmbCustomer.DisplayMember = "CustomerName";
            cmbCustomer.ValueMember = "CustomerID";
        }

        // The 4-table JOIN: Sales + Staff + Customers + Products (P2 multi-table query)
        private void LoadSales()
        {
            string sql =
                "SELECT sa.SaleID, sa.SaleDate, st.StaffName, p.ProductName, p.Category, " +
                "ISNULL(c.CustomerName, 'Walk-in') AS Customer, " +
                "sa.Quantity, sa.UnitPrice, sa.TotalAmount " +
                "FROM Sales sa " +
                "JOIN Staff st ON sa.StaffID = st.StaffID " +
                "LEFT JOIN Customers c ON sa.CustomerID = c.CustomerID " +
                "JOIN Products p ON sa.ProductID = p.ProductID " +
                "ORDER BY sa.SaleDate DESC";
            dgvSales.DataSource = Db.GetTable(sql);
        }

        private void btnRefresh_Click(object sender, EventArgs e) { LoadSales(); }
        private void btnBack_Click(object sender, EventArgs e) { this.Close(); }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null)
            { MessageBox.Show("Please choose a product."); return; }

            int qty;
            if (!int.TryParse(txtQuantity.Text.Trim(), out qty) || qty <= 0)
            { MessageBox.Show("Quantity must be a whole number greater than 0."); return; }

            int productId = Convert.ToInt32(cmbProduct.SelectedValue);

            // read the current price + stock for that product
            DataTable pr = Db.GetTable(
                "SELECT Price, StockQuantity FROM Products WHERE ProductID = @id",
                new SqlParameter("@id", productId));
            decimal price = Convert.ToDecimal(pr.Rows[0]["Price"]);
            int stock = Convert.ToInt32(pr.Rows[0]["StockQuantity"]);

            if (qty > stock)
            { MessageBox.Show("Not enough stock. Only " + stock + " left."); return; }

            int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
            object customerParam = (customerId == 0) ? (object)DBNull.Value : customerId;

            // TRANSACTION: insert the sale AND drop the stock together.
            // If either fails, BOTH are undone (this is a maintenance/integrity point for M2).
            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        SqlCommand c1 = new SqlCommand(
                            "INSERT INTO Sales (StaffID, CustomerID, ProductID, Quantity, UnitPrice) " +
                            "VALUES (@staff, @cust, @prod, @qty, @price)", con, tx);
                        c1.Parameters.AddWithValue("@staff", Session.StaffID);   // who is logged in (FR5)
                        c1.Parameters.AddWithValue("@cust", customerParam);
                        c1.Parameters.AddWithValue("@prod", productId);
                        c1.Parameters.AddWithValue("@qty", qty);
                        c1.Parameters.AddWithValue("@price", price);
                        c1.ExecuteNonQuery();

                        SqlCommand c2 = new SqlCommand(
                            "UPDATE Products SET StockQuantity = StockQuantity - @qty WHERE ProductID = @prod",
                            con, tx);
                        c2.Parameters.AddWithValue("@qty", qty);                  // auto stock drop (FR3)
                        c2.Parameters.AddWithValue("@prod", productId);
                        c2.ExecuteNonQuery();

                        tx.Commit();
                        MessageBox.Show("Sale recorded by " + Session.StaffName + ".");
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        MessageBox.Show("Sale failed, nothing was saved: " + ex.Message);
                        return;
                    }
                }
            }

            txtQuantity.Clear();
            LoadSales();
            LoadProductsCombo();
        }
    }
}