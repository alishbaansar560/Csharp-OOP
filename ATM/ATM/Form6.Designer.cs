namespace ATM
{
    partial class Form6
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
            this.lblhistory = new System.Windows.Forms.Label();
            this.dataGridhistory = new System.Windows.Forms.DataGridView();
            this.Date = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Time = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Amount = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbltransectionalhistory = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridhistory)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblhistory
            // 
            this.lblhistory.AutoSize = true;
            this.lblhistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhistory.Location = new System.Drawing.Point(25, 197);
            this.lblhistory.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblhistory.Name = "lblhistory";
            this.lblhistory.Size = new System.Drawing.Size(146, 32);
            this.lblhistory.TabIndex = 2;
            this.lblhistory.Text = "HISTORY:";
            // 
            // dataGridhistory
            // 
            this.dataGridhistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridhistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Date,
            this.Time,
            this.Amount});
            this.dataGridhistory.Location = new System.Drawing.Point(15, 267);
            this.dataGridhistory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridhistory.Name = "dataGridhistory";
            this.dataGridhistory.RowHeadersWidth = 51;
            this.dataGridhistory.RowTemplate.Height = 24;
            this.dataGridhistory.Size = new System.Drawing.Size(1048, 581);
            this.dataGridhistory.TabIndex = 3;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date & Time";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            this.Date.Width = 125;
            // 
            // Time
            // 
            this.Time.HeaderText = "Transaction Type";
            this.Time.MinimumWidth = 6;
            this.Time.Name = "Time";
            this.Time.ReadOnly = true;
            this.Time.Width = 125;
            // 
            // Amount
            // 
            this.Amount.HeaderText = "Amount";
            this.Amount.MinimumWidth = 6;
            this.Amount.Name = "Amount";
            this.Amount.ReadOnly = true;
            this.Amount.Width = 125;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkCyan;
            this.panel1.Controls.Add(this.lbltransectionalhistory);
            this.panel1.Location = new System.Drawing.Point(15, 64);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1057, 94);
            this.panel1.TabIndex = 14;
            // 
            // lbltransectionalhistory
            // 
            this.lbltransectionalhistory.AutoSize = true;
            this.lbltransectionalhistory.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltransectionalhistory.Location = new System.Drawing.Point(196, 21);
            this.lbltransectionalhistory.Name = "lbltransectionalhistory";
            this.lbltransectionalhistory.Size = new System.Drawing.Size(612, 41);
            this.lbltransectionalhistory.TabIndex = 0;
            this.lbltransectionalhistory.Text = "ATM TRANSECTIONAL HISTORY";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Maroon;
            this.button1.Location = new System.Drawing.Point(932, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(140, 46);
            this.button1.TabIndex = 13;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1089, 870);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridhistory);
            this.Controls.Add(this.lblhistory);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form6";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridhistory)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblhistory;
        private System.Windows.Forms.DataGridView dataGridhistory;
        private System.Windows.Forms.DataGridViewButtonColumn Date;
        private System.Windows.Forms.DataGridViewButtonColumn Time;
        private System.Windows.Forms.DataGridViewButtonColumn Amount;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbltransectionalhistory;
        private System.Windows.Forms.Button button1;
    }
}