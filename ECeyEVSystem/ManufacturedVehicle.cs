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
    public partial class ManufacturedVehicle : Form
    {
        private string receivedOrderID;
        // Creates the vehicle form and receives the related order ID.
        public ManufacturedVehicle(string orderID)
        {
            InitializeComponent();
            receivedOrderID = orderID;
        }
        // Creates the vehicle form without a preselected order.
        public ManufacturedVehicle()
        {
            InitializeComponent();
        }

        // Runs on form load to initialize values and QC options.
        private void VehicleForm_Load(object sender, EventArgs e)
        {
            txtOrderID.Text = receivedOrderID;
            txtOrderID.ReadOnly = true;

            cmbQCStatus.Items.Add("Pending");
            cmbQCStatus.Items.Add("Passed");
            cmbQCStatus.Items.Add("Failed");
   
        }
        // Saves manufactured vehicle details into the database.
        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "INSERT INTO ManufacturedVehicle VALUES (@oid,@vin,@chassis,@motor,@colour,@weight,@mdate,@qc)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@oid", txtOrderID.Text);
            cmd.Parameters.AddWithValue("@vin", txtVIN.Text);
            cmd.Parameters.AddWithValue("@chassis", txtChassisNumber.Text);
            cmd.Parameters.AddWithValue("@motor", txtMotorSerialNumber.Text);
            cmd.Parameters.AddWithValue("@colour", txtColour.Text);
            cmd.Parameters.AddWithValue("@weight", txtWeight.Text);
            cmd.Parameters.AddWithValue("@mdate", dtpManufactureDate.Value);
            cmd.Parameters.AddWithValue("@qc", cmbQCStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Vehicle Manufacturing Saved Successfully!");
        

            // Open Main Menu
            MainMenu menu = new MainMenu();
                menu.Show();      
                this.Close();
            }

        // Updates an existing manufactured vehicle record.
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "UPDATE ManufacturedVehicle SET VINNumber=@vin, ChassisNumber=@chassis, MotorSerialNumber=@motor, Colour=@colour, Weight=@weight, ManufactureDate=@mdate, QCStatus=@qc WHERE VehicleID=@vid";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@vid", txtVehicleID.Text);
            cmd.Parameters.AddWithValue("@vin", txtVIN.Text);
            cmd.Parameters.AddWithValue("@chassis", txtChassisNumber.Text);
            cmd.Parameters.AddWithValue("@motor", txtMotorSerialNumber.Text);
            cmd.Parameters.AddWithValue("@colour", txtColour.Text);
            cmd.Parameters.AddWithValue("@weight", txtWeight.Text);
            cmd.Parameters.AddWithValue("@mdate", dtpManufactureDate.Value);
            cmd.Parameters.AddWithValue("@qc", cmbQCStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Vehicle Manufacturing Updated Successfully!");
        }
        // Deletes a manufactured vehicle record by vehicle ID.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "DELETE FROM ManufacturedVehicle WHERE VehicleID=@vid";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@vid", txtVehicleID.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Vehicle Manufacturing Deleted Successfully!");
          
        }
    }
}
