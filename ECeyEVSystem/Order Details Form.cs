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
    public partial class OrderDetail : Form
    {
        int receivedOrderID;
        int receivedModelID;
        decimal receivedprice; // only for calculation

        // Creates the order detail form.
        public OrderDetail()
        {
            InitializeComponent();
        }
        // Creates the form with order/model data used for calculations.
        public OrderDetail(int orderID, int modelID, decimal price)
        {
            InitializeComponent();

            receivedOrderID = orderID;
            receivedModelID = modelID;
            receivedprice = price;

            txtOrderID.Text = receivedOrderID.ToString();
            txtModelID.Text = receivedModelID.ToString();

            txtOrderID.ReadOnly = true;
            txtModelID.ReadOnly = true;
        }
        // Recalculates subtotal whenever quantity input changes.
        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            int quantity;
   
            if (int.TryParse(txtQuantity.Text, out quantity))
            {
                txtSubtotal.Text = (quantity * receivedprice).ToString("");
            }
        }
        // Validates and saves a new order detail record.
        private void btnSave_Click(object sender, EventArgs e)
        {
            int quantity;
            decimal subtotal;

            // Validate Quantity
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0");
                return;
            }

            // Validate Subtotal
            if (!decimal.TryParse(txtSubtotal.Text, out subtotal))
            {
                MessageBox.Show("Invalid subtotal");
                return;
            }

            using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True"))
            {
                string query = @"INSERT INTO OrderDetail (OrderID, ModelID, Quantity, Subtotal) VALUES (@orderID, @modelID, @qty, @subtotal)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@orderID", SqlDbType.Int).Value = receivedOrderID;
                cmd.Parameters.Add("@modelID", SqlDbType.Int).Value = receivedModelID;
                cmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@subtotal", SqlDbType.Decimal).Value = subtotal;

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order Detail Saved Successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        // Validates and updates an existing order detail record.
        private void btnUpadate_Click(object sender, EventArgs e)
        {
            int detailID, quantity;
            decimal subtotal;

            if (!int.TryParse(txtOrderDetailID.Text, out detailID))
            {
                MessageBox.Show("Enter valid OrderDetailID");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0");
                return;
            }

            if (!decimal.TryParse(txtSubtotal.Text, out subtotal))
            {
                MessageBox.Show("Invalid subtotal");
                return;
            }

            using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True"))
            {
                string query = @"UPDATE OrderDetail  SET Quantity = @qty, Subtotal = @subtotal WHERE OrderDetailID = @detailID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@detailID", SqlDbType.Int).Value = detailID;
                cmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@subtotal", SqlDbType.Decimal).Value = subtotal;

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Updated Successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        // Deletes an order detail record after user confirmation.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int detailID;

            if (!int.TryParse(txtOrderDetailID.Text, out detailID))
            {
                MessageBox.Show("Enter valid OrderDetailID");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True"))
                {
                    string query = "DELETE FROM OrderDetail WHERE OrderDetailID = @detailID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.Add("@detailID", SqlDbType.Int).Value = detailID;

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record Deleted Successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
    }
}

