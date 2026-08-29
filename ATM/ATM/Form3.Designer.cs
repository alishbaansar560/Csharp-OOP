namespace ATM
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btntransactionhist = new System.Windows.Forms.Button();
            this.btnwithdraw = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.btndeposit = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblmainmenu = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btntransactionhist
            // 
            this.btntransactionhist.BackColor = System.Drawing.Color.Maroon;
            this.btntransactionhist.Location = new System.Drawing.Point(45, 209);
            this.btntransactionhist.Margin = new System.Windows.Forms.Padding(4);
            this.btntransactionhist.Name = "btntransactionhist";
            this.btntransactionhist.Size = new System.Drawing.Size(474, 66);
            this.btntransactionhist.TabIndex = 2;
            this.btntransactionhist.Text = "TRANSACTIONS HISTORY";
            this.btntransactionhist.UseVisualStyleBackColor = false;
            this.btntransactionhist.Click += new System.EventHandler(this.btntransactionhist_Click);
            // 
            // btnwithdraw
            // 
            this.btnwithdraw.BackColor = System.Drawing.Color.Maroon;
            this.btnwithdraw.Location = new System.Drawing.Point(45, 404);
            this.btnwithdraw.Margin = new System.Windows.Forms.Padding(4);
            this.btnwithdraw.Name = "btnwithdraw";
            this.btnwithdraw.Size = new System.Drawing.Size(474, 59);
            this.btnwithdraw.TabIndex = 4;
            this.btnwithdraw.Text = "WITHDRAW MONEY";
            this.btnwithdraw.UseVisualStyleBackColor = false;
            this.btnwithdraw.Click += new System.EventHandler(this.btnwithdraw_Click);
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.Maroon;
            this.btnlogout.Location = new System.Drawing.Point(45, 496);
            this.btnlogout.Margin = new System.Windows.Forms.Padding(4);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(474, 58);
            this.btnlogout.TabIndex = 5;
            this.btnlogout.Text = "LOG OUT";
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnexit_Click);
            // 
            // btndeposit
            // 
            this.btndeposit.BackColor = System.Drawing.Color.Maroon;
            this.btndeposit.Location = new System.Drawing.Point(45, 308);
            this.btndeposit.Margin = new System.Windows.Forms.Padding(4);
            this.btndeposit.Name = "btndeposit";
            this.btndeposit.Size = new System.Drawing.Size(474, 62);
            this.btndeposit.TabIndex = 3;
            this.btndeposit.Text = "DEPOSIT MONEY";
            this.btndeposit.UseVisualStyleBackColor = false;
            this.btndeposit.Click += new System.EventHandler(this.btndeposit_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkCyan;
            this.panel2.Controls.Add(this.lblmainmenu);
            this.panel2.Location = new System.Drawing.Point(27, 64);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(860, 94);
            this.panel2.TabIndex = 14;
            // 
            // lblmainmenu
            // 
            this.lblmainmenu.AutoSize = true;
            this.lblmainmenu.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmainmenu.Location = new System.Drawing.Point(280, 31);
            this.lblmainmenu.Name = "lblmainmenu";
            this.lblmainmenu.Size = new System.Drawing.Size(341, 41);
            this.lblmainmenu.TabIndex = 0;
            this.lblmainmenu.Text = "ATM MAIN MENU";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Maroon;
            this.button1.Location = new System.Drawing.Point(756, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(140, 46);
            this.button1.TabIndex = 15;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 615);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.btnwithdraw);
            this.Controls.Add(this.btndeposit);
            this.Controls.Add(this.btntransactionhist);
            this.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form3";
            this.Text = "Form3";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btntransactionhist;
        private System.Windows.Forms.Button btnwithdraw;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.Button btndeposit;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblmainmenu;
        private System.Windows.Forms.Button button1;
    }
}