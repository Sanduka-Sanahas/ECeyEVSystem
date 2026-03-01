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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ECeyEVSystem
{
    public partial class OrderForm : Form
    {
        private string receivedCustomerID;
        decimal TotalAmount;
        // Creates the order form.
        public OrderForm()
        {
            InitializeComponent();
        }
        // Creates the order form and receives IDs from previous steps.
        public OrderForm(string orderID, string customerID,string modelID)
        {
            InitializeComponent();
           receivedCustomerID = customerID;
            
        }
        // Loads received values into controls when the form opens.
        private void OrderForm_Load(object sender, EventArgs e)
        {
            txtCustomerID.Text = receivedCustomerID;

          

            txtCustomerID.ReadOnly = true;
    
        }
       
        // Adds a new order and opens the vehicle model form.
        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "INSERT INTO Orders (CustomerID,OrderDate, CompletionDate,TotalAmount,OrderStatus) VALUES (@CustomerID,@orderdate,@date,@amount,@status)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = receivedCustomerID;
            cmd.Parameters.AddWithValue("@orderdate", dtpOrderDate.Value);
            cmd.Parameters.AddWithValue("@date", dtpCompletionDate.Value);
            cmd.Parameters.AddWithValue("@amount", SqlDbType.Decimal).Value=TotalAmount;
            cmd.Parameters.AddWithValue("@status", cmbOrderStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Order Added Successfully!");

            int OrderID = Convert.ToInt32 (txtOrderID.Text);
           
            // Open Vehicle model Form 
            VehicleModel vm = new VehicleModel (OrderID);
            vm.Show();
        }
        // Updates an existing order record.
        private void txtUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "UPDATE Orders SET OrderDate=@date, CustomerName=@name WHERE OrderID=@id";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", txtOrderID.Text);
            cmd.Parameters.AddWithValue("@date", dtpOrderDate.Value);
            cmd.Parameters.AddWithValue("@amount", txtTotalAmount.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Order Updated Successfully!");
        }
        // Deletes an order record by order ID.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "DELETE FROM Orders WHERE OrderID=@id";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", txtOrderID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Order Deleted Successfully!");

        }
   
    }
}
