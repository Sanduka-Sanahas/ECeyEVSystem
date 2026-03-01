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
    public partial class LogisticForm : Form
    {
        string receivedOrderID;
        // Creates the logistics form for manual data entry.
        public LogisticForm()
        {
            InitializeComponent();
        }
        // Creates the logistics form and preloads the order ID.
        public LogisticForm(string orderID)
        {
            InitializeComponent();
            receivedOrderID = orderID;
        }
        // Runs when the form loads to prepare fields and dropdown values.
        private void LogisticForm_Load(object sender, EventArgs e)
        {
            txtOrderID.Text = receivedOrderID;
            txtOrderID.ReadOnly = true;

            cmbLogisticStatus.Items.Add("Pending");
            cmbLogisticStatus.Items.Add("Dispatched");
            cmbLogisticStatus.Items.Add("Delivered");

            AutoGenerateLogisticID();
        }
        // Generates the next logistics ID from the database.
        private void AutoGenerateLogisticID()
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(LogisticID),0)+1 FROM Logistic", con);
            txtLogisticsID.Text = cmd.ExecuteScalar().ToString();
            txtLogisticsID.ReadOnly = true;

            con.Close();
        }
        // Saves logistics details for the selected order.
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbTransportMethod.Text == "" ||
                cmbDestination.Text == "" ||
                cmbLogisticStatus.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "INSERT INTO Logistic VALUES (@lid,@oid,@method,@dest,@status,@date)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@lid", txtLogisticsID.Text);
            cmd.Parameters.AddWithValue("@oid", txtOrderID.Text);
            cmd.Parameters.AddWithValue("@method", cmbTransportMethod.Text);
            cmd.Parameters.AddWithValue("@dest", cmbDestination.Text);
            cmd.Parameters.AddWithValue("@status", cmbLogisticStatus.Text);
            cmd.Parameters.AddWithValue("@date", dtpDispatchDate.Value);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Logistic Saved Successfully!");

            //  Open Main Menu
            MainMenu mm = new MainMenu();
            mm.Show();
            this.Hide();
        }
        // Resets logistics input controls to default values.
        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbTransportMethod.SelectedIndex = -1;
            cmbDestination.SelectedIndex = -1;
            cmbLogisticStatus.SelectedIndex = -1;
            dtpDispatchDate.Value = DateTime.Now;
        }
    }
}
