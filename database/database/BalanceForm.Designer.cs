namespace database
{
    partial class BalanceForm
    {
      
            private System.ComponentModel.IContainer components = null;
            protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }

            #region Windows Form Designer generated code
            private void InitializeComponent()
            {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnx = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAccNum = new System.Windows.Forms.Label();
            this.lblBalanceDisplay = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.panelHeader.Controls.Add(this.btnx);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(520, 80);
            this.panelHeader.TabIndex = 3;
            // 
            // btnx
            // 
            this.btnx.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnx.Location = new System.Drawing.Point(401, 14);
            this.btnx.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnx.Name = "btnx";
            this.btnx.Size = new System.Drawing.Size(106, 32);
            this.btnx.TabIndex = 5;
            this.btnx.Text = "X";
            this.btnx.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(122, 26);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(243, 33);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ACCOUNT BALANCE";
            // 
            // lblAccNum
            // 
            this.lblAccNum.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblAccNum.ForeColor = System.Drawing.Color.Navy;
            this.lblAccNum.Location = new System.Drawing.Point(100, 130);
            this.lblAccNum.Name = "lblAccNum";
            this.lblAccNum.Size = new System.Drawing.Size(100, 23);
            this.lblAccNum.TabIndex = 2;
            this.lblAccNum.Text = "Account Number Display";
            // 
            // lblBalanceDisplay
            // 
            this.lblBalanceDisplay.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblBalanceDisplay.ForeColor = System.Drawing.Color.Navy;
            this.lblBalanceDisplay.Location = new System.Drawing.Point(100, 180);
            this.lblBalanceDisplay.Name = "lblBalanceDisplay";
            this.lblBalanceDisplay.Size = new System.Drawing.Size(100, 23);
            this.lblBalanceDisplay.TabIndex = 1;
            this.lblBalanceDisplay.Text = "Balance: $0.00";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(180, 240);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 35);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "BACK";
            this.btnBack.UseVisualStyleBackColor = false;
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Arial", 12F);
            this.txtAmount.Location = new System.Drawing.Point(206, 180);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(220, 26);
            this.txtAmount.TabIndex = 4;
            // 
            // BalanceForm
            // 
            this.ClientSize = new System.Drawing.Size(520, 420);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblBalanceDisplay);
            this.Controls.Add(this.lblAccNum);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BalanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
           // this.Load += new System.EventHandler(this.BalanceForm_Load_1);
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

            }
            #endregion
            private System.Windows.Forms.Panel panelHeader;
            private System.Windows.Forms.Label lblTitle;
            public System.Windows.Forms.Label lblAccNum;
            public System.Windows.Forms.Label lblBalanceDisplay;
            private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnx;
        private System.Windows.Forms.TextBox txtAmount;
    }
    }