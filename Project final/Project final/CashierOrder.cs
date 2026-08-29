using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace Project_final
{
    public partial class CashierOrder : UserControl
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";
        private double totalPrice = 0.0;
        private double paidAmount = 0.0;
        private double changeAmount = 0.0;

        public CashierOrder()
        {
            InitializeComponent();
        }

        private void CashierOrder_Load(object sender, EventArgs e)
        {
            LoadAvailableProducts();
            LoadCategories();
        }

        private void LoadAvailableProducts()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    string query = "SELECT product_id, product_name, category, price, stock FROM PRODUCTS WHERE status = 'Available'";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvproducts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT DISTINCT category FROM PRODUCTS WHERE status = 'Available'";
                    OracleCommand cmd = new OracleCommand(query, con);
                    OracleDataReader reader = cmd.ExecuteReader();
                    cmbcategory.Items.Clear();
                    while (reader.Read())
                        cmbcategory.Items.Add(reader["CATEGORY"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        private void cmbcategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbcategory.SelectedIndex == -1) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT product_id FROM PRODUCTS WHERE category=:cat AND status='Available'";
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(":cat", cmbcategory.SelectedItem.ToString());
                    OracleDataReader reader = cmd.ExecuteReader();
                    cmbproductid.Items.Clear();
                    while (reader.Read())
                        cmbproductid.Items.Add(reader["PRODUCT_ID"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product IDs: " + ex.Message);
            }
        }

        private void cmbproductid_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbproductid.SelectedIndex == -1) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string query = "SELECT product_name, price FROM PRODUCTS WHERE product_id=:id";
                    OracleCommand cmd = new OracleCommand(query, con);
                    cmd.Parameters.Add(":id", cmbproductid.SelectedItem.ToString());
                    OracleDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblproductname.Text = reader["PRODUCT_NAME"].ToString();
                        lblprice.Text = Convert.ToDouble(reader["PRICE"]).ToString("F2");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product details: " + ex.Message);
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (cmbproductid.SelectedIndex == -1 || numquantity.Value <= 0)
            {
                MessageBox.Show("Please select an item and enter a valid quantity.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double price = Convert.ToDouble(lblprice.Text);
            int qty = Convert.ToInt32(numquantity.Value);
            double subTotal = price * qty;

            if (dgvorders.Columns.Count == 0)
            {
                dgvorders.Columns.Add("id", "Product ID");
                dgvorders.Columns.Add("name", "Product Name");
                dgvorders.Columns.Add("qty", "Quantity");
                dgvorders.Columns.Add("price", "Unit Price");
                dgvorders.Columns.Add("total", "Subtotal");
            }

            dgvorders.Rows.Add(
                cmbproductid.SelectedItem.ToString(),
                lblproductname.Text,
                qty,
                price.ToString("F2"),
                subTotal.ToString("F2"));

            totalPrice += subTotal;
            lbltotalprice.Text = totalPrice.ToString("F2");
            ClearSelectionFields();
        }

        private void btnremove_Click(object sender, EventArgs e)
        {
            if (dgvorders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to remove.", "Selection Hint",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (DataGridViewRow row in dgvorders.SelectedRows)
            {
                if (!row.IsNewRow)
                {
                    totalPrice -= Convert.ToDouble(row.Cells["total"].Value);
                    dgvorders.Rows.Remove(row);
                }
            }
            lbltotalprice.Text = totalPrice.ToString("F2");
        }

        private void btnpay_Click(object sender, EventArgs e)
        {
            if (dgvorders.Rows.Count == 0 || totalPrice == 0)
            {
                MessageBox.Show("Your basket is empty.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(txtamount.Text.Trim(), out paidAmount))
            {
                MessageBox.Show("Please enter a valid amount.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (paidAmount < totalPrice)
            {
                MessageBox.Show("Insufficient amount.", "Payment Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            changeAmount = paidAmount - totalPrice;
            lblchange.Text = changeAmount.ToString("F2");

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();
                    string insertQuery = @"INSERT INTO CUSTOMERS (total_price, ""DATE"") 
                                          VALUES (:total, SYSDATE)";
                    OracleCommand cmd = new OracleCommand(insertQuery, con);
                    cmd.Parameters.Add(":total", Convert.ToDecimal(totalPrice));
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Payment processed successfully! Now click Receipt to print.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving transaction: " + ex.Message);
            }
        }

        // Single, clean receipt handler
        private void btnreciept_Click(object sender, EventArgs e)
        {
            if (dgvorders.Rows.Count == 0)
            {
                MessageBox.Show("No orders to print! Please pay first.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (paidAmount == 0)
            {
                MessageBox.Show("Please click Pay Orders first!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ReceiptForm receipt = new ReceiptForm();
            receipt.SetReceiptData(dgvorders, (decimal)totalPrice, (decimal)paidAmount, (decimal)changeAmount);
            receipt.ShowDialog();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            dgvorders.Rows.Clear();
            totalPrice = 0.0;
            paidAmount = 0.0;
            changeAmount = 0.0;
            lbltotalprice.Text = "0.00";
            txtamount.Clear();
            lblchange.Text = "0.00";
            ClearSelectionFields();
        }

        private void ClearSelectionFields()
        {
            cmbcategory.SelectedIndex = -1;
            cmbproductid.Items.Clear();
            lblproductname.Text = "Name:";
            lblprice.Text = "0.00";
            numquantity.Value = 0;
        }
    }
}