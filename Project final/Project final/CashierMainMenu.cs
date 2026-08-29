using System;
using System.Windows.Forms;

namespace Project_final
{
    public partial class CashierMainForm : Form
    {
        private UserControl currentControl = null;

        public CashierMainForm()
        {
            InitializeComponent();
        }

        private void CashierMainForm_Load(object sender, EventArgs e)
        {
            ShowControl(new Admindashboard());
        }

        private void ShowControl(UserControl uc)
        {
            if (currentControl != null)
            {
                this.Controls.Remove(currentControl);
                currentControl.Dispose();
            }

            uc.Location = new System.Drawing.Point(293, 59);
            uc.Size = new System.Drawing.Size(770, 620);
            uc.Anchor = AnchorStyles.Top | AnchorStyles.Left |
                          AnchorStyles.Right | AnchorStyles.Bottom;

            this.Controls.Add(uc);
            uc.BringToFront();
            currentControl = uc;
        }

        private void btndashboard_Click(object sender, EventArgs e)
        {
            ShowControl(new Admindashboard());
        }

        private void btncustomers_Click(object sender, EventArgs e)
        {
            ShowControl(new AllCustomers());
        }

        private void btnorder_Click(object sender, EventArgs e)
        {
            ShowControl(new CashierOrder());
        }

        private void btnaddproducts_Click(object sender, EventArgs e)
        {
            ShowControl(new AdminAddProducts());
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new Form1().Show();
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}