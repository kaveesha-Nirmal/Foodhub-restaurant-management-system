using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace FoodHub_Management_System
{
    public partial class frmDashboard : Form
    {
        private string currentUser = "";

        public frmDashboard()
        {
            InitializeComponent();
        }

        public frmDashboard(string username)
        {
            InitializeComponent();
            currentUser = username;
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentUser))
            {
                lblUser.Text = "User : " + currentUser;
            }

            LoadPendingOrders();
            LoadMotorcycles();
            LoadActiveRiders();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout from FoodHub Staff Dashboard?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Logout Successful!", "FoodHub", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                frmLogin login = new frmLogin();
                login.Show();
            }
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            frmNewOrder frm = new frmNewOrder();
            frm.ShowDialog();
        }

        private void btnRiderAssignment_Click(object sender, EventArgs e)
        {
            frmRiderAssignment frm = new frmRiderAssignment();
            frm.ShowDialog();
        }

        private void btnDeliveryReturn_Click(object sender, EventArgs e)
        {
            frmDeliveryReturn frm = new frmDeliveryReturn();
            frm.ShowDialog();
            LoadPendingOrders();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reports form coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadPendingOrders()
        {
             try
             {
                using (SqlConnection con = new SqlConnection(Program.connString))
                    {
                        con.Open();
                        string query = "SELECT TOP 5 o.Order_No, c.Customer_Name, o.Order_Status FROM [ORDER] o INNER JOIN CUSTOMER c ON o.Customer_ID = c.Customer_ID WHERE o.Order_Status IN ('Pending', 'Assigned', 'In_Transit') ORDER BY o.Order_Date DESC";
                        SqlDataAdapter da = new SqlDataAdapter(query, con);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvPendingOrders.DataSource = dt;
                    }
              }
              catch (Exception ex)
              {
                    MessageBox.Show("Error: " + ex.Message);
              }
        }

        private void LoadMotorcycles()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();
                    string query = "SELECT Vehicle_Registration_No AS Reg_No, Brand, Model FROM BIKE";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMotorcycles.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LoadActiveRiders()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();
                    string query = "SELECT Employee_ID, First_Name + ' ' + Last_Name AS Rider_Name FROM RIDER";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvActiveRiders.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingOrders();
            LoadMotorcycles();
            LoadActiveRiders();

            MessageBox.Show("Dashboard data refreshed successfully!", "Refresh Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }

        private void btnCustomerSearch_Click(object sender, EventArgs e)
        {
            frmCustomerSearch frm = new frmCustomerSearch();
            frm.ShowDialog();
        }
    }
}
