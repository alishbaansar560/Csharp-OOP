namespace Project_final
{
    partial class CashierOrder
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblavailableproducts = new System.Windows.Forms.Label();
            this.dgvproducts = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblselectorders = new System.Windows.Forms.Label();
            this.lblcatagory = new System.Windows.Forms.Label();
            this.lblcategories = new System.Windows.Forms.Label();
            this.btnaddproduct = new System.Windows.Forms.Button();
            this.btnclearproduct = new System.Windows.Forms.Button();
            this.btnremoveproduct = new System.Windows.Forms.Button();
            this.lblproductname = new System.Windows.Forms.Label();
            this.numquantity = new System.Windows.Forms.NumericUpDown();
            this.lblquantity = new System.Windows.Forms.Label();
            this.lblprice = new System.Windows.Forms.Label();
            this.cmbproductid = new System.Windows.Forms.ComboBox();
            this.lblproductid = new System.Windows.Forms.Label();
            this.cmbcategory = new System.Windows.Forms.ComboBox();
            this.lblcategory = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblallorders = new System.Windows.Forms.Label();
            this.btnreciept = new System.Windows.Forms.Button();
            this.btnpayorders = new System.Windows.Forms.Button();
            this.lbl00 = new System.Windows.Forms.Label();
            this.lblchange = new System.Windows.Forms.Label();
            this.lbl0 = new System.Windows.Forms.Label();
            this.lblamount = new System.Windows.Forms.Label();
            this.txtamount = new System.Windows.Forms.TextBox();
            this.lbltotalprice = new System.Windows.Forms.Label();
            this.dgvorders = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproducts)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numquantity)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvorders)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblavailableproducts);
            this.panel1.Controls.Add(this.dgvproducts);
            this.panel1.Location = new System.Drawing.Point(6, 5);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(832, 463);
            this.panel1.TabIndex = 0;
            // 
            // lblavailableproducts
            // 
            this.lblavailableproducts.AutoSize = true;
            this.lblavailableproducts.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblavailableproducts.Location = new System.Drawing.Point(21, 9);
            this.lblavailableproducts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblavailableproducts.Name = "lblavailableproducts";
            this.lblavailableproducts.Size = new System.Drawing.Size(284, 32);
            this.lblavailableproducts.TabIndex = 1;
            this.lblavailableproducts.Text = "Available Products";
            // 
            // dgvproducts
            // 
            this.dgvproducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvproducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvproducts.Location = new System.Drawing.Point(4, 43);
            this.dgvproducts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvproducts.Name = "dgvproducts";
            this.dgvproducts.RowHeadersWidth = 62;
            this.dgvproducts.Size = new System.Drawing.Size(828, 415);
            this.dgvproducts.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.lblselectorders);
            this.panel2.Controls.Add(this.lblcatagory);
            this.panel2.Controls.Add(this.lblcategories);
            this.panel2.Controls.Add(this.btnaddproduct);
            this.panel2.Controls.Add(this.btnclearproduct);
            this.panel2.Controls.Add(this.btnremoveproduct);
            this.panel2.Controls.Add(this.lblproductname);
            this.panel2.Controls.Add(this.numquantity);
            this.panel2.Controls.Add(this.lblquantity);
            this.panel2.Controls.Add(this.lblprice);
            this.panel2.Controls.Add(this.cmbproductid);
            this.panel2.Controls.Add(this.lblproductid);
            this.panel2.Controls.Add(this.cmbcategory);
            this.panel2.Controls.Add(this.lblcategory);
            this.panel2.Location = new System.Drawing.Point(6, 477);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(832, 633);
            this.panel2.TabIndex = 1;
            // 
            // lblselectorders
            // 
            this.lblselectorders.AutoSize = true;
            this.lblselectorders.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblselectorders.Location = new System.Drawing.Point(36, 11);
            this.lblselectorders.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblselectorders.Name = "lblselectorders";
            this.lblselectorders.Size = new System.Drawing.Size(285, 32);
            this.lblselectorders.TabIndex = 36;
            this.lblselectorders.Text = "Select your Orders";
            // 
            // lblcatagory
            // 
            this.lblcatagory.AutoSize = true;
            this.lblcatagory.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcatagory.Location = new System.Drawing.Point(36, 398);
            this.lblcatagory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblcatagory.Name = "lblcatagory";
            this.lblcatagory.Size = new System.Drawing.Size(217, 33);
            this.lblcatagory.TabIndex = 35;
            this.lblcatagory.Text = "Product Name:";
            // 
            // lblcategories
            // 
            this.lblcategories.AutoSize = true;
            this.lblcategories.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcategories.Location = new System.Drawing.Point(36, 332);
            this.lblcategories.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblcategories.Name = "lblcategories";
            this.lblcategories.Size = new System.Drawing.Size(187, 58);
            this.lblcategories.TabIndex = 34;
            this.lblcategories.Text = "$Price:";
            // 
            // btnaddproduct
            // 
            this.btnaddproduct.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnaddproduct.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddproduct.ForeColor = System.Drawing.Color.White;
            this.btnaddproduct.Location = new System.Drawing.Point(113, 521);
            this.btnaddproduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnaddproduct.Name = "btnaddproduct";
            this.btnaddproduct.Size = new System.Drawing.Size(192, 72);
            this.btnaddproduct.TabIndex = 33;
            this.btnaddproduct.Text = "ADD";
            this.btnaddproduct.UseVisualStyleBackColor = false;
            this.btnaddproduct.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnclearproduct
            // 
            this.btnclearproduct.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnclearproduct.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclearproduct.ForeColor = System.Drawing.Color.White;
            this.btnclearproduct.Location = new System.Drawing.Point(603, 521);
            this.btnclearproduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnclearproduct.Name = "btnclearproduct";
            this.btnclearproduct.Size = new System.Drawing.Size(192, 72);
            this.btnclearproduct.TabIndex = 31;
            this.btnclearproduct.Text = "CLEAR";
            this.btnclearproduct.UseVisualStyleBackColor = false;
            this.btnclearproduct.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnremoveproduct
            // 
            this.btnremoveproduct.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnremoveproduct.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnremoveproduct.ForeColor = System.Drawing.Color.White;
            this.btnremoveproduct.Location = new System.Drawing.Point(355, 521);
            this.btnremoveproduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnremoveproduct.Name = "btnremoveproduct";
            this.btnremoveproduct.Size = new System.Drawing.Size(192, 72);
            this.btnremoveproduct.TabIndex = 30;
            this.btnremoveproduct.Text = "REMOVE";
            this.btnremoveproduct.UseVisualStyleBackColor = false;
            this.btnremoveproduct.Click += new System.EventHandler(this.btnremove_Click);
            // 
            // lblproductname
            // 
            this.lblproductname.AutoSize = true;
            this.lblproductname.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblproductname.Location = new System.Drawing.Point(291, 398);
            this.lblproductname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblproductname.Name = "lblproductname";
            this.lblproductname.Size = new System.Drawing.Size(84, 33);
            this.lblproductname.TabIndex = 29;
            this.lblproductname.Text = "None";
            // 
            // numquantity
            // 
            this.numquantity.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numquantity.Location = new System.Drawing.Point(212, 243);
            this.numquantity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numquantity.Name = "numquantity";
            this.numquantity.Size = new System.Drawing.Size(194, 40);
            this.numquantity.TabIndex = 28;
            // 
            // lblquantity
            // 
            this.lblquantity.AutoSize = true;
            this.lblquantity.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblquantity.Location = new System.Drawing.Point(36, 250);
            this.lblquantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblquantity.Name = "lblquantity";
            this.lblquantity.Size = new System.Drawing.Size(144, 33);
            this.lblquantity.TabIndex = 27;
            this.lblquantity.Text = "Quantity:";
            // 
            // lblprice
            // 
            this.lblprice.AutoSize = true;
            this.lblprice.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprice.Location = new System.Drawing.Point(214, 332);
            this.lblprice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblprice.Name = "lblprice";
            this.lblprice.Size = new System.Drawing.Size(161, 58);
            this.lblprice.TabIndex = 25;
            this.lblprice.Text = "$0.00";
            // 
            // cmbproductid
            // 
            this.cmbproductid.Font = new System.Drawing.Font("Bookman Old Style", 12F);
            this.cmbproductid.FormattingEnabled = true;
            this.cmbproductid.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Approve"});
            this.cmbproductid.Location = new System.Drawing.Point(212, 160);
            this.cmbproductid.Name = "cmbproductid";
            this.cmbproductid.Size = new System.Drawing.Size(192, 41);
            this.cmbproductid.TabIndex = 24;
            this.cmbproductid.SelectedIndexChanged += new System.EventHandler(this.cmbproductid_SelectedIndexChanged);
            // 
            // lblproductid
            // 
            this.lblproductid.AutoSize = true;
            this.lblproductid.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblproductid.Location = new System.Drawing.Point(36, 163);
            this.lblproductid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblproductid.Name = "lblproductid";
            this.lblproductid.Size = new System.Drawing.Size(171, 33);
            this.lblproductid.TabIndex = 23;
            this.lblproductid.Text = "Product ID:";
            // 
            // cmbcategory
            // 
            this.cmbcategory.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbcategory.FormattingEnabled = true;
            this.cmbcategory.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Approve"});
            this.cmbcategory.Location = new System.Drawing.Point(212, 76);
            this.cmbcategory.Name = "cmbcategory";
            this.cmbcategory.Size = new System.Drawing.Size(192, 41);
            this.cmbcategory.TabIndex = 22;
            this.cmbcategory.SelectedIndexChanged += new System.EventHandler(this.cmbcategory_SelectedIndexChanged);
            // 
            // lblcategory
            // 
            this.lblcategory.AutoSize = true;
            this.lblcategory.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcategory.Location = new System.Drawing.Point(36, 76);
            this.lblcategory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblcategory.Name = "lblcategory";
            this.lblcategory.Size = new System.Drawing.Size(144, 33);
            this.lblcategory.TabIndex = 21;
            this.lblcategory.Text = "Category:";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.lblallorders);
            this.panel3.Controls.Add(this.btnreciept);
            this.panel3.Controls.Add(this.btnpayorders);
            this.panel3.Controls.Add(this.lbl00);
            this.panel3.Controls.Add(this.lblchange);
            this.panel3.Controls.Add(this.lbl0);
            this.panel3.Controls.Add(this.lblamount);
            this.panel3.Controls.Add(this.txtamount);
            this.panel3.Controls.Add(this.lbltotalprice);
            this.panel3.Controls.Add(this.dgvorders);
            this.panel3.Location = new System.Drawing.Point(846, 5);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(555, 1105);
            this.panel3.TabIndex = 1;
            // 
            // lblallorders
            // 
            this.lblallorders.AutoSize = true;
            this.lblallorders.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblallorders.Location = new System.Drawing.Point(4, 9);
            this.lblallorders.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblallorders.Name = "lblallorders";
            this.lblallorders.Size = new System.Drawing.Size(161, 32);
            this.lblallorders.TabIndex = 35;
            this.lblallorders.Text = "All Orders";
            // 
            // btnreciept
            // 
            this.btnreciept.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnreciept.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreciept.ForeColor = System.Drawing.Color.White;
            this.btnreciept.Location = new System.Drawing.Point(20, 993);
            this.btnreciept.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnreciept.Name = "btnreciept";
            this.btnreciept.Size = new System.Drawing.Size(513, 72);
            this.btnreciept.TabIndex = 34;
            this.btnreciept.Text = "Reciept";
            this.btnreciept.UseVisualStyleBackColor = false;
            this.btnreciept.Click += new System.EventHandler(this.btnreciept_Click);
            // 
            // btnpayorders
            // 
            this.btnpayorders.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnpayorders.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpayorders.ForeColor = System.Drawing.Color.White;
            this.btnpayorders.Location = new System.Drawing.Point(20, 870);
            this.btnpayorders.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnpayorders.Name = "btnpayorders";
            this.btnpayorders.Size = new System.Drawing.Size(513, 72);
            this.btnpayorders.TabIndex = 33;
            this.btnpayorders.Text = "Pay  Orders";
            this.btnpayorders.UseVisualStyleBackColor = false;
            this.btnpayorders.Click += new System.EventHandler(this.btnpay_Click);
            // 
            // lbl00
            // 
            this.lbl00.AutoSize = true;
            this.lbl00.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl00.Location = new System.Drawing.Point(23, 779);
            this.lbl00.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl00.Name = "lbl00";
            this.lbl00.Size = new System.Drawing.Size(126, 33);
            this.lbl00.TabIndex = 32;
            this.lbl00.Text = "Change:";
            // 
            // lblchange
            // 
            this.lblchange.AutoSize = true;
            this.lblchange.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblchange.Location = new System.Drawing.Point(189, 779);
            this.lblchange.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblchange.Name = "lblchange";
            this.lblchange.Size = new System.Drawing.Size(92, 33);
            this.lblchange.TabIndex = 31;
            this.lblchange.Text = "$0.00";
            // 
            // lbl0
            // 
            this.lbl0.AutoSize = true;
            this.lbl0.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl0.Location = new System.Drawing.Point(23, 632);
            this.lbl0.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl0.Name = "lbl0";
            this.lbl0.Size = new System.Drawing.Size(168, 33);
            this.lbl0.TabIndex = 30;
            this.lbl0.Text = "Total Price:";
            // 
            // lblamount
            // 
            this.lblamount.AutoSize = true;
            this.lblamount.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblamount.Location = new System.Drawing.Point(23, 703);
            this.lblamount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblamount.Name = "lblamount";
            this.lblamount.Size = new System.Drawing.Size(166, 33);
            this.lblamount.TabIndex = 28;
            this.lblamount.Text = "Amount($):";
            // 
            // txtamount
            // 
            this.txtamount.Font = new System.Drawing.Font("Bookman Old Style", 12F);
            this.txtamount.Location = new System.Drawing.Point(216, 700);
            this.txtamount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtamount.Name = "txtamount";
            this.txtamount.Size = new System.Drawing.Size(194, 40);
            this.txtamount.TabIndex = 27;
            // 
            // lbltotalprice
            // 
            this.lbltotalprice.AutoSize = true;
            this.lbltotalprice.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalprice.Location = new System.Drawing.Point(210, 632);
            this.lbltotalprice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbltotalprice.Name = "lbltotalprice";
            this.lbltotalprice.Size = new System.Drawing.Size(92, 33);
            this.lbltotalprice.TabIndex = 26;
            this.lbltotalprice.Text = "$0.00";
            // 
            // dgvorders
            // 
            this.dgvorders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvorders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvorders.Location = new System.Drawing.Point(4, 43);
            this.dgvorders.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvorders.Name = "dgvorders";
            this.dgvorders.RowHeadersWidth = 62;
            this.dgvorders.Size = new System.Drawing.Size(547, 546);
            this.dgvorders.TabIndex = 1;
            // 
            // CashierOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "CashierOrder";
            this.Size = new System.Drawing.Size(1405, 1115);
            this.Load += new System.EventHandler(this.CashierOrder_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproducts)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numquantity)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvorders)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvproducts;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblavailableproducts;
        private System.Windows.Forms.DataGridView dgvorders;
        private System.Windows.Forms.ComboBox cmbproductid;
        private System.Windows.Forms.Label lblproductid;
        private System.Windows.Forms.ComboBox cmbcategory;
        private System.Windows.Forms.Label lblcategory;
        private System.Windows.Forms.Label lblproductname;
        private System.Windows.Forms.NumericUpDown numquantity;
        private System.Windows.Forms.Label lblquantity;
        private System.Windows.Forms.Label lblprice;
        private System.Windows.Forms.Button btnaddproduct;
        private System.Windows.Forms.Button btnclearproduct;
        private System.Windows.Forms.Button btnremoveproduct;
        private System.Windows.Forms.Label lbl0;
        private System.Windows.Forms.Label lblamount;
        private System.Windows.Forms.TextBox txtamount;
        private System.Windows.Forms.Label lbltotalprice;
        private System.Windows.Forms.Label lblselectorders;
        private System.Windows.Forms.Label lblcatagory;
        private System.Windows.Forms.Label lblcategories;
        private System.Windows.Forms.Label lblallorders;
        private System.Windows.Forms.Button btnreciept;
        private System.Windows.Forms.Button btnpayorders;
        private System.Windows.Forms.Label lbl00;
        private System.Windows.Forms.Label lblchange;
    }
}