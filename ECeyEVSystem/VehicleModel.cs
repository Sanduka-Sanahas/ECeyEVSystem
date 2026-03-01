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
    public partial class VehicleModel : Form
    {
        int receivedOrderID;  
        // Creates the vehicle model form and receives the related order ID.
        public VehicleModel(int orderID)
        {
            InitializeComponent();   
        }
        // Saves vehicle model data, then opens the order detail form.
        private void btnSaveVehicle_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-CS1FP3LM;Initial Catalog=ECeyEVSystem_Database;Integrated Security=True");
            con.Open();

            string query = "INSERT INTO VehicleModel (ModelName,BodyType,BatteryType,BatteryCapacity,MotorPower,ChargingTime,TopSpeed,DriveType,SeatingCapacity,Price) " +
                "VALUES (@name,@bodytype,@batterytype,@batterycapacity,@power,@time,@speed,@type,@seatingcapacity,@price); SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", txtModelName.Text);
            cmd.Parameters.AddWithValue("@bodytype", txtBodyType.Text);
            cmd.Parameters.AddWithValue("@batterytype", cmbBatteryType.Text);
            cmd.Parameters.AddWithValue("@batterycapacity", txtBatteryCapacity.Text);
            cmd.Parameters.AddWithValue("@power", txtMotorPower.Text);
            cmd.Parameters.AddWithValue("@time", txtChargingTime.Text);
            cmd.Parameters.AddWithValue("@speed", txtTopSpeed.Text);
            cmd.Parameters.AddWithValue("@type", cmbDriveType.Text);
            cmd.Parameters.AddWithValue("@seatingcapacity", txtSeatingCapacity.Text);
            cmd.Parameters.AddWithValue("@price", txtPrice.Text);

            int ModelID = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            MessageBox.Show("Vehicle Model Saved Successfully!");
            
            decimal price = Convert.ToDecimal(txtPrice.Text);

            // Open Order Detail Form 
            OrderDetail od = new OrderDetail (receivedOrderID,ModelID,price);
            od.Show();
            this.Hide();
        }  
    }
}
