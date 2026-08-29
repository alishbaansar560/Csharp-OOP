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
    public partial class Form1 : Form
    {
        public class UserAccount
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }
        //ADD THESE TWO LINES HERE:
            public static decimal currentBalance = 1000;

        public static List<string> historyList = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            // 1. Create an object (instance) of Form2
            Form7 registerWindow = new Form7();

            // 2. Tell that object to show itself on the screen
            registerWindow.Show();
            this.Hide();
        }
     
            // This list simulates your database of registered users
            List<UserAccount> registeredUsers = new List<UserAccount>()
    {
        new UserAccount { },
  
    };
        private void btnlogin_Click(object sender, EventArgs e)
        {
            // 1. Get the text from your textboxes
            string user = txtusername.Text;
            string pass = txtpassword.Text;

            // 2. The Condition: Only allow specific credentials
            if (user == "admin" && pass == "123")
            {
                // Success: Open Menu and Hide Login
                MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form3 menu = new Form3();
                menu.Show();
                this.Hide();
            }
            else
            {
                // Fail: Show error and clear password box
                MessageBox.Show("Invalid Username or Password!", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtpassword.Clear();
                txtusername.Focus();
            }
        }
        private void btncancel_Click(object sender, EventArgs e)
        {
            // This closes the entire application and releases all memory
            Application.Exit();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
    }

