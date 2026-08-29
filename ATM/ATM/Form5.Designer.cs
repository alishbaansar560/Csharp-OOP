namespace ATM
{
    partial class Form5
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
            this.lblwithdrawnmoney = new System.Windows.Forms.Label();
            this.lblenterwithdrawmoney = new System.Windows.Forms.Label();
            this.txtamount = new System.Windows.Forms.TextBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblwithdraw = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblwithdrawnmoney
            // 
            this.lblwithdrawnmoney.AutoSize = true;
            this.lblwithdrawnmoney.Font = new System.Drawing.Font("Lucida Bright", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblwithdrawnmoney.Location = new System.Drawing.Point(40, 242);
            this.lblwithdrawnmoney.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblwithdrawnmoney.Name = "lblwithdrawnmoney";
            this.lblwithdrawnmoney.Size = new System.Drawing.Size(746, 42);
            this.lblwithdrawnmoney.TabIndex = 2;
            this.lblwithdrawnmoney.Text = "How much money you want to withdraw?";
            // 
            // lblenterwithdrawmoney
            // 
            this.lblenterwithdrawmoney.AutoSize = true;
            this.lblenterwithdrawmoney.Font = new System.Drawing.Font("Lucida Bright", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblenterwithdrawmoney.Location = new System.Drawing.Point(107, 315);
            this.lblenterwithdrawmoney.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblenterwithdrawmoney.Name = "lblenterwithdrawmoney";
            this.lblenterwithdrawmoney.Size = new System.Drawing.Size(323, 47);
            this.lblenterwithdrawmoney.TabIndex = 3;
            this.lblenterwithdrawmoney.Text = "Enter Amount:";
            // 
            // txtamount
            // 
            this.txtamount.Font = new System.Drawing.Font("Lucida Bright", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtamount.Location = new System.Drawing.Point(341, 312);
            this.txtamount.MaxLength = 7;
            this.txtamount.Name = "txtamount";
            this.txtamount.Size = new System.Drawing.Size(420, 40);
            this.txtamount.TabIndex = 4;
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.Maroon;
            this.btnsave.Font = new System.Drawing.Font("Lucida Bright", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.Location = new System.Drawing.Point(747, 497);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(147, 67);
            this.btnsave.TabIndex = 6;
            this.btnsave.Text = "Save";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkCyan;
            this.panel1.Controls.Add(this.lblwithdraw);
            this.panel1.Location = new System.Drawing.Point(23, 64);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(895, 94);
            this.panel1.TabIndex = 14;
            // 
            // lblwithdraw
            // 
            this.lblwithdraw.AutoSize = true;
            this.lblwithdraw.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblwithdraw.Location = new System.Drawing.Point(279, 24);
            this.lblwithdraw.Name = "lblwithdraw";
            this.lblwithdraw.Size = new System.Drawing.Size(402, 41);
            this.lblwithdraw.TabIndex = 0;
            this.lblwithdraw.Text = "ATM WITHDRAWING";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Maroon;
            this.button1.Location = new System.Drawing.Point(778, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(140, 46);
            this.button1.TabIndex = 13;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(929, 622);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.txtamount);
            this.Controls.Add(this.lblenterwithdrawmoney);
            this.Controls.Add(this.lblwithdrawnmoney);
            this.Font = new System.Drawing.Font("Lucida Bright", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form5";
            this.Text = "Form5";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblwithdrawnmoney;
        private System.Windows.Forms.Label lblenterwithdrawmoney;
        private System.Windows.Forms.TextBox txtamount;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblwithdraw;
        private System.Windows.Forms.Button button1;
    }
}