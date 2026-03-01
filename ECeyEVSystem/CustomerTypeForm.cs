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
    public partial class CustomerType : Form
    {
        // Creates the customer type selection form.
        public CustomerType()
        {
            InitializeComponent();
        }
        // Opens the next form based on the selected customer type.
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (rbCompany.Checked)
            {
                // Open Company Form
                AutomotiveCompanyForm f = new AutomotiveCompanyForm();
                f.Show();
            }
            else if (rbPrivate.Checked)
            {
                // Open Private Buyer Form
                PrivateBuyerForm f = new PrivateBuyerForm();
                f.Show();
            }
            else
            {
                MessageBox.Show("Please Select Customer Type");
            }
        }
    }
}
