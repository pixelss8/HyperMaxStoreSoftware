using System;
using System.Windows.Forms;
namespace HyperMaxStore
{
    public partial class StaffForm : Form
    {
        public StaffForm() { InitializeComponent(); LoadData(); }
        private void LoadData()
        { dgvData.DataSource = Db.GetTable("SELECT StaffID, StaffName, StaffRole, ContactNumber, HireDate FROM Staff ORDER BY StaffID"); }
        private void btnRefresh_Click(object sender, EventArgs e) { LoadData(); }
        private void btnBack_Click(object sender, EventArgs e) { this.Close(); }
    }
}