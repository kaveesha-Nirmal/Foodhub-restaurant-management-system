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
    public partial class frmRiderAssignment : Form
    {
        public frmRiderAssignment()
        {
            InitializeComponent();
        }

        private void frmRiderAssignment_Load(object sender, EventArgs e)
        {
            LoadPendingOrders();
            LoadRiders();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (cmbOrder.SelectedValue == null)
            {
                MessageBox.Show("Please select an order!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRider.SelectedValue == null)
            {
                MessageBox.Show("Please select a rider!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderNo = Convert.ToInt32(cmbOrder.SelectedValue);
            int riderId = Convert.ToInt32(cmbRider.SelectedValue);

            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"
UPDATE [ORDER] 
SET Employee_ID = @Emp, Order_Status = 'Assigned' 
WHERE Order_No = @OrderNo", con);

                    cmd.Parameters.AddWithValue("@Emp", riderId);
                    cmd.Parameters.AddWithValue("@OrderNo", orderNo);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Rider assigned successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPendingOrders();
                    }
                    else
                    {
                        MessageBox.Show("Assignment failed!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadPendingOrders()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT Order_No, Customer_ID FROM [ORDER] WHERE Order_Status='Pending' ORDER BY Order_No DESC", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbOrder.DataSource = dt;
                    cmbOrder.DisplayMember = "Order_No";
                    cmbOrder.ValueMember = "Order_No";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Error");
            }
        }
        private void LoadRiders()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT Employee_ID, (First_Name + ' ' + Last_Name) AS RiderName FROM RIDER ORDER BY First_Name", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbRider.DataSource = dt;
                    cmbRider.DisplayMember = "RiderName";
                    cmbRider.ValueMember = "Employee_ID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading riders: " + ex.Message, "Error");
            }
        }
    }
}
