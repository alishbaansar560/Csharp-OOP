namespace Project_final
{
    partial class CashierMainForm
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
            this.lblcashierportal = new System.Windows.Forms.Label();
            this.btnx = new System.Windows.Forms.Button();
            this.panelMainContainer = new System.Windows.Forms.Panel();
            this.btnlogout = new System.Windows.Forms.Button();
            this.btncustomers = new System.Windows.Forms.Button();
            this.btnorder = new System.Windows.Forms.Button();
            this.btnaddproducts = new System.Windows.Forms.Button();
            this.lblwelcomecashier = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btndashboard = new System.Windows.Forms.Button();
            this.panelMainContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblcashierportal
            // 
            this.lblcashierportal.AutoSize = true;
            this.lblcashierportal.Font = new System.Drawing.Font("Elephant", 13.8F, System.Drawing.FontStyle.Bold);
            this.lblcashierportal.Location = new System.Drawing.Point(30, 26);
            this.lblcashierportal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblcashierportal.Name = "lblcashierportal";
            this.lblcashierportal.Size = new System.Drawing.Size(913, 37);
            this.lblcashierportal.TabIndex = 10;
            this.lblcashierportal.Text = "POS SYSTEM and RETAILING SYSTEM | Cashier Portal";
            // 
            // btnx
            // 
            this.btnx.BackColor = System.Drawing.Color.Maroon;
            this.btnx.Font = new System.Drawing.Font("Elephant", 12F, System.Drawing.FontStyle.Bold);
            this.btnx.Location = new System.Drawing.Point(1468, 17);
            this.btnx.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnx.Name = "btnx";
            this.btnx.Size = new System.Drawing.Size(105, 48);
            this.btnx.TabIndex = 9;
            this.btnx.Text = "X";
            this.btnx.UseVisualStyleBackColor = false;
            this.btnx.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelMainContainer
            // 
            this.panelMainContainer.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panelMainContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMainContainer.Controls.Add(this.btnlogout);
            this.panelMainContainer.Controls.Add(this.btncustomers);
            this.panelMainContainer.Controls.Add(this.btnorder);
            this.panelMainContainer.Controls.Add(this.btnaddproducts);
            this.panelMainContainer.Controls.Add(this.lblwelcomecashier);
            this.panelMainContainer.Controls.Add(this.pictureBox1);
            this.panelMainContainer.Controls.Add(this.btndashboard);
            this.panelMainContainer.Location = new System.Drawing.Point(3, 91);
            this.panelMainContainer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelMainContainer.Name = "panelMainContainer";
            this.panelMainContainer.Size = new System.Drawing.Size(428, 950);
            this.panelMainContainer.TabIndex = 8;
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.DarkCyan;
            this.btnlogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F);
            this.btnlogout.ForeColor = System.Drawing.Color.White;
            this.btnlogout.Location = new System.Drawing.Point(78, 812);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(280, 49);
            this.btnlogout.TabIndex = 0;
            this.btnlogout.Text = "LOG OUT";
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // btncustomers
            // 
            this.btncustomers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btncustomers.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btncustomers.Location = new System.Drawing.Point(68, 418);
            this.btncustomers.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btncustomers.Name = "btncustomers";
            this.btncustomers.Size = new System.Drawing.Size(280, 49);
            this.btncustomers.TabIndex = 1;
            this.btncustomers.Text = "Customers";
            this.btncustomers.Click += new System.EventHandler(this.btncustomers_Click);
            // 
            // btnorder
            // 
            this.btnorder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnorder.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnorder.Location = new System.Drawing.Point(68, 512);
            this.btnorder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnorder.Name = "btnorder";
            this.btnorder.Size = new System.Drawing.Size(280, 49);
            this.btnorder.TabIndex = 2;
            this.btnorder.Text = "Orders";
            this.btnorder.Click += new System.EventHandler(this.btnorder_Click);
            // 
            // btnaddproducts
            // 
            this.btnaddproducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnaddproducts.ForeColor = System.Drawing.Color.White;
            this.btnaddproducts.Location = new System.Drawing.Point(68, 608);
            this.btnaddproducts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnaddproducts.Name = "btnaddproducts";
            this.btnaddproducts.Size = new System.Drawing.Size(280, 49);
            this.btnaddproducts.TabIndex = 3;
            this.btnaddproducts.Text = "Add Products";
            this.btnaddproducts.Click += new System.EventHandler(this.btnaddproducts_Click);
            // 
            // lblwelcomecashier
            // 
            this.lblwelcomecashier.AutoSize = true;
            this.lblwelcomecashier.Font = new System.Drawing.Font("Lucida Bright", 12F);
            this.lblwelcomecashier.ForeColor = System.Drawing.Color.White;
            this.lblwelcomecashier.Location = new System.Drawing.Point(111, 243);
            this.lblwelcomecashier.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblwelcomecashier.Name = "lblwelcomecashier";
            this.lblwelcomecashier.Size = new System.Drawing.Size(217, 28);
            this.lblwelcomecashier.TabIndex = 4;
            this.lblwelcomecashier.Text = "Welcome, Cashier";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Project_final.Properties.Resources.qqq;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Image = global::Project_final.Properties.Resources.qqq;
            this.pictureBox1.Location = new System.Drawing.Point(104, 25);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(244, 249);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // btndashboard
            // 
            this.btndashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btndashboard.ForeColor = System.Drawing.Color.White;
            this.btndashboard.Location = new System.Drawing.Point(68, 331);
            this.btndashboard.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btndashboard.Name = "btndashboard";
            this.btndashboard.Size = new System.Drawing.Size(280, 49);
            this.btndashboard.TabIndex = 6;
            this.btndashboard.Text = "Dashboard";
            this.btndashboard.Click += new System.EventHandler(this.btndashboard_Click);
            // 
            // CashierMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1580, 1023);
            this.Controls.Add(this.panelMainContainer);
            this.Controls.Add(this.btnx);
            this.Controls.Add(this.lblcashierportal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "CashierMainForm";
            this.Load += new System.EventHandler(this.CashierMainForm_Load);
            this.panelMainContainer.ResumeLayout(false);
            this.panelMainContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblcashierportal;
        private System.Windows.Forms.Button btnx;
        private System.Windows.Forms.Panel panelMainContainer;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btncustomers;
        private System.Windows.Forms.Button btnorder;
        private System.Windows.Forms.Button btnaddproducts;
        private System.Windows.Forms.Label lblwelcomecashier;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btndashboard;
    }
}