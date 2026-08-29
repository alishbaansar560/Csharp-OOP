

using System;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace database
{
    public partial class FastCashForm : Form
    {
        private readonly string connStr =
            "User Id=SYSTEM;Password=admin123;Data Source=localhost:1521/xe;Persist Security Info=True;";

        public FastCashForm()
        {
            InitializeComponent();

            // FIX: All fast-cash amount buttons were unconnected — no click handlers existed
            btn100.Click += (s, e) => ExecuteWithdrawal(100);
            btn500.Click += (s, e) => ExecuteWithdrawal(500);
            btn1000.Click += (s, e) => ExecuteWithdrawal(1000);
            btn2000.Click += (s, e) => ExecuteWithdrawal(2000);
            btn5000.Click += (s, e) => ExecuteWithdrawal(5000);
            btn10000.Click += (s, e) => ExecuteWithdrawal(10000);
        }

        private void FastCashForm_Load(object sender, EventArgs e) { }

        private void ExecuteWithdrawal(int amount)
        {
            int balance = GetCurrentBalance();
            if (amount > balance)
            {
                MessageBox.Show("Insufficient Account Balance!");
                return;
            }

            try
            {
                // FIX: Was string-concatenated SQL (injection risk) — now parameterized
                // FIX: Was using shared Con field that was sometimes already open — now uses fresh using block
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();
                    string query = "UPDATE AccountTbl SET Balance = Balance - :amount WHERE AccNum = :accNum";
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(new OracleParameter("amount", amount));
                    cmd.Parameters.Add(new OracleParameter("accNum", LoginForm.AccNumber));
                    cmd.ExecuteNonQuery();
                }

                LogTransaction("Withdrawal", amount);
                MessageBox.Show("Transaction Successful! Dispensing $" + amount);

                HomeForm home = new HomeForm();
                home.Show();
                this.Hide();
            }
            catch (Exception ex) { MessageBox.Show("Fast Cash Error: " + ex.Message); }
        }

        private int GetCurrentBalance()
        {
            int balance = 0;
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
                        balance = Convert.ToInt32(result);
                }
            }
            catch (Exception ex) { MessageBox.Show("Balance Error: " + ex.Message); }
            return balance;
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

        private void btnx_Click(object sender, EventArgs e)
        {
            HomeForm home = new HomeForm();
            home.Show();
            this.Hide();
        }
    }
}
