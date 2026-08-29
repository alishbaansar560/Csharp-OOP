
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client; 
using System.Windows.Forms;

namespace database
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            // Design configurations:
            // topPanel.BackColor = Color.Navy;
            // loginButton.BackColor = Color.Navy; loginButton.ForeColor = Color.White;
        }

        public static string AccNumber; // Shared global state for current session
        public static OracleConnection Con = new OracleConnection("User Id=SYSTEM;Password=admin123;Data Source=localhost:1521/xe;Persist Security Info=True;");



        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtAccNum.Text == "" || txtPin.Text == "")
            {
                MessageBox.Show("Please enter both Account Number and PIN");
                return;
            }

            try
            {
                Con.Open();
                // Use Oracle ':parameter' naming instead of direct string appending to prevent syntax issues
                string query = "SELECT COUNT(*) FROM AccountTbl WHERE AccNum = :accNum AND PIN = :pin";
                OracleCommand cmd = new OracleCommand(query, Con);
                cmd.Parameters.Add(new OracleParameter("accNum", txtAccNum.Text));
                cmd.Parameters.Add(new OracleParameter("pin", Convert.ToInt32(txtPin.Text)));

                object result = cmd.ExecuteScalar();

                if (result != null && Convert.ToInt32(result) == 1)
                {
                    AccNumber = txtAccNum.Text;
                    HomeForm home = new HomeForm();
                    home.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong Account Number or PIN");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oracle Auth Error: " + ex.Message);
            }
            finally
            {
                Con.Close();
            }
        }





        private void lblRegister_Click(object sender, EventArgs e)
        {
            AccountForm account = new AccountForm();
            account.Show();
            this.Hide();
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}