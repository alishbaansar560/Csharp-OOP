

using Oracle.ManagedDataAccess.Client;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace database
{
    public partial class AccountForm : Form
    {
        private readonly string connStr =
            "User Id=SYSTEM;Password=admin123;Data Source=localhost:1521/xe;Persist Security Info=True;";

        public AccountForm()
        {
            InitializeComponent();
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            ApplyTheme();

            // Set MinDate/MaxDate/Value in order to avoid out-of-range on the picker
            dobPicker.MinDate = new DateTime(1900, 1, 1);
            dobPicker.MaxDate = DateTime.Today;
            dobPicker.Value = new DateTime(2000, 1, 1);

            AutoFillAccountNumber();
        }

        private void ApplyTheme()
        {
            this.BackColor = Color.FromArgb(13, 27, 42);

            pnlHeader.BackColor = Color.FromArgb(15, 35, 80);
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);

            Color lc = Color.FromArgb(200, 220, 240);
            lblAccNum.ForeColor = lc;
            lblName.ForeColor = lc;
            lblFname.ForeColor = lc;
            lblDob.ForeColor = lc;
            lblPhone.ForeColor = lc;
            lblAddress.ForeColor = lc;
            lblEducation.ForeColor = lc;
            lblOccupation.ForeColor = lc;
            lblPin.ForeColor = lc;

            foreach (Control c in this.Controls)
            {
                TextBox tb = c as TextBox;
                if (tb != null)
                {
                    tb.BackColor = Color.FromArgb(22, 45, 70);
                    tb.ForeColor = Color.FromArgb(220, 235, 255);
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.Font = new Font("Segoe UI", 10f);
                }
            }

            dobPicker.Font = new Font("Segoe UI", 10f);
            dobPicker.CalendarForeColor = Color.White;
            dobPicker.CalendarMonthBackground = Color.FromArgb(22, 45, 70);

            StyleBtn(btnSubmit, Color.FromArgb(15, 35, 80));
            StyleBtn(btnClear, Color.FromArgb(39, 90, 60));
            StyleBtn(btnx, Color.FromArgb(180, 40, 40));
        }

        private void StyleBtn(Button b, Color bg)
        {
            b.BackColor = bg;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
        }

        private void AutoFillAccountNumber()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();
                    OracleCommand cmd = new OracleCommand(
                        "SELECT NVL(MAX(TO_NUMBER(AccNum)), 1000) + 1 FROM AccountTbl", con);
                    object result = cmd.ExecuteScalar();
                    txtAccNum.Text = (result != null) ? result.ToString() : "1001";
                    txtAccNum.ReadOnly = true;
                }
            }
            catch
            {
                txtAccNum.Text = "1001";
                txtAccNum.ReadOnly = true;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Required fields
            if (string.IsNullOrWhiteSpace(txtAccNum.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPin.Text))
            {
                MessageBox.Show("Name and PIN are required.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtName.Text.Trim().Length < 3)
            {
                MessageBox.Show("Name must be at least 3 characters.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && txtPhone.Text.Trim().Length < 10)
            {
                MessageBox.Show("Please enter a valid phone number (min 10 digits).",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int pinValue;
            if (!int.TryParse(txtPin.Text.Trim(), out pinValue) || pinValue < 1000 || pinValue > 999999)
            {
                MessageBox.Show("PIN must be a number between 1000 and 999999.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPin.Clear();
                txtPin.Focus();
                return;
            }

            // Age check (18+)
            DateTime dob = dobPicker.Value.Date;
            int age = DateTime.Today.Year - dob.Year;
            if (dob > DateTime.Today.AddYears(-age)) age--;
            if (age < 18)
            {
                MessageBox.Show("Applicant must be at least 18 years old.",
                    "Age Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection con = new OracleConnection(connStr))
                {
                    con.Open();

                    // Duplicate check
                    OracleCommand chk = new OracleCommand(
                        "SELECT COUNT(*) FROM AccountTbl WHERE AccNum = :acc", con);
                    chk.Parameters.Add(new OracleParameter("acc", txtAccNum.Text.Trim()));
                    if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Account number already exists. Refreshing...",
                            "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        AutoFillAccountNumber();
                        return;
                    }

                    // FIX: "Specified argument was out of the range of valid values"
                    // Root cause: passing a raw System.DateTime into an OracleParameter typed
                    // as OracleDbType.Date causes the Oracle managed driver to throw because
                    // it expects OracleDate, not DateTime, when the DbType is set explicitly.
                    // Fix: pass DOB as a plain string and convert inside the SQL with TO_DATE,
                    // so the driver never has to marshal a DateTime → OracleDate itself.
                    string query =
     "INSERT INTO AccountTbl " +
     "(AccNum, Name, FaName, Dob, Phone, Address, Education, Occupation, PIN, Balance) " +
     "VALUES (:accNum, :name, :fname, TO_DATE(:dob,'YYYY-MM-DD'), " +
     ":phone, :address, :education, :occupation, :pin, :balance)";

                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(new OracleParameter("accNum", txtAccNum.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("name", txtName.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("fname", txtFname.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("dob", dobPicker.Value.Date.ToString("yyyy-MM-dd")));
                    cmd.Parameters.Add(new OracleParameter("phone", txtPhone.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("address", txtAddress.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("education", txtEducation.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("occupation", txtOccupation.Text.Trim()));
                    cmd.Parameters.Add(new OracleParameter("pin", pinValue));
                    cmd.Parameters.Add(new OracleParameter("balance", 0));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show(
                    "Account Registered Successfully!\n\n" +
                    "Account No : " + txtAccNum.Text + "\n" +
                    "Name       : " + txtName.Text,
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoginForm log = new LoginForm();
                    log.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration Error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtFname.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtEducation.Clear();
            txtOccupation.Clear();
            txtPin.Clear();
            dobPicker.Value = new DateTime(2000, 1, 1);
            txtName.Focus();
        }

        private void btnx_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
