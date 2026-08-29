using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public partial class AdminAddUsers : UserControl
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";
        public AdminAddUsers()
        {
            InitializeComponent();
        }

        private void AdminAddUsers_Load(object sender, EventArgs e)
        {
            cmbrole.Items.Clear();
            cmbrole.Items.AddRange(new string[] { "Admin", "Cashier" });

            cmbstatus.Items.Clear();
            cmbstatus.Items.AddRange(new string[] { "Active", "Inactive" });

            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    string query = "SELECT username, password, role, status FROM USERS";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvusers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtusername.Text) ||
                string.IsNullOrWhiteSpace(txtpassword.Text) ||
                cmbrole.SelectedIndex == -1 ||
                cmbstatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    // Check duplicate
                    string checkQuery = "SELECT COUNT(*) FROM USERS WHERE username=:username";
                    OracleCommand checkCmd = new OracleCommand(checkQuery, con);
                    checkCmd.Parameters.Add(":username", txtusername.Text.Trim());
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Username already taken!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string insertQuery = @"INSERT INTO USERS (username, password, role, status) 
                                          VALUES (:username, :password, :role, :status)";
                    OracleCommand cmd = new OracleCommand(insertQuery, con);
                    cmd.Parameters.Add(":username", txtusername.Text.Trim());
                    cmd.Parameters.Add(":password", txtpassword.Text.Trim());
                    cmd.Parameters.Add(":role", cmbrole.SelectedItem.ToString());
                    cmd.Parameters.Add(":status", cmbstatus.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("User added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUserData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtusername.Text))
            {
                MessageBox.Show("Please enter a username to update.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string updateQuery = @"UPDATE USERS SET password=:password, 
                                          role=:role, status=:status 
                                          WHERE username=:username";
                    OracleCommand cmd = new OracleCommand(updateQuery, con);
                    cmd.Parameters.Add(":password", txtpassword.Text.Trim());
                    cmd.Parameters.Add(":role", cmbrole.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.Add(":status", cmbstatus.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.Add(":username", txtusername.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("User updated successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("User not found.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                    LoadUserData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message);
            }
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtusername.Text))
            {
                MessageBox.Show("Please enter a username to remove.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Remove user '{txtusername.Text.Trim()}'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string deleteQuery = "DELETE FROM USERS WHERE username=:username";
                    OracleCommand cmd = new OracleCommand(deleteQuery, con);
                    cmd.Parameters.Add(":username", txtusername.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("User removed successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("User not found.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                    LoadUserData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing user: " + ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            txtusername.Clear();
            txtpassword.Clear();
            cmbrole.SelectedIndex = -1;
            cmbstatus.SelectedIndex = -1;
            txtusername.Focus();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvusers.Rows[e.RowIndex];

            txtusername.Text = row.Cells["USERNAME"].Value?.ToString();
            txtpassword.Text = row.Cells["PASSWORD"].Value?.ToString();
            cmbrole.SelectedItem = row.Cells["ROLE"].Value?.ToString();
            cmbstatus.SelectedItem = row.Cells["STATUS"].Value?.ToString();
        }
    }
}