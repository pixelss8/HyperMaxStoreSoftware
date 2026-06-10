using System;
using System.Windows.Forms;

namespace HyperMaxStore
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            ApplyRole();
        }

        // This is the role-based access (NFR2 + UR5).
        private void ApplyRole()
        {
            lblWelcome.Text = "Welcome, " + Session.StaffName + "  (" + Session.StaffRole + ")";

            // hide all first
            btnProducts.Visible = false;
            btnSales.Visible = false;
            btnSuppliers.Visible = false;
            btnCustomers.Visible = false;
            btnStaff.Visible = false;
            btnReports.Visible = false;

            if (Session.StaffRole == "Manager")
            {
                btnProducts.Visible = true;
                btnSales.Visible = true;
                btnSuppliers.Visible = true;
                btnCustomers.Visible = true;
                btnStaff.Visible = true;
                btnReports.Visible = true;
            }
            else if (Session.StaffRole == "Sales Staff")
            {
                btnSales.Visible = true;
                btnProducts.Visible = true;
            }
            else if (Session.StaffRole == "Stock Clerk")
            {
                btnProducts.Visible = true;
                btnSuppliers.Visible = true;
            }
        }

        private void btnProducts_Click(object sender, EventArgs e) { new ProductsForm().ShowDialog(); }
        private void btnSales_Click(object sender, EventArgs e) { new SalesForm().ShowDialog(); }
        private void btnSuppliers_Click(object sender, EventArgs e) { new SuppliersForm().ShowDialog(); }
        private void btnCustomers_Click(object sender, EventArgs e) { new CustomersForm().ShowDialog(); }
        private void btnStaff_Click(object sender, EventArgs e) { new StaffForm().ShowDialog(); }
        private void btnReports_Click(object sender, EventArgs e) { new ReportsForm().ShowDialog(); }
        private void btnLogout_Click(object sender, EventArgs e) { this.Close(); }
    }
}