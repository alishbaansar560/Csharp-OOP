using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client; 
using System.Windows.Forms;

namespace database
{
    public partial class SplashForm : Form
    {
        
            int startPoint = 0;

            public System.Windows.Forms.ProgressBar MyProgressBar;
            public System.Windows.Forms.Label PercentageLabel;
            private System.Windows.Forms.Timer timer1;

            public SplashForm()
            {
                InitializeComponent();
                ApplyNavyTheme();
            }

            private void ApplyNavyTheme()
            {
                this.BackColor = System.Drawing.Color.Navy;
                this.PercentageLabel.ForeColor = System.Drawing.Color.White;
            }

            private void timer1_Tick(object sender, EventArgs e)
            {
                startPoint += 1;
                MyProgressBar.Value = startPoint;
                PercentageLabel.Text = "" + startPoint + "%";

                if (MyProgressBar.Value == 100)
                {
                    MyProgressBar.Value = 0;
                    timer1.Stop();
                    LoginForm login = new LoginForm();
                    login.Show();
                    this.Hide();
                }
            }

            private void SplashForm_Load(object sender, EventArgs e)
            {
                timer1.Start();
            }
        }
    }
