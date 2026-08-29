using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public partial class AdminAddProducts : UserControl
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";
        private string selectedImagePath = "";

        public AdminAddProducts()
        {
            InitializeComponent();
        }

        private void AdminAddProducts_Load(object sender, EventArgs e)
        {
            cmbstatus.Items.Clear();
            cmbstatus.Items.AddRange(new string[] { "Available", "Unavailable" });
            LoadCategoryComboBox();
            LoadProductData();
        }

        private void LoadCategoryComboBox()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT category_name FROM CATEGORIES";
                    OracleCommand cmd = new OracleCommand(query, con);
                    OracleDataReader reader = cmd.ExecuteReader();
                    cmbcategory.Items.Clear();
                    while (reader.Read())
                        cmbcategory.Items.Add(reader["CATEGORY_NAME"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        private void LoadProductData()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    string query = "SELECT product_id, product_name, category, price, stock, status, image_path FROM PRODUCTS";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvproducts.DataSource = dt;

                    if (dgvproducts.Columns["IMAGE_PATH"] != null)
                        dgvproducts.Columns["IMAGE_PATH"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void btnimport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = dlg.FileName;
                    picProductImage.Image = Image.FromFile(selectedImagePath);
                    picProductImage.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        private void btnaddproduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtproductid.Text) ||
                string.IsNullOrWhiteSpace(txtproductname.Text) ||
                cmbcategory.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtprice.Text) ||
                string.IsNullOrWhiteSpace(txtstock.Text) ||
                cmbstatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtprice.Text.Trim(), out decimal price) ||
                !int.TryParse(txtstock.Text.Trim(), out int stock))
            {
                MessageBox.Show("Price and Stock must be valid numbers.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM PRODUCTS WHERE product_id=:id";
                    OracleCommand checkCmd = new OracleCommand(checkQuery, con);
                    checkCmd.Parameters.Add(":id", txtproductid.Text.Trim());
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Product ID already exists!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string insertQuery = @"INSERT INTO PRODUCTS 
                        (product_id, product_name, category, price, stock, status, image_path)
                        VALUES (:id, :name, :category, :price, :stock, :status, :img)";
                    OracleCommand cmd = new OracleCommand(insertQuery, con);
                    cmd.Parameters.Add(":id", txtproductid.Text.Trim());
                    cmd.Parameters.Add(":name", txtproductname.Text.Trim());
                    cmd.Parameters.Add(":category", cmbcategory.SelectedItem.ToString());
                    cmd.Parameters.Add(":price", price);
                    cmd.Parameters.Add(":stock", stock);
                    cmd.Parameters.Add(":status", cmbstatus.SelectedItem.ToString());
                    cmd.Parameters.Add(":img", selectedImagePath);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Product added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProductData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
        }

        private void btnupdateproduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtproductid.Text))
            {
                MessageBox.Show("Please enter a Product ID to update.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtprice.Text.Trim(), out decimal price) ||
                !int.TryParse(txtstock.Text.Trim(), out int stock))
            {
                MessageBox.Show("Price and Stock must be valid numbers.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string updateQuery = @"UPDATE PRODUCTS SET 
                        product_name=:name, category=:category, price=:price,
                        stock=:stock, status=:status, image_path=:img
                        WHERE product_id=:id";
                    OracleCommand cmd = new OracleCommand(updateQuery, con);
                    cmd.Parameters.Add(":name", txtproductname.Text.Trim());
                    cmd.Parameters.Add(":category", cmbcategory.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.Add(":price", price);
                    cmd.Parameters.Add(":stock", stock);
                    cmd.Parameters.Add(":status", cmbstatus.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.Add(":img", selectedImagePath);
                    cmd.Parameters.Add(":id", txtproductid.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Product updated successfully!" : "Product not found.",
                        rows > 0 ? "Success" : "Error", MessageBoxButtons.OK,
                        rows > 0 ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    LoadProductData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message);
            }
        }

        private void btnremoveproduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtproductid.Text))
            {
                MessageBox.Show("Please enter a Product ID to remove.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Remove this product?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string deleteQuery = "DELETE FROM PRODUCTS WHERE product_id=:id";
                    OracleCommand cmd = new OracleCommand(deleteQuery, con);
                    cmd.Parameters.Add(":id", txtproductid.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Product removed successfully!" : "Product not found.",
                        rows > 0 ? "Success" : "Error", MessageBoxButtons.OK,
                        rows > 0 ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    LoadProductData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing product: " + ex.Message);
            }
        }

        private void btnclearproduct_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            txtproductid.Clear();
            txtproductname.Clear();
            txtprice.Clear();
            txtstock.Clear();
            cmbcategory.SelectedIndex = -1;
            cmbstatus.SelectedIndex = -1;
            selectedImagePath = "";
            if (picProductImage.Image != null)
            {
                picProductImage.Image.Dispose();
                picProductImage.Image = null;
            }
            txtproductid.Focus();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvproducts.Rows[e.RowIndex];

            txtproductid.Text = row.Cells["PRODUCT_ID"].Value?.ToString();
            txtproductname.Text = row.Cells["PRODUCT_NAME"].Value?.ToString();
            txtprice.Text = row.Cells["PRICE"].Value?.ToString();
            txtstock.Text = row.Cells["STOCK"].Value?.ToString();
            cmbcategory.SelectedItem = row.Cells["CATEGORY"].Value?.ToString();
            cmbstatus.SelectedItem = row.Cells["STATUS"].Value?.ToString();
            selectedImagePath = row.Cells["IMAGE_PATH"].Value?.ToString() ?? "";

            if (picProductImage.Image != null) picProductImage.Image.Dispose();
            if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
            {
                picProductImage.Image = Image.FromFile(selectedImagePath);
                picProductImage.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else picProductImage.Image = null;
        }
    }
}