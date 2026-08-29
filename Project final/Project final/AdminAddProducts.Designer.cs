namespace Project_final
{
    partial class AdminAddProducts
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvproducts = new System.Windows.Forms.DataGridView();
            this.lblallproducts = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnaddproduct = new System.Windows.Forms.Button();
            this.btnupdateproduct = new System.Windows.Forms.Button();
            this.btnclearproduct = new System.Windows.Forms.Button();
            this.btnremoveproduct = new System.Windows.Forms.Button();
            this.btnimport = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.picProductImage = new System.Windows.Forms.PictureBox();
            this.cmbstatus = new System.Windows.Forms.ComboBox();
            this.lblstatus = new System.Windows.Forms.Label();
            this.cmbcategory = new System.Windows.Forms.ComboBox();
            this.lblcategory = new System.Windows.Forms.Label();
            this.txtstock = new System.Windows.Forms.TextBox();
            this.lblstock = new System.Windows.Forms.Label();
            this.txtprice = new System.Windows.Forms.TextBox();
            this.lblprice = new System.Windows.Forms.Label();
            this.txtproductname = new System.Windows.Forms.TextBox();
            this.txtproductid = new System.Windows.Forms.TextBox();
            this.lblproductname = new System.Windows.Forms.Label();
            this.lblproductid = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproducts)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.dgvproducts);
            this.panel1.Controls.Add(this.lblallproducts);
            this.panel1.Location = new System.Drawing.Point(4, 5);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1138, 485);
            this.panel1.TabIndex = 0;
            // 
            // dgvproducts
            // 
            this.dgvproducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvproducts.Location = new System.Drawing.Point(24, 75);
            this.dgvproducts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvproducts.Name = "dgvproducts";
            this.dgvproducts.RowHeadersWidth = 62;
            this.dgvproducts.Size = new System.Drawing.Size(1098, 378);
            this.dgvproducts.TabIndex = 1;
            this.dgvproducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            // 
            // lblallproducts
            // 
            this.lblallproducts.AutoSize = true;
            this.lblallproducts.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblallproducts.Location = new System.Drawing.Point(38, 31);
            this.lblallproducts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblallproducts.Name = "lblallproducts";
            this.lblallproducts.Size = new System.Drawing.Size(163, 28);
            this.lblallproducts.TabIndex = 0;
            this.lblallproducts.Text = "All Products";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnaddproduct);
            this.panel2.Controls.Add(this.btnupdateproduct);
            this.panel2.Controls.Add(this.btnclearproduct);
            this.panel2.Controls.Add(this.btnremoveproduct);
            this.panel2.Controls.Add(this.btnimport);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.cmbstatus);
            this.panel2.Controls.Add(this.lblstatus);
            this.panel2.Controls.Add(this.cmbcategory);
            this.panel2.Controls.Add(this.lblcategory);
            this.panel2.Controls.Add(this.txtstock);
            this.panel2.Controls.Add(this.lblstock);
            this.panel2.Controls.Add(this.txtprice);
            this.panel2.Controls.Add(this.lblprice);
            this.panel2.Controls.Add(this.txtproductname);
            this.panel2.Controls.Add(this.txtproductid);
            this.panel2.Controls.Add(this.lblproductname);
            this.panel2.Controls.Add(this.lblproductid);
            this.panel2.Location = new System.Drawing.Point(4, 498);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1138, 431);
            this.panel2.TabIndex = 1;
            // 
            // btnaddproduct
            // 
            this.btnaddproduct.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnaddproduct.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddproduct.ForeColor = System.Drawing.Color.White;
            this.btnaddproduct.Location = new System.Drawing.Point(24, 309);
            this.btnaddproduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnaddproduct.Name = "btnaddproduct";
            this.btnaddproduct.Size = new System.Drawing.Size(192, 72);
            this.btnaddproduct.TabIndex = 28;
            this.btnaddproduct.Text = "ADD";
            this.btnaddproduct.UseVisualStyleBackColor = false;
            this.btnaddproduct.Click += new System.EventHandler(this.btnaddproduct_Click);
            // 
            // btnupdateproduct
            // 
            this.btnupdateproduct.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnupdateproduct.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdateproduct.ForeColor = System.Drawing.Color.White;
            this.btnupdateproduct.Location = new System.Drawing.Point(255, 309);
            this.btnupdateproduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnupdateproduct.Name = "btnupdateproduct";
            this.btnupdateproduct.Size = new System.Drawing.Size(192, 72);
            this.btnupdateproduct.TabIndex = 27;
            this.btnupdateproduct.Text = "UPDATE";
            this.btnupdateproduct.UseVisualStyleBackColor = false;
            this.btnupdateproduct.Click += new System.EventHandler(this.btnupdateproduct_Click);
            // 
            // btnclearproduct
            // 
            this.btnclearproduct.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnclearproduct.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclearproduct.ForeColor = System.Drawing.Color.White;
            this.btnclearproduct.Location = new System.Drawing.Point(720, 309);
            this.btnclearproduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnclearproduct.Name = "btnclearproduct";
            this.btnclearproduct.Size = new System.Drawing.Size(192, 72);
            this.btnclearproduct.TabIndex = 26;
            this.btnclearproduct.Text = "CLEAR";
            this.btnclearproduct.UseVisualStyleBackColor = false;
            this.btnclearproduct.Click += new System.EventHandler(this.btnclearproduct_Click);
            // 
            // btnremoveproduct
            // 
            this.btnremoveproduct.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnremoveproduct.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnremoveproduct.ForeColor = System.Drawing.Color.White;
            this.btnremoveproduct.Location = new System.Drawing.Point(492, 309);
            this.btnremoveproduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnremoveproduct.Name = "btnremoveproduct";
            this.btnremoveproduct.Size = new System.Drawing.Size(192, 72);
            this.btnremoveproduct.TabIndex = 25;
            this.btnremoveproduct.Text = "REMOVE";
            this.btnremoveproduct.UseVisualStyleBackColor = false;
            this.btnremoveproduct.Click += new System.EventHandler(this.btnremoveproduct_Click);
            // 
            // btnimport
            // 
            this.btnimport.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnimport.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnimport.ForeColor = System.Drawing.Color.White;
            this.btnimport.Location = new System.Drawing.Point(921, 236);
            this.btnimport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnimport.Name = "btnimport";
            this.btnimport.Size = new System.Drawing.Size(161, 61);
            this.btnimport.TabIndex = 24;
            this.btnimport.Text = "IMPORT";
            this.btnimport.UseVisualStyleBackColor = false;
            this.btnimport.Click += new System.EventHandler(this.btnimport_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.picProductImage);
            this.panel3.Location = new System.Drawing.Point(902, 26);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(206, 200);
            this.panel3.TabIndex = 22;
            // 
            // picProductImage
            // 
            this.picProductImage.BackColor = System.Drawing.Color.Silver;
            this.picProductImage.Location = new System.Drawing.Point(0, 0);
            this.picProductImage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.picProductImage.Name = "picProductImage";
            this.picProductImage.Size = new System.Drawing.Size(206, 200);
            this.picProductImage.TabIndex = 0;
            this.picProductImage.TabStop = false;
            // 
            // cmbstatus
            // 
            this.cmbstatus.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbstatus.FormattingEnabled = true;
            this.cmbstatus.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Approve"});
            this.cmbstatus.Location = new System.Drawing.Point(616, 194);
            this.cmbstatus.Name = "cmbstatus";
            this.cmbstatus.Size = new System.Drawing.Size(252, 35);
            this.cmbstatus.TabIndex = 21;
            // 
            // lblstatus
            // 
            this.lblstatus.AutoSize = true;
            this.lblstatus.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstatus.Location = new System.Drawing.Point(520, 191);
            this.lblstatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(88, 27);
            this.lblstatus.TabIndex = 20;
            this.lblstatus.Text = "Status";
            // 
            // cmbcategory
            // 
            this.cmbcategory.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbcategory.FormattingEnabled = true;
            this.cmbcategory.Items.AddRange(new object[] {
            "Food",
            "Sationery",
            "Costmetics",
            "Grocery",
            "Cleaning",
            "Child Section"});
            this.cmbcategory.Location = new System.Drawing.Point(230, 194);
            this.cmbcategory.Name = "cmbcategory";
            this.cmbcategory.Size = new System.Drawing.Size(262, 35);
            this.cmbcategory.TabIndex = 19;
            // 
            // lblcategory
            // 
            this.lblcategory.AutoSize = true;
            this.lblcategory.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcategory.Location = new System.Drawing.Point(18, 191);
            this.lblcategory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblcategory.Name = "lblcategory";
            this.lblcategory.Size = new System.Drawing.Size(116, 27);
            this.lblcategory.TabIndex = 11;
            this.lblcategory.Text = "Category";
            // 
            // txtstock
            // 
            this.txtstock.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtstock.Location = new System.Drawing.Point(616, 131);
            this.txtstock.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtstock.Name = "txtstock";
            this.txtstock.Size = new System.Drawing.Size(253, 36);
            this.txtstock.TabIndex = 10;
            // 
            // lblstock
            // 
            this.lblstock.AutoSize = true;
            this.lblstock.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstock.Location = new System.Drawing.Point(520, 131);
            this.lblstock.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblstock.Name = "lblstock";
            this.lblstock.Size = new System.Drawing.Size(77, 27);
            this.lblstock.TabIndex = 9;
            this.lblstock.Text = "Stock";
            // 
            // txtprice
            // 
            this.txtprice.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtprice.Location = new System.Drawing.Point(616, 62);
            this.txtprice.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtprice.Name = "txtprice";
            this.txtprice.Size = new System.Drawing.Size(253, 36);
            this.txtprice.TabIndex = 8;
            // 
            // lblprice
            // 
            this.lblprice.AutoSize = true;
            this.lblprice.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprice.Location = new System.Drawing.Point(520, 62);
            this.lblprice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblprice.Name = "lblprice";
            this.lblprice.Size = new System.Drawing.Size(85, 27);
            this.lblprice.TabIndex = 7;
            this.lblprice.Text = "$Price";
            // 
            // txtproductname
            // 
            this.txtproductname.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtproductname.Location = new System.Drawing.Point(230, 131);
            this.txtproductname.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtproductname.Name = "txtproductname";
            this.txtproductname.Size = new System.Drawing.Size(262, 36);
            this.txtproductname.TabIndex = 6;
            // 
            // txtproductid
            // 
            this.txtproductid.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtproductid.Location = new System.Drawing.Point(230, 65);
            this.txtproductid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtproductid.Name = "txtproductid";
            this.txtproductid.Size = new System.Drawing.Size(262, 36);
            this.txtproductid.TabIndex = 5;
            // 
            // lblproductname
            // 
            this.lblproductname.AutoSize = true;
            this.lblproductname.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblproductname.Location = new System.Drawing.Point(18, 128);
            this.lblproductname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblproductname.Name = "lblproductname";
            this.lblproductname.Size = new System.Drawing.Size(196, 27);
            this.lblproductname.TabIndex = 4;
            this.lblproductname.Text = "Product\'s Name";
            // 
            // lblproductid
            // 
            this.lblproductid.AutoSize = true;
            this.lblproductid.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblproductid.Location = new System.Drawing.Point(18, 58);
            this.lblproductid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblproductid.Name = "lblproductid";
            this.lblproductid.Size = new System.Drawing.Size(156, 27);
            this.lblproductid.TabIndex = 3;
            this.lblproductid.Text = "Product\'s ID";
            // 
            // AdminAddProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AdminAddProducts";
            this.Size = new System.Drawing.Size(1154, 929);
            this.Load += new System.EventHandler(this.AdminAddProducts_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproducts)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblallproducts;
        private System.Windows.Forms.DataGridView dgvproducts;
        private System.Windows.Forms.Label lblproductid;
        private System.Windows.Forms.TextBox txtstock;
        private System.Windows.Forms.Label lblstock;
        private System.Windows.Forms.TextBox txtprice;
        private System.Windows.Forms.Label lblprice;
        private System.Windows.Forms.TextBox txtproductname;
        private System.Windows.Forms.TextBox txtproductid;
        private System.Windows.Forms.Label lblproductname;
        private System.Windows.Forms.Label lblcategory;
        private System.Windows.Forms.ComboBox cmbcategory;
        private System.Windows.Forms.Button btnimport;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox picProductImage;
        private System.Windows.Forms.ComboBox cmbstatus;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.Button btnclearproduct;
        private System.Windows.Forms.Button btnremoveproduct;
        private System.Windows.Forms.Button btnaddproduct;
        private System.Windows.Forms.Button btnupdateproduct;
    }
}
