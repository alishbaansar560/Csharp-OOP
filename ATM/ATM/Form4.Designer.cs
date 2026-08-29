namespace ATM
{
    partial class Form4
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
            this.lblaskdeposit = new System.Windows.Forms.Label();
            this.lblenteramount = new System.Windows.Forms.Label();
            this.txtenteramount = new System.Windows.Forms.TextBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbldeposit = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblaskdeposit
            // 
            this.lblaskdeposit.AutoSize = true;
            this.lblaskdeposit.Font = new System.Drawing.Font("Lucida Bright", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblaskdeposit.Location = new System.Drawing.Point(23, 246);
            this.lblaskdeposit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblaskdeposit.Name = "lblaskdeposit";
            this.lblaskdeposit.Size = new System.Drawing.Size(735, 41);
            this.lblaskdeposit.TabIndex = 1;
            this.lblaskdeposit.Text = "How much money you want to deposit?";
            // 
            // lblenteramount
            // 
            this.lblenteramount.AutoSize = true;
            this.lblenteramount.Font = new System.Drawing.Font("Lucida Bright", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblenteramount.Location = new System.Drawing.Point(67, 313);
            this.lblenteramount.Name = "lblenteramount";
            this.lblenteramount.Size = new System.Drawing.Size(215, 31);
            this.lblenteramount.TabIndex = 2;
            this.lblenteramount.Text = "Enter Amount:";
            // 
            // txtenteramount
            // 
            this.txtenteramount.Font = new System.Drawing.Font("Lucida Bright", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtenteramount.Location = new System.Drawing.Point(320, 304);
            this.txtenteramount.Name = "txtenteramount";
            this.txtenteramount.Size = new System.Drawing.Size(269, 40);
            this.txtenteramount.TabIndex = 3;
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.Maroon;
            this.btnsave.Font = new System.Drawing.Font("Lucida Bright", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.Location = new System.Drawing.Point(708, 501);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(156, 57);
            this.btnsave.TabIndex = 4;
            this.btnsave.Text = "Save";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkCyan;
            this.panel1.Controls.Add(this.lbldeposit);
            this.panel1.Location = new System.Drawing.Point(27, 64);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(887, 94);
            this.panel1.TabIndex = 14;
            // 
            // lbldeposit
            // 
            this.lbldeposit.AutoSize = true;
            this.lbldeposit.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldeposit.Location = new System.Drawing.Point(268, 27);
            this.lbldeposit.Name = "lbldeposit";
            this.lbldeposit.Size = new System.Drawing.Size(345, 41);
            this.lbldeposit.TabIndex = 0;
            this.lbldeposit.Text = "ATM DEPOSITION";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Maroon;
            this.button1.Location = new System.Drawing.Point(774, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(140, 46);
            this.button1.TabIndex = 13;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 662);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.txtenteramount);
            this.Controls.Add(this.lblenteramount);
            this.Controls.Add(this.lblaskdeposit);
            this.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblaskdeposit;
        private System.Windows.Forms.Label lblenteramount;
        private System.Windows.Forms.TextBox txtenteramount;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbldeposit;
        private System.Windows.Forms.Button button1;
    }
}