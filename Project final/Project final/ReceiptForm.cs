using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project_final
{
    public partial class ReceiptForm : Form
    {
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";
        public ReceiptForm()
        {
            InitializeComponent();
        }

        public void SetReceiptData(DataGridView dgvOrders,
                                   decimal totalPrice,
                                   decimal paidAmount,
                                   decimal changeAmount)
        {
            string receipt = "";

            receipt += "==============================\n";
            receipt += " POS SYSTEM & RETAILING SYSTEM\n";
            receipt += "       Cashier Portal\n";
            receipt += "==============================\n\n";

            receipt += "Date: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt") + "\n";
            receipt += "------------------------------\n";

            receipt += String.Format("{0,-15}{1,-5}{2,10}\n",
                                     "Product", "Qty", "Subtotal");

            receipt += "------------------------------\n";

            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if (row.IsNewRow) continue;

                receipt += String.Format("{0,-15}{1,-5}{2,10}\n",
                    row.Cells["name"].Value?.ToString(),
                    row.Cells["qty"].Value?.ToString(),
                    row.Cells["total"].Value?.ToString());
            }

            receipt += "------------------------------\n";
            receipt += $"TOTAL:       ${totalPrice:F2}\n";
            receipt += $"PAID:        ${paidAmount:F2}\n";
            receipt += $"CHANGE:      ${changeAmount:F2}\n";
            receipt += "==============================\n";
            receipt += "   Thank you, come again!\n";
            receipt += "==============================\n";

            txtReceipt.Text = receipt;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Printing Receipt...");
        }

      

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}