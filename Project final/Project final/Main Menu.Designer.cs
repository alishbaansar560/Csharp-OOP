namespace Project_final
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbladminportal = new System.Windows.Forms.Label();
            this.btnx = new System.Windows.Forms.Button();
            this.mainContentpanel = new System.Windows.Forms.Panel();
            this.btnlogout = new System.Windows.Forms.Button();
            this.btnaddusers = new System.Windows.Forms.Button();
            this.btnaddcatagories = new System.Windows.Forms.Button();
            this.btnaddproducts = new System.Windows.Forms.Button();
            this.btncustomers = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btndashboard = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.mainContentpanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lbladminportal);
            this.panel1.Controls.Add(this.btnx);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1480, 82);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lbladminportal
            // 
            this.lbladminportal.AutoSize = true;
            this.lbladminportal.Font = new System.Drawing.Font("Elephant", 13.8F, System.Drawing.FontStyle.Bold);
            this.lbladminportal.Location = new System.Drawing.Point(14, 3);
            this.lbladminportal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbladminportal.Name = "lbladminportal";
            this.lbladminportal.Size = new System.Drawing.Size(894, 37);
            this.lbladminportal.TabIndex = 0;
            this.lbladminportal.Text = "POS SYSTEM and RETAILING SYSTEM | Admin Portal";
            // 
            // btnx
            // 
            this.btnx.BackColor = System.Drawing.Color.Maroon;
            this.btnx.Font = new System.Drawing.Font("Elephant", 12F, System.Drawing.FontStyle.Bold);
            this.btnx.Location = new System.Drawing.Point(1364, 6);
            this.btnx.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnx.Name = "btnx";
            this.btnx.Size = new System.Drawing.Size(105, 48);
            this.btnx.TabIndex = 1;
            this.btnx.Text = "X";
            this.btnx.UseVisualStyleBackColor = false;
            this.btnx.Click += new System.EventHandler(this.btnx_Click);
            // 
            // mainContentpanel
            // 
            this.mainContentpanel.BackColor = System.Drawing.Color.DarkSlateGray;
            this.mainContentpanel.Controls.Add(this.btnlogout);
            this.mainContentpanel.Controls.Add(this.btnaddusers);
            this.mainContentpanel.Controls.Add(this.btnaddcatagories);
            this.mainContentpanel.Controls.Add(this.btnaddproducts);
            this.mainContentpanel.Controls.Add(this.btncustomers);
            this.mainContentpanel.Controls.Add(this.label1);
            this.mainContentpanel.Controls.Add(this.pictureBox1);
            this.mainContentpanel.Controls.Add(this.btndashboard);
            this.mainContentpanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.mainContentpanel.Location = new System.Drawing.Point(0, 82);
            this.mainContentpanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.mainContentpanel.Name = "mainContentpanel";
            this.mainContentpanel.Size = new System.Drawing.Size(303, 913);
            this.mainContentpanel.TabIndex = 1;
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.DarkCyan;
            this.btnlogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F);
            this.btnlogout.ForeColor = System.Drawing.Color.White;
            this.btnlogout.Location = new System.Drawing.Point(3, 837);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(280, 49);
            this.btnlogout.TabIndex = 0;
            this.btnlogout.Text = "LOG OUT";
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // btnaddusers
            // 
            this.btnaddusers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnaddusers.ForeColor = System.Drawing.Color.White;
            this.btnaddusers.Location = new System.Drawing.Point(0, 340);
            this.btnaddusers.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnaddusers.Name = "btnaddusers";
            this.btnaddusers.Size = new System.Drawing.Size(280, 49);
            this.btnaddusers.TabIndex = 1;
            this.btnaddusers.Text = "Add Users";
            this.btnaddusers.Click += new System.EventHandler(this.btnaddusers_Click);
            // 
            // btnaddcatagories
            // 
            this.btnaddcatagories.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnaddcatagories.ForeColor = System.Drawing.Color.White;
            this.btnaddcatagories.Location = new System.Drawing.Point(0, 417);
            this.btnaddcatagories.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnaddcatagories.Name = "btnaddcatagories";
            this.btnaddcatagories.Size = new System.Drawing.Size(280, 49);
            this.btnaddcatagories.TabIndex = 2;
            this.btnaddcatagories.Text = "Add Catagories";
            this.btnaddcatagories.Click += new System.EventHandler(this.btnaddcatagories_Click);
            // 
            // btnaddproducts
            // 
            this.btnaddproducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnaddproducts.ForeColor = System.Drawing.Color.White;
            this.btnaddproducts.Location = new System.Drawing.Point(0, 494);
            this.btnaddproducts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnaddproducts.Name = "btnaddproducts";
            this.btnaddproducts.Size = new System.Drawing.Size(280, 49);
            this.btnaddproducts.TabIndex = 3;
            this.btnaddproducts.Text = "Add Products";
            this.btnaddproducts.Click += new System.EventHandler(this.btnaddproducts_Click);
            // 
            // btncustomers
            // 
            this.btncustomers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btncustomers.ForeColor = System.Drawing.Color.White;
            this.btncustomers.Location = new System.Drawing.Point(0, 575);
            this.btncustomers.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btncustomers.Name = "btncustomers";
            this.btncustomers.Size = new System.Drawing.Size(280, 49);
            this.btncustomers.TabIndex = 4;
            this.btncustomers.Text = "Customers";
            this.btncustomers.Click += new System.EventHandler(this.btncustomers_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Bright", 12F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(46, 200);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(211, 28);
            this.label1.TabIndex = 5;
            this.label1.Text = "Welcome, Admin";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Project_final.Properties.Resources.qqq;
            this.pictureBox1.Location = new System.Drawing.Point(21, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(244, 249);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // btndashboard
            // 
            this.btndashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btndashboard.ForeColor = System.Drawing.Color.White;
            this.btndashboard.Location = new System.Drawing.Point(0, 260);
            this.btndashboard.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btndashboard.Name = "btndashboard";
            this.btndashboard.Size = new System.Drawing.Size(280, 49);
            this.btndashboard.TabIndex = 7;
            this.btndashboard.Text = "Dashboard";
            this.btndashboard.Click += new System.EventHandler(this.btndashboard_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1480, 995);
            this.Controls.Add(this.mainContentpanel);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.mainContentpanel.ResumeLayout(false);
            this.mainContentpanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnx;
        private System.Windows.Forms.Label lbladminportal;
        private System.Windows.Forms.Panel mainContentpanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btnaddusers;
        private System.Windows.Forms.Button btnaddcatagories;
        private System.Windows.Forms.Button btnaddproducts;
        private System.Windows.Forms.Button btncustomers;
        private System.Windows.Forms.Button btndashboard;
    }
}