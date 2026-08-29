

using System;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace database
{
    public partial class ChangePinForm : Form
    {
        private readonly string connStr =
            "User Id=SYSTEM;Password=admin123;Data Source=localhost:1521/xe;Persist Security Info=True;";

        public ChangePinForm()
        {
            InitializeComponent();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewPin.Text) || string.IsNullOrWhiteSpace(txtConfirmPin.Text))
            {
                MessageBox.Show("Fill out both input boxes.");
                return;
            }

            if (txtNewPin.Text != txtConfirmPin.Text)
            {
                MessageBox.Show("PIN codes do not match.");
                return;
            }

            int newPin;
            if (!int.TryParse(txtNewPin.Text.Trim(), out newPin) || newPin < 1000 || newPin > 999999)
            {
                MessageBox.Show("PIN must be a number between 1000 and 999999.");
                txtNewPin.Clear();
                txtConfirmPin.Clear();
                txtNewPin.Focus();
                return;
            }

            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();
                    string query = "UPDATE AccountTbl SET PIN = :pin WHERE AccNum = :accNum";
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(new OracleParameter("pin", newPin));
                    cmd.Parameters.Add(new OracleParameter("accNum", LoginForm.AccNumber));
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("PIN Code Changed Successfully");
                HomeForm home = new HomeForm();
                home.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Change PIN Error: " + ex.Message);
            }
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            HomeForm home = new HomeForm();
            home.Show();
            this.Hide();
        }
    }
}
