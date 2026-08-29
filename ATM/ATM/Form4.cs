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
    public partial class Form4 : Form
    {
        public static decimal currentBalance = 1000; // Starting balance of $1000
        public Form4()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
           
            // 1. Try to convert the textbox text to a number
            if (decimal.TryParse(txtenteramount.Text, out decimal depositAmount))
            {
                if (depositAmount > 0)
                {
                    // 2. Add to the global balance in Form1
                    Form1.currentBalance += depositAmount;

                    // 3. Record the transaction for your history list
                    Form1.historyList.Add(DateTime.Now.ToString() + " | Deposit | +" + depositAmount.ToString("C"));

                    MessageBox.Show("Successfully deposited: " + depositAmount.ToString("C") +
                                    "\nNew Balance: " + Form1.currentBalance.ToString("C"));

                    // 4. Go back to the Menu
                    Form3 menu = new Form3();
                    menu.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Please enter an amount greater than zero.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric amount.");
            }
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
           
            Form3 menu = new Form3();
            menu.Show();
            this.Close();
        }
    }
    }
    

