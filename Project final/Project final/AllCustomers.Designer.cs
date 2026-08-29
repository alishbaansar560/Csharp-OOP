namespace Project_final
{
    partial class AllCustomers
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblallcustomers = new System.Windows.Forms.Label();
            this.dgvallcustomers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvallcustomers)).BeginInit();
            this.SuspendLayout();
            // 
            // lblallcustomers
            // 
            this.lblallcustomers.AutoSize = true;
            this.lblallcustomers.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblallcustomers.Location = new System.Drawing.Point(28, 26);
            this.lblallcustomers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblallcustomers.Name = "lblallcustomers";
            this.lblallcustomers.Size = new System.Drawing.Size(186, 28);
            this.lblallcustomers.TabIndex = 2;
            this.lblallcustomers.Text = "All Customers";
            // 
            // dgvallcustomers
            // 
            this.dgvallcustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvallcustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvallcustomers.Location = new System.Drawing.Point(18, 80);
            this.dgvallcustomers.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvallcustomers.Name = "dgvallcustomers";
            this.dgvallcustomers.RowHeadersWidth = 62;
            this.dgvallcustomers.Size = new System.Drawing.Size(1119, 826);
            this.dgvallcustomers.TabIndex = 3;
            // 
            // AllCustomers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvallcustomers);
            this.Controls.Add(this.lblallcustomers);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AllCustomers";
            this.Size = new System.Drawing.Size(1154, 929);
            this.Load += new System.EventHandler(this.AllCustomers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvallcustomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblallcustomers;
        private System.Windows.Forms.DataGridView dgvallcustomers;
    }
}
