using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public partial class AllCustomers : UserControl
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";

        public AllCustomers()
        {
            InitializeComponent();
        }

        private void AllCustomers_Load(object sender, EventArgs e)
        {
            LoadAllCustomersData();
        }

        public void LoadAllCustomersData()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    string query = @"SELECT customer_id AS ""Customer ID"", 
                                            total_price AS ""Total Amount"", 
                                            ""DATE"" AS ""Transaction Date"" 
                                     FROM CUSTOMERS 
                                     ORDER BY customer_id DESC";

                    OracleDataAdapter adapter = new OracleDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvallcustomers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }
    }
}