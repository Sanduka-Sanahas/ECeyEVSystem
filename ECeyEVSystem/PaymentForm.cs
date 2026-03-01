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
    public partial class PaymentForm : Form
    {
        private string receivedOrderID;
        // Creates the payment form.
        public PaymentForm()
        {
            InitializeComponent();
        }
        // Creates the payment form and preloads the order ID.
        public PaymentForm(string orderID)
        {
            InitializeComponent();
            receivedOrderID = orderID;
        }
        // Runs on form load to set dropdowns and auto-filled values.
        private void PaymentForm_Load(object sender, EventArgs e)
        {
            txtOrderID.Text = receivedOrderID;
            txtOrderID.ReadOnly = true;

            cmbPaymentStatus.Items.Add("Pending");
            cmbPaymentStatus.Items.Add("Completed");

            AutoGeneratePaymentID();
            LoadTotalAmount();
        }
        // Generates the next payment ID from the database.
        private void AutoGeneratePaymentID()
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(PaymentID),0)+1 FROM Payment", con);
            txtPaymentID.Text = cmd.ExecuteScalar().ToString();
            txtPaymentID.ReadOnly = true;

            con.Close();
        }
        // Loads total amount for the current order from order details.
        private void LoadTotalAmount()
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT SUM(Subtotal) FROM OrderDetail WHERE OrderID=@oid", con);
            cmd.Parameters.AddWithValue("@oid", txtOrderID.Text);

            object result = cmd.ExecuteScalar();

            if (result != DBNull.Value)
            {
                txtOrderID.Text = result.ToString();
            }
            else
            {
                txtOrderID.Text = "0";
            }

            txtOrderID.ReadOnly = true;
            con.Close();
        }
        // Recalculates due amount when payment amount changes.
        private void txtPaymentAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtPaymentAmount.Text == "") return;

            if (decimal.TryParse(txtTotalAmount.Text, out decimal total) &&
                decimal.TryParse(txtPaymentAmount.Text, out decimal paid))
            {
                txtDueAmount.Text = (total - paid).ToString();
            }
        }
        // Validates payment and saves it to the database.
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtTotalAmount.Text, out decimal total) ||
               !decimal.TryParse(txtPaymentAmount.Text, out decimal paid))
            {
                MessageBox.Show("Enter valid payment amount!");
                return;
            }

            if (paid < total * 0.5m)
            {
                MessageBox.Show("Payment must be at least 50% of Total Amount!");
                return;
            }

            decimal due = total - paid;

            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "INSERT INTO Payment VALUES (@pid,@oid,@total,@paid,@due,@pdate,@status)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@pid", txtPaymentID.Text);
            cmd.Parameters.AddWithValue("@oid", txtOrderID.Text);
            cmd.Parameters.AddWithValue("@total", total);
            cmd.Parameters.AddWithValue("@paid", paid);
            cmd.Parameters.AddWithValue("@due", due);
            cmd.Parameters.AddWithValue("@pdate", dtpPaymentDate.Value);
            cmd.Parameters.AddWithValue("@status", cmbPaymentStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Payment Saved Successfully!");

            //  Open Main Menu
            MainMenu mm = new MainMenu();
            mm.Show();
            this.Hide();
        }
        // Deletes a payment record by payment ID.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "DELETE FROM Payment WHERE PaymentID=@pid";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@pid", txtPaymentID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Payment Deleted Successfully!");
            AutoGeneratePaymentID();
        }
    }
}
