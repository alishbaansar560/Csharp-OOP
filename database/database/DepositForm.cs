
using System;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace database
{
    public partial class DepositForm : Form
    {
        private readonly string connStr =
            "User Id=SYSTEM;Password=admin123;Data Source=localhost:1521/xe;Persist Security Info=True;";

        public DepositForm()
        {
            InitializeComponent();
        }

        private void LogTransaction(string type, int amt)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();
                    string query = "INSERT INTO TransactionTbl (AccNum, TransType, Amount, TransDate) " +
                                   "VALUES (:accNum, :transType, :amount, SYSDATE)";
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(new OracleParameter("accNum", LoginForm.AccNumber));
                    cmd.Parameters.Add(new OracleParameter("transType", type));
                    cmd.Parameters.Add(new OracleParameter("amount", amt));
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { MessageBox.Show("Log Error: " + ex.Message); }
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            int amount;
            if (string.IsNullOrWhiteSpace(txtAmount.Text) || !int.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid Amount to Deposit");
                return;
            }

            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();
                    string query = "UPDATE AccountTbl SET Balance = Balance + :amount WHERE AccNum = :accNum";
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(new OracleParameter("amount", amount));
                    cmd.Parameters.Add(new OracleParameter("accNum", LoginForm.AccNumber));
                    cmd.ExecuteNonQuery();
                }

                LogTransaction("Deposit", amount);
                MessageBox.Show("Amount Deposited Successfully");

                HomeForm home = new HomeForm();
                home.Show();
                this.Hide();
            }
            catch (Exception ex) { MessageBox.Show("Deposit Error: " + ex.Message); }
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            HomeForm home = new HomeForm();
            home.Show();
            this.Hide();
        }
    }
}
