  
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace database
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
            lblAccNumDisplay.Text = "Account Number: " + LoginForm.AccNumber;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // FIX: Clear session account number on logout
            LoginForm.AccNumber = null;
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void btnBalance_Click(object sender, EventArgs e)
        {
            BalanceForm balance = new BalanceForm();
            balance.Show();
            this.Hide();
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            DepositForm deposit = new DepositForm();
            deposit.Show();
            this.Hide();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            WithdrawForm withdraw = new WithdrawForm();
            withdraw.Show();
            this.Hide();
        }

        private void btnFastCash_Click(object sender, EventArgs e)
        {
            FastCashForm fastCash = new FastCashForm();
            fastCash.Show();
            this.Hide();
        }

        private void btnChangePin_Click(object sender, EventArgs e)
        {
            ChangePinForm changePin = new ChangePinForm();
            changePin.Show();
            this.Hide();
        }

        // FIX: Was this.Close() which exits the form but leaves the process alive with no window;
        //      Application.Exit() properly shuts down the whole app
        private void btnx_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
