using System.Data.SqlClient;

namespace ECeyEVSystem
{
    public class DBHelper
    {
        // Replace server name, database, username & password as per your setup
        public static SqlConnection GetConnection()
        {
            string connectionString = "Server=LAPTOP-CS1FP3LM;Database=ECeyEVSystem;Trusted_Connection=True;";
            SqlConnection conn = new SqlConnection(connectionString);
            return conn;
        }
    }
}