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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btntransactionhist_Click(object sender, EventArgs e)
        {
        
            // 1. Create an instance of your history form (Form6)
            Form6 history = new Form6();

            // 2. Show the history form
            history.Show();

            // 3. Hide this Menu form
            this.Hide();
        }
        
            private void btndeposit_Click(object sender, EventArgs e)
        {
            Form4 deposit = new Form4();
            deposit.Show();
            this.Hide();
        }

        private void btnwithdraw_Click(object sender, EventArgs e)
        {
            // This simply opens Form5 (the Withdrawal screen)
            Form5 withdrawScreen = new Form5();
            withdrawScreen.Show();
            this.Hide();
            decimal withdrawAmount;
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
    }
    
    

