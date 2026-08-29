using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public partial class Admindashboard : UserControl
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";
        public Admindashboard()
        {
            InitializeComponent();
        }

        private void Admindashboard_Load(object sender, EventArgs e)
        {
            RefreshDashboardData();
        }

        public void RefreshDashboardData()
        {
            LoadTotalUsers();
            LoadTotalCustomers();
            LoadTodaysIncome();
            LoadTotalIncome();
            LoadTodaysCustomersGrid();
        }

        private void LoadTotalUsers()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT COUNT(*) FROM USERS";
                    OracleCommand cmd = new OracleCommand(query, con);
                    lblallusers.Text = cmd.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                lblallusers.Text = "0";
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void LoadTotalCustomers()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT COUNT(*) FROM CUSTOMERS";
                    OracleCommand cmd = new OracleCommand(query, con);
                    lblallcustomers.Text = cmd.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                lblallcustomers.Text = "0";
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void LoadTodaysIncome()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT NVL(SUM(total_price), 0) FROM CUSTOMERS WHERE TRUNC(\"DATE\") = TRUNC(SYSDATE)";
                    OracleCommand cmd = new OracleCommand(query, con);
                    decimal income = Convert.ToDecimal(cmd.ExecuteScalar());
                    lbltodayincome.Text = "$" + income.ToString("F2");
                }
            }
            catch (Exception ex)
            {
                lbltodayincome.Text = "$0.00";
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void LoadTotalIncome()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT NVL(SUM(total_price), 0) FROM CUSTOMERS";
                    OracleCommand cmd = new OracleCommand(query, con);
                    decimal income = Convert.ToDecimal(cmd.ExecuteScalar());
                    lbltotalincome.Text = "$" + income.ToString("F2");
                }
            }
            catch (Exception ex)
            {
                lbltotalincome.Text = "$0.00";
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void LoadTodaysCustomersGrid()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    string query = @"SELECT customer_id, total_price, ""DATE"" 
                                     FROM CUSTOMERS 
                                     WHERE TRUNC(""DATE"") = TRUNC(SYSDATE)";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvtodayscustomers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading grid: " + ex.Message);
            }
        }

        private void lblallusers_Click(object sender, EventArgs e)
        {

        }
    }
}