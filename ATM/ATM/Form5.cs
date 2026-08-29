using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATM
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
        
            // Check if the textbox is empty first
            if (string.IsNullOrWhiteSpace(txtamount.Text))
            {
                MessageBox.Show("Please enter an amount.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Try to convert the text to a number
            if (decimal.TryParse(txtamount.Text, out decimal amountToWithdraw))
            {
                // 1. Check if the amount is greater than zero
                if (amountToWithdraw <= 0)
                {
                    MessageBox.Show("Please enter an amount greater than 0.", "Invalid Amount");
                }
                // 2. Check if user has enough money (Example balance: 1000)
                else if (amountToWithdraw > 1000)
                {
                    MessageBox.Show("Insufficient funds in your account.", "Transaction Failed");
                }
                else
                {
                    // Success logic
                    MessageBox.Show($"Successfully withdrawn: {amountToWithdraw:C}", "Success");
                    this.Close(); // Closes the window after success
                }
            }
            else
            {
                MessageBox.Show("Please enter numbers only.", "Format Error");
            }
        
    }

        
            private void btnCancel_Click(object sender, EventArgs e)
        {
            // This will close Form5 and return to the previous screen
            this.Close();
        }

       // Change 'EventArgs e' to 'CancelEventArgs e'
        // Change 'TextChanged' to 'Validating'
            private void txtamount_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!decimal.TryParse(txtamount.Text, out _) && txtamount.Text != "")
            {
                e.Cancel = true;
                MessageBox.Show("Please enter a valid number.", "Input Error");
            }
        }

        private void btncancel_Click_1(object sender, EventArgs e)
        {

            Form3 menu = new Form3();
            menu.Show();
            this.Close();
        }
    }
    }
    
    
    
    

