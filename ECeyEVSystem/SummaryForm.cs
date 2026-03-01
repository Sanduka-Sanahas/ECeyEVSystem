using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECeyEVSystem
{
    public partial class SummaryForm : Form
    {
        // Public propeties to receive value
        public string CustomerID { get; set; }
        public string OrderID { get; set; }
        public string   Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }

        // Creates the summary form.
        public SummaryForm()
        {
            InitializeComponent();
        }

        // Fills summary fields when the form loads.
        private void SummaryForm_Load(object sender, EventArgs e)
        {
            // Display values in labels at runtime
            txtCustomerID.Text = CustomerID;
            txtOrderID.Text = OrderID;
            txtQuantity.Text = Quantity;
            txtTotalAmount.Text = TotalAmount.ToString();
            txtPaidAmount.Text = PaidAmount.ToString();

            decimal remainingAmount = TotalAmount - PaidAmount;
            lblRemainingAmount.Text = remainingAmount.ToString();

        }
        // Shows completion message and closes the application.
        private void btnClose_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Order Process Completed Successfully!");
            Application.Exit();   // Close entire program
        }    
    }
}
