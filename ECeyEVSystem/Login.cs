using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECeyEVSystem
{
    public partial class Login : Form
    {
        // Creates the login form and initializes controls.
        public Login()
        {
            InitializeComponent();
        }
        // Validates login credentials and opens the main menu on success.
        private void btnLogin_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=localhost\\MSSQLSERVER03;Initial Catalog=EceyEVSDB;Integrated Security=True; TrustServerCertificate=True");
            conn.Open();
            {
                string query = "SELECT COUNT (*)FROM Login WHERE Username=@u AND Password=@p";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u",txtUsername.Text);
                cmd.Parameters.AddWithValue("@p",txtPassword.Text);

                int count =(int)cmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Login Successful");
                    MainMenu f = new MainMenu();
                    f.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Login Details");
                }
            }
        }
        // Clears the username and password input fields.
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }
    }
}
