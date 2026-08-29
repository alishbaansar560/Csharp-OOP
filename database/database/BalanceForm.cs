using System;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace database
{
    public partial class BalanceForm : Form
    {
        private readonly string connStr =
            "User Id=SYSTEM;Password=admin123;Data Source=localhost:1521/xe;Persist Security Info=True;";

        public BalanceForm()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.BalanceForm_Load);
            btnBack.Click += new System.EventHandler(this.btnBack_Click);
            btnx.Click += new System.EventHandler(this.btnx_Click);
        }

        private void BalanceForm_Load(object sender, EventArgs e)
        {
            lblAccNum.Text = "Account: " + LoginForm.AccNumber;
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "SELECT Balance FROM AccountTbl WHERE AccNum = :accNum", con);
                    cmd.Parameters.Add(new OracleParameter("accNum", LoginForm.AccNumber));
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        lblBalanceDisplay.Text = "Balance: $" + result.ToString();
                    else
                        lblBalanceDisplay.Text = "Balance: Not found";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            HomeForm home = new HomeForm();
            home.Show();
            this.Hide();
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            HomeForm home = new HomeForm();
            home.Show();
            this.Hide();
        }
    }
}