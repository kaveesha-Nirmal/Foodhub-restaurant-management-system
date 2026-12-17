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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Please enter Username and Password!", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                bool isValidUser =
                    MatchesCredentials(username, password, "FOODHUB_ADMIN_USERNAME", "FOODHUB_ADMIN_PASSWORD") ||
                    MatchesCredentials(username, password, "FOODHUB_STAFF_USERNAME", "FOODHUB_STAFF_PASSWORD") ||
                    MatchesCredentials(username, password, "FOODHUB_RIDER_USERNAME", "FOODHUB_RIDER_PASSWORD");

                if (isValidUser)
                {
                    // Use generic local defaults; override them for a local SQL Server instance if needed.
                    string serverName = Environment.GetEnvironmentVariable("FOODHUB_SQL_SERVER");
                    string databaseName = Environment.GetEnvironmentVariable("FOODHUB_SQL_DATABASE");
                    if (string.IsNullOrWhiteSpace(serverName)) serverName = "localhost";
                    if (string.IsNullOrWhiteSpace(databaseName)) databaseName = "FoodHub";

                    var connection = new SqlConnectionStringBuilder
                    {
                        DataSource = serverName,
                        InitialCatalog = databaseName,
                        IntegratedSecurity = true
                    };
                    Program.connString = connection.ConnectionString;

                    using (SqlConnection con = new SqlConnection(Program.connString))
                    {
                        con.Open();

                        MessageBox.Show("Login Successful!", "Welcome " + username, MessageBoxButtons.OK, MessageBoxIcon.Information);

                        frmDashboard dashboard = new frmDashboard(username);
                        dashboard.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password!", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Invalid Username or Password!\n\nError: " + ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool MatchesCredentials(string username, string password, string usernameVariable, string passwordVariable)
        {
            string expectedUsername = Environment.GetEnvironmentVariable(usernameVariable);
            string expectedPassword = Environment.GetEnvironmentVariable(passwordVariable);

            return !string.IsNullOrWhiteSpace(expectedUsername) &&
                   !string.IsNullOrEmpty(expectedPassword) &&
                   string.Equals(username, expectedUsername, StringComparison.Ordinal) &&
                   string.Equals(password, expectedPassword, StringComparison.Ordinal);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
