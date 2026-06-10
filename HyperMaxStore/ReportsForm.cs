using System;
using System.Windows.Forms;

namespace HyperMaxStore
{
    public partial class ReportsForm : Form
    {
        public ReportsForm() { InitializeComponent(); }

        // UR3: products that expire within the next 7 days
        private void btnExpiry_Click(object sender, EventArgs e)
        {
            string sql =
                "SELECT ProductID, ProductName, Category, ExpiryDate, StockQuantity " +
                "FROM Products " +
                "WHERE ExpiryDate IS NOT NULL " +
                "AND ExpiryDate BETWEEN CAST(GETDATE() AS DATE) AND DATEADD(DAY, 7, CAST(GETDATE() AS DATE)) " +
                "ORDER BY ExpiryDate";
            dgvReport.DataSource = Db.GetTable(sql);
        }

        // UR4 part 1: which category makes the most money
        private void btnByCategory_Click(object sender, EventArgs e)
        {
            string sql =
                "SELECT p.Category, COUNT(*) AS NumberOfSales, SUM(s.Quantity) AS UnitsSold, " +
                "SUM(s.TotalAmount) AS Revenue " +
                "FROM Sales s JOIN Products p ON s.ProductID = p.ProductID " +
                "GROUP BY p.Category ORDER BY Revenue DESC";
            dgvReport.DataSource = Db.GetTable(sql);
        }

        // UR4 part 2: which staff member sells the most
        private void btnByStaff_Click(object sender, EventArgs e)
        {
            string sql =
                "SELECT st.StaffName, COUNT(*) AS NumberOfSales, SUM(s.TotalAmount) AS Revenue " +
                "FROM Sales s JOIN Staff st ON s.StaffID = st.StaffID " +
                "GROUP BY st.StaffName ORDER BY Revenue DESC";
            dgvReport.DataSource = Db.GetTable(sql);
        }

        // Stock management: products running low
        private void btnLowStock_Click(object sender, EventArgs e)
        {
            string sql =
                "SELECT ProductID, ProductName, Category, StockQuantity " +
                "FROM Products WHERE StockQuantity < 60 ORDER BY StockQuantity";
            dgvReport.DataSource = Db.GetTable(sql);
        }

        private void btnBack_Click(object sender, EventArgs e) { this.Close(); }
    }
}