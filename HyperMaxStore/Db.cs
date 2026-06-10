using System.Data;
using System.Data.SqlClient;

namespace HyperMaxStore
{
    // One place for the database connection + two helper methods.
    public static class Db
    {
        // localhost + Windows Authentication.
        // (For SQL login instead: "Data Source=localhost;Initial Catalog=HyperMaxStoreDB;User ID=sa;Password=YourPass;")
        public const string ConnectionString =
    "Data Source=localhost\\SQLEXPRESS;Initial Catalog=HyperMaxStoreDB;Integrated Security=True;";

        // Runs a SELECT and returns a table (used to fill the grids).
        public static DataTable GetTable(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
                return dt;
            }
        }

        // Runs INSERT / UPDATE / DELETE and returns how many rows changed.
        public static int Execute(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}