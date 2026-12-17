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

namespace FoodHub_Management_System
{
    public partial class frmDeliveryReturn : Form
    {
        public frmDeliveryReturn()
        {
            InitializeComponent();
        }

        private void frmDeliveryReturn_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();
                    string query = "SELECT Employee_ID, First_Name + ' ' + Last_Name AS Rider_Name FROM RIDER ORDER BY First_Name";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbRider.DataSource = dt;
                    cmbRider.DisplayMember = "Rider_Name";
                    cmbRider.ValueMember = "Employee_ID";
                    cmbRider.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading riders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (cmbRider.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a rider.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();
                    string query = @"SELECT BA.Vehicle_Registration_No, BA.Shift_Date, 
                                    BA.Start_Meter_Reading,
                                    B.Brand + ' ' + B.Model AS Bike_Details
                             FROM BIKE_ASSIGNMENT_LOG BA
                             INNER JOIN BIKE B ON BA.Vehicle_Registration_No = B.Vehicle_Registration_No
                             WHERE BA.Employee_ID = @EmpID 
                             AND BA.End_Meter_Reading IS NULL";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@EmpID", cmbRider.SelectedValue);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dgvAssignment.DataSource = dt;
                        txtBike.Text = dt.Rows[0]["Vehicle_Registration_No"].ToString();
                        txtShiftDate.Text = dt.Rows[0]["Shift_Date"].ToString();
                        txtStartMeter.Text = dt.Rows[0]["Start_Meter_Reading"].ToString();
                        txtEndMeter.Clear();
                        txtEndMeter.Focus();
                    }
                    else
                    {
                        MessageBox.Show("No active assignment found for this rider.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvAssignment.DataSource = null;
                        txtBike.Clear();
                        txtShiftDate.Clear();
                        txtStartMeter.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCompleteReturn_Click(object sender, EventArgs e)
        {
            if (cmbRider.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtBike.Text))
            {
                MessageBox.Show("Please load a rider assignment first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEndMeter.Text))
            {
                MessageBox.Show("Please enter the End Meter reading.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtEndMeter.Text, out int endMeter))
            {
                MessageBox.Show("End Meter reading must be a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (endMeter <= int.Parse(txtStartMeter.Text))
            {
                MessageBox.Show("End Meter must be greater than Start Meter reading.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();
                    string query = @"UPDATE BIKE_ASSIGNMENT_LOG
                             SET End_Meter_Reading = @EndMeter,
                                 Time_Returned = @TimeReturned
                             WHERE Employee_ID = @EmpID
                             AND Vehicle_Registration_No = @RegNo
                             AND End_Meter_Reading IS NULL";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@EndMeter", endMeter);
                    cmd.Parameters.AddWithValue("@TimeReturned", DateTime.Now.TimeOfDay);
                    cmd.Parameters.AddWithValue("@EmpID", cmbRider.SelectedValue);
                    cmd.Parameters.AddWithValue("@RegNo", txtBike.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Delivery return recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRiders();
                        dgvAssignment.DataSource = null;
                        txtBike.Clear();
                        txtShiftDate.Clear();
                        txtStartMeter.Clear();
                        txtEndMeter.Clear();
                        cmbRider.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadRiders()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();
                    string query = "SELECT Employee_ID, First_Name + ' ' + Last_Name AS Rider_Name FROM RIDER ORDER BY First_Name";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbRider.DataSource = dt;
                    cmbRider.DisplayMember = "Rider_Name";
                    cmbRider.ValueMember = "Employee_ID";
                    cmbRider.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading riders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
