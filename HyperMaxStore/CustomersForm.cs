using System;
using System.Windows.Forms;
namespace HyperMaxStore
{
    public partial class CustomersForm : Form
    {
        public CustomersForm() { InitializeComponent(); LoadData(); }
        private void LoadData()
        { dgvData.DataSource = Db.GetTable("SELECT CustomerID, CustomerName, Phone, Email, Address, JoinDate, LoyaltyPoints FROM Customers ORDER BY CustomerID"); }
        private void btnRefresh_Click(object sender, EventArgs e) { LoadData(); }
        private void btnBack_Click(object sender, EventArgs e) { this.Close(); }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }
    }
}