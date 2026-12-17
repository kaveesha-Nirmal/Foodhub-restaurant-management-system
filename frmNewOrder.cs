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
    public partial class frmNewOrder : Form
    {
        private DataTable dtItems = new DataTable();

        public frmNewOrder()
        {
            InitializeComponent();
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nudQty_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbItem.SelectedValue == null)
            {
                MessageBox.Show("Please select a food item!");
                return;
            }

            int itemNo = Convert.ToInt32(cmbItem.SelectedValue);
            string itemName = cmbItem.Text;

            decimal price = 0;
            DataRowView drv = cmbItem.SelectedItem as DataRowView;
            if (drv != null)
                price = Convert.ToDecimal(drv["Price"]);

            int qty = Convert.ToInt32(nudQty.Value);
            decimal lineTotal = price * qty;

            dtItems.Rows.Add(itemNo, itemName, price, qty, lineTotal);
            RecalcTotal();
        }

        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void cmbPayment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer!");
                return;
            }

            if (dtItems.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one item!");
                return;
            }

            int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
            string payment = cmbPayment.Text;
            decimal total = Convert.ToDecimal(lblTotal.Text);

            using (SqlConnection con = new SqlConnection(Program.connString))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    SqlCommand cmdOrder = new SqlCommand(@"
INSERT INTO [ORDER] (Customer_ID, Order_Date, Order_Status, Payment_Method, Total_Amount)
OUTPUT INSERTED.Order_No
VALUES (@Customer_ID, GETDATE(), 'Pending', @Payment_Method, @Total_Amount)", con, tr);

                    cmdOrder.Parameters.AddWithValue("@Customer_ID", customerId);
                    cmdOrder.Parameters.AddWithValue("@Payment_Method", payment);
                    cmdOrder.Parameters.AddWithValue("@Total_Amount", total);

                    int orderNo = Convert.ToInt32(cmdOrder.ExecuteScalar());

                    foreach (DataRow r in dtItems.Rows)
                    {
                        SqlCommand cmdDet = new SqlCommand(@"
INSERT INTO ORDER_DETAILS (Order_No, Item_No, Quantity, Item_Price_at_Order)
VALUES (@Order_No, @Item_No, @Qty, @Price)", con, tr);

                        cmdDet.Parameters.AddWithValue("@Order_No", orderNo);
                        cmdDet.Parameters.AddWithValue("@Item_No", Convert.ToInt32(r["Item_No"]));
                        cmdDet.Parameters.AddWithValue("@Qty", Convert.ToInt32(r["Qty"]));
                        cmdDet.Parameters.AddWithValue("@Price", Convert.ToDecimal(r["Price"]));

                        cmdDet.ExecuteNonQuery();
                    }

                    tr.Commit();
                    MessageBox.Show("Order saved successfully! Order No: " + orderNo,
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dtItems.Clear();
                    RecalcTotal();
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show("Error saving order: " + ex.Message, "Error");
                }
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmNewOrder_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadFoodItems();
            SetupGrid();
            if (cmbPayment.Items.Count > 0)
                cmbPayment.SelectedIndex = 0;

        }
        private void SetupGrid()
        {
            dtItems.Columns.Add("Item_No", typeof(int));
            dtItems.Columns.Add("Item_Name", typeof(string));
            dtItems.Columns.Add("Price", typeof(decimal));
            dtItems.Columns.Add("Qty", typeof(int));
            dtItems.Columns.Add("LineTotal", typeof(decimal));

            dgvOrderItems.DataSource = dtItems;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.AllowUserToAddRows = false;
        }
        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT Customer_ID, Customer_Name FROM CUSTOMER ORDER BY Customer_Name", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCustomer.DataSource = dt;
                    cmbCustomer.DisplayMember = "Customer_Name";
                    cmbCustomer.ValueMember = "Customer_ID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }
        private void LoadFoodItems()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.connString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT Item_No, Item_Name, Price FROM FOOD_ITEM ORDER BY Item_Name", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbItem.DataSource = dt;
                    cmbItem.DisplayMember = "Item_Name";
                    cmbItem.ValueMember = "Item_No";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading items: " + ex.Message);
            }
        }
        private void RecalcTotal()
        {
            decimal total = 0;
            foreach (DataRow r in dtItems.Rows)
                total += Convert.ToDecimal(r["LineTotal"]);

            lblTotal.Text = total.ToString("0.00");
        }

    }
}
