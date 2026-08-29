using System;
using System.Windows.Forms;

namespace Project_final
{
    public partial class Form3 : Form
    {
        private UserControl currentControl = null;
        private static string connectionString =
            "User Id=system;Password=admin123;Data Source=localhost:1521/xe;";
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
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

                uc.Location = new System.Drawing.Point(205, 53);
                uc.Size = new System.Drawing.Size(769, 594);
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

        private void btnaddusers_Click(object sender, EventArgs e)
        {
            ShowControl(new AdminAddUsers());
        }

        private void btnaddcatagories_Click(object sender, EventArgs e)
        {
            ShowControl(new AdminAddCategories());
        }

        private void btnaddproducts_Click(object sender, EventArgs e)
        {
            ShowControl(new AdminAddProducts());
        }

        private void btncustomers_Click(object sender, EventArgs e)
        {
            ShowControl(new AllCustomers());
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

        private void btnx_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}