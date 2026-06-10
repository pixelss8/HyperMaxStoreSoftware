using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HyperMaxStore
{
    public partial class LoginForm : Form
    {
        public LoginForm() { InitializeComponent(); }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (user == "" || pass == "")
            {
                MessageBox.Show("Please type your username and password.");
                return;
            }

            // Your Login_Infos column stores "username:password" (e.g. ahassan:user123)
            string login = user + ":" + pass;

            // Parameterised query = safe from SQL injection (M2 security point)
            DataTable dt = Db.GetTable(
                "SELECT StaffID, StaffName, StaffRole FROM Staff WHERE Login_Infos = @login",
                new SqlParameter("@login", login));

            if (dt.Rows.Count == 1)
            {
                Session.StaffID = Convert.ToInt32(dt.Rows[0]["StaffID"]);
                Session.StaffName = dt.Rows[0]["StaffName"].ToString();
                Session.StaffRole = dt.Rows[0]["StaffRole"].ToString();

                MainMenuForm menu = new MainMenuForm();
                this.Hide();
                menu.ShowDialog();
                this.Close(); // closing the menu closes the app
            }
            else
            {
                MessageBox.Show("Wrong username or password. Try again.");
            }
        }
    }
}