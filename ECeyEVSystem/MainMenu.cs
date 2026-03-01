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
    public partial class MainMenu : Form
    {
        // Creates the main menu form.
        public MainMenu()
        {
            InitializeComponent();
        }
        // Opens the customer selection flow.
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            CustomerType c = new CustomerType();
            c.Show();
        }
        // Opens the order form.
        private void btnOrder_Click(object sender, EventArgs e)
        {
            OrderForm o = new OrderForm();
            o.Show();
        }
        // Opens the payment form.
        private void btnPayment_Click(object sender, EventArgs e)
        {
            PaymentForm p = new PaymentForm();
            p.Show();
        }
        // Opens the manufactured vehicle form.
        private void btnVehicle_Click(object sender, EventArgs e)
        {
            ManufacturedVehicle v = new ManufacturedVehicle();
            v.Show();
        }
        // Opens the logistics form.
        private void btnLogistics_Click(object sender, EventArgs e)
        {
            LogisticForm l = new LogisticForm();
            l.Show();
        }
        // Opens the summary form when user chooses to exit.
        private void btnExit_Click(object sender, EventArgs e)
        {
            SummaryForm summary = new SummaryForm();
            summary.Show();
        }
        // Opens the summary form and hides the main menu.
        private void btnSave_Click(object sender, EventArgs e)
        {
            SummaryForm sf = new SummaryForm();
            sf.Show();
            this.Hide();
        }
    }
}
