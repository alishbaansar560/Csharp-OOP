using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Oracle.ManagedDataAccess.Client;

using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace database
{
    public partial class WithdrawForm : Form
    {
        OracleConnection Con = new OracleConnection(@"User Id=system;Password=your_oracle_password;Data Source=localhost:1521/xe");
        public WithdrawForm()
        {
            InitializeComponent();
        }

        private void WithdrawForm_Load(object sender, EventArgs e)
        {

        }
        private void ExecuteWithdrawal(int amount)
        {
            int balance = GetCurrentBalance(); // Code helper defined in Balance module
            if (amount > balance)
            {
                MessageBox.Show("Insufficient Account Balance!");
                return;
            }


            try
            {
                if (Con.State == System.Data.ConnectionState.Closed) Con.Open();

                // Clean Oracle Parameterized Query
                string query = "UPDATE AccountTbl SET Balance = Balance - :amount WHERE AccNum = :accNum";
                OracleCommand cmd = new OracleCommand(query, Con);

                cmd.Parameters.Add(new OracleParameter("amount", amount));
                cmd.Parameters.Add(new OracleParameter("accNum", LoginForm.AccNumber));

                cmd.ExecuteNonQuery();
                Con.Close();

                // Call transaction tracking logger
                LogTransaction("Withdrawal", amount);
                MessageBox.Show("Transaction Successful!");




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }
        
        private int GetCurrentBalance()
        {
            int balance = 0;
            try
            {
                if (Con.State == System.Data.ConnectionState.Closed) Con.Open();
                OracleCommand cmd = new OracleCommand("SELECT Balance FROM AccountTbl WHERE AccNum = :accNum", Con);
                cmd.Parameters.Add(new OracleParameter("accNum", LoginForm.AccNumber));
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                    balance = Convert.ToInt32(result);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { Con.Close(); }
            return balance;
        }

        private void LogTransaction(string type, int amt)
        {
            try
            {
                if (Con.State == System.Data.ConnectionState.Closed) Con.Open();
                string query = "INSERT INTO TransactionTbl (AccNum, TransType, Amount, TransDate) VALUES (:accNum, :transType, :amount, SYSDATE)";
                OracleCommand cmd = new OracleCommand(query, Con);
                cmd.Parameters.Add(new OracleParameter("accNum", LoginForm.AccNumber));
                cmd.Parameters.Add(new OracleParameter("transType", type));
                cmd.Parameters.Add(new OracleParameter("amount", amt));
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { Con.Close(); }
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {

        }
    }
}
