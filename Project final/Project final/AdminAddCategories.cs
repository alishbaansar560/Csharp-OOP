using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public partial class AdminAddCategories : UserControl
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";
        private int selectedCategoryId = -1;

        public AdminAddCategories()
        {
            InitializeComponent();
        }

        private void AdminAddCategories_Load(object sender, EventArgs e)
        {
            LoadCategoryData();
        }

        private void LoadCategoryData()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    OracleDataAdapter adapter = new OracleDataAdapter(
                        "SELECT id, category_name FROM CATEGORIES ORDER BY id", con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvcategories.DataSource = dt;
                    dgvcategories.ReadOnly = true; // ✅ prevent direct grid editing
                    dgvcategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading: " + ex.Message);
            }
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvcategories.Rows[e.RowIndex];

            if (row.Cells[0].Value == null || row.Cells[0].Value == DBNull.Value) return;
            if (row.Cells[1].Value == null || row.Cells[1].Value == DBNull.Value) return;

            // ✅ capture ID and fill textbox
            selectedCategoryId = Convert.ToInt32(row.Cells[0].Value);
            txtcategories.Text = row.Cells[1].Value.ToString();
            txtcategories.Focus(); // ✅ move cursor to textbox so user can type immediately
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtcategories.Text))
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    OracleTransaction tr = con.BeginTransaction();
                    try
                    {
                        OracleCommand checkCmd = new OracleCommand(
                            "SELECT COUNT(*) FROM CATEGORIES WHERE UPPER(category_name) = UPPER(:name)", con);
                        checkCmd.BindByName = true;
                        checkCmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtcategories.Text.Trim();
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Category already exists!");
                            tr.Rollback();
                            return;
                        }

                        OracleCommand cmd = new OracleCommand(
                            "INSERT INTO CATEGORIES (category_name) VALUES (:name)", con);
                        cmd.BindByName = true;
                        cmd.Transaction = tr;
                        cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtcategories.Text.Trim();
                        cmd.ExecuteNonQuery();

                        tr.Commit();
                        MessageBox.Show("Category added successfully!");
                        LoadCategoryData();
                        ClearFields();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding: " + ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("Please click a row first!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtcategories.Text))
            {
                MessageBox.Show("Category name cannot be empty.");
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    OracleTransaction tr = con.BeginTransaction();
                    try
                    {
                        OracleCommand cmd = new OracleCommand(
                            "UPDATE CATEGORIES SET category_name = :name WHERE id = :id", con);
                        cmd.BindByName = true;
                        cmd.Transaction = tr;
                        cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtcategories.Text.Trim();
                        cmd.Parameters.Add(":id", OracleDbType.Int64).Value = selectedCategoryId;
                      

                        int rows = cmd.ExecuteNonQuery();
                        tr.Commit();

                        if (rows > 0)
                        {
                            MessageBox.Show("Category updated successfully!");
                            LoadCategoryData();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Nothing updated!");
                        }
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("Please click a row first!");
                return;
            }

            if (MessageBox.Show("Delete this category?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.No) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    OracleTransaction tr = con.BeginTransaction();
                    try
                    {
                        OracleCommand cmd = new OracleCommand(
                            "DELETE FROM CATEGORIES WHERE id = :id", con);
                        cmd.BindByName = true;
                        cmd.Transaction = tr;
                        cmd.Parameters.Add(":id", OracleDbType.Decimal).Value = selectedCategoryId;
                        cmd.ExecuteNonQuery();

                        tr.Commit();
                        MessageBox.Show("Category removed successfully!");
                        LoadCategoryData();
                        ClearFields();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing: " + ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            txtcategories.Clear();
            selectedCategoryId = -1;
            txtcategories.Focus();
        }
    }
}