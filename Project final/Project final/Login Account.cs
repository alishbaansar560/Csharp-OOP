using System;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public partial class Form1 : Form
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";
        public Form1()
        {
            InitializeComponent();
        }
      
        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            // ✅ Check for hardcoded admin first
            if (username == "admin" && password == "123")
            {
                MessageBox.Show("Login Successful! Welcome Admin.");
                Form3 dashboard = new Form3();
                dashboard.Show();
                this.Hide();
                return; // ✅ stop here, don't check database
            }

            // ✅ For everyone else, check database for Cashier role
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT role FROM USERS WHERE username=:username AND password=:password";
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(":username", OracleDbType.Varchar2).Value = username;
                    cmd.Parameters.Add(":password", OracleDbType.Varchar2).Value = password;

                    string role = cmd.ExecuteScalar()?.ToString();

                    if (role == "Cashier")
                    {
                        MessageBox.Show("Login Successful! Welcome Cashier.");
                        CashierMainForm cashier = new CashierMainForm();
                        cashier.Show();
                        this.Hide();
                    }
                    else
                    {
                        // ✅ wrong password or unknown role
                        MessageBox.Show("Invalid username or password.", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnregisterhere_Click(object sender, EventArgs e)
        {
            Form2 registerForm = new Form2();
            registerForm.Show();
            this.Hide();
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cbforget_CheckedChanged(object sender, EventArgs e)
        {
            if (cbforget.Checked)
                MessageBox.Show("Please contact administrator to reset password.");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // btnx always stays top-right corner automatically
            btnx.Location = new System.Drawing.Point(this.ClientSize.Width - btnx.Width - 10, 10);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}