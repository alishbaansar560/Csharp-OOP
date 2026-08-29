using System;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text;
            string confirmPassword = txtconfirmpassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                txtpassword.Clear();
                txtconfirmpassword.Clear();
                txtpassword.Focus();
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    // Check if username already exists
                    string checkQuery = "SELECT COUNT(*) FROM USERS WHERE username=:username";
                    OracleCommand checkCmd = new OracleCommand(checkQuery, con);
                    checkCmd.Parameters.Add(":username", username);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Username already exists.");
                        return;
                    }

                    // Insert new user
                    string insertQuery = "INSERT INTO USERS (username, password, role, status) VALUES (:username, :password, 'Cashier', 'Active')";
                    OracleCommand cmd = new OracleCommand(insertQuery, con);
                    cmd.Parameters.Add(":username", username);
                    cmd.Parameters.Add(":password", password);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registration Successful!");
                    Form1 loginForm = new Form1();
                    loginForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }

        private void cbshowpassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = cbshowpassword.Checked;
            txtpassword.UseSystemPasswordChar = !show;
            txtconfirmpassword.UseSystemPasswordChar = !show;
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            txtpassword.UseSystemPasswordChar = true;
            txtconfirmpassword.UseSystemPasswordChar = true;
            cbshowpassword.Checked = false;
        }

        private void btnsigninhere_Click(object sender, EventArgs e)
        {
            Form1 LoginAccount = new Form1();
            LoginAccount.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}