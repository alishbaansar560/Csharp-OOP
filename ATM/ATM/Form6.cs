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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        
            // Example: Adding a row when the user opens the history
private void Form4_Load(object sender, EventArgs e)
        {
            // Adding a manual row: Date, Type, Amount
            dataGridhistory.Rows.Add(DateTime.Now.ToString(), "Withdrawal", "-$50.00");
        }

        private void btncalcel_Click(object sender, EventArgs e)
        {

            Form3 menu = new Form3();
            menu.Show();
            this.Close();
        
        }

        private void lbltansactionalhistory_Click(object sender, EventArgs e)
        {

        }
    }
    }

