using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECeyEVSystem
{
    public partial class AutomotiveCompanyForm : Form
    {
        // Creates the automotive company form and loads its controls.
        public AutomotiveCompanyForm()
        {
            InitializeComponent();
        }
        // Saves a new automotive company record to the database.
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == ""|| txtAddressLine1.Text==""|| txtAddressLine2.Text==""||txtEmail.Text==""||txtPhoneNumber.Text=="")
            {
                MessageBox.Show("Please Fill All Feilds!");
                return;
            }
            try
            {
                SqlConnection conn = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
                conn.Open();
                {
                    string query = "INSERT INTO AutomotiveCompany " + "(CompanyName, CompanyRegistrationID, Email, PhoneNumber, ContactPerson, " + "AddressLine1, City, Province, ZipCode, Country, BusinessType, Currency, CreditLimit) " +
                        "VALUES (@CompanyName, @CompanyRegistrationID, @Email, @PhoneNumber, @ContactPerson, " + "@AddressLine1, @City, @Province, @ZipCode, @Country, @BusinessType, @Currency, @CreditLimit)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@CompanyName", txtCompanyName.Text);
                    cmd.Parameters.AddWithValue("@CompanyRegistrationID", txtCompanyRegID.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                    cmd.Parameters.AddWithValue("@ContactPerson", txtContactPerson.Text);
                    cmd.Parameters.AddWithValue("@AddressLine1", txtAddressLine1.Text);
                    cmd.Parameters.AddWithValue("@AddressLine2", txtAddressLine2.Text);
                    cmd.Parameters.AddWithValue("@City", txtCity.Text);
                    cmd.Parameters.AddWithValue("@Province", txtProvince.Text);
                    cmd.Parameters.AddWithValue("@ZipCode", txtZipCode.Text);
                    cmd.Parameters.AddWithValue("@Country", txtCountry.Text);
                    cmd.Parameters.AddWithValue("@BusinessType", cmbBussinessType.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Currency", txtCurrency.Text);
                    cmd.Parameters.AddWithValue("@CreditLimit", Convert.ToDecimal(txtCreditLimit.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Automotive company saved successfully!");

                    // Open Main Menu
                    MainMenu menu = new MainMenu();
                    menu.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        // Updates basic company details for an existing customer record.
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();
            string query = "UPDATE AutomotiveCompany SET CompanyName=@name, Country=@country WHERE CustomerID=@id";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text);
            cmd.Parameters.AddWithValue("@name", txtCompanyName.Text);
            cmd.Parameters.AddWithValue("@country", txtCountry.Text);
            
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Updated Successfully!");
        }
        // Deletes an automotive company record using the customer ID.
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "DELETE FROM AutomotiveCompany WHERE CustomerID=@id";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Deleted Successfully!");
        }  
    }
}
     
