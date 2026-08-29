namespace database
{
    partial class ChangePinForm
    {
       
            private System.ComponentModel.IContainer components = null;
            protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }

            #region Windows Form Designer generated code
            private void InitializeComponent()
            {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblNewPin = new System.Windows.Forms.Label();
            this.lblConfirmPin = new System.Windows.Forms.Label();
            this.txtNewPin = new System.Windows.Forms.TextBox();
            this.txtConfirmPin = new System.Windows.Forms.TextBox();
            this.btnChange = new System.Windows.Forms.Button();
            this.btnx = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.panelHeader.Controls.Add(this.btnx);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(602, 80);
            this.panelHeader.TabIndex = 5;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(161, 27);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(279, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "CHANGE SECURITY PIN";
            // 
            // lblNewPin
            // 
            this.lblNewPin.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblNewPin.ForeColor = System.Drawing.Color.Navy;
            this.lblNewPin.Location = new System.Drawing.Point(121, 164);
            this.lblNewPin.Name = "lblNewPin";
            this.lblNewPin.Size = new System.Drawing.Size(100, 23);
            this.lblNewPin.TabIndex = 4;
            this.lblNewPin.Text = "NEW PIN:";
            // 
            // lblConfirmPin
            // 
            this.lblConfirmPin.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPin.ForeColor = System.Drawing.Color.Navy;
            this.lblConfirmPin.Location = new System.Drawing.Point(99, 239);
            this.lblConfirmPin.Name = "lblConfirmPin";
            this.lblConfirmPin.Size = new System.Drawing.Size(122, 23);
            this.lblConfirmPin.TabIndex = 3;
            this.lblConfirmPin.Text = "CONFIRM PIN:";
            // 
            // txtNewPin
            // 
            this.txtNewPin.Location = new System.Drawing.Point(236, 160);
            this.txtNewPin.Name = "txtNewPin";
            this.txtNewPin.PasswordChar = '*';
            this.txtNewPin.Size = new System.Drawing.Size(220, 26);
            this.txtNewPin.TabIndex = 2;
            // 
            // txtConfirmPin
            // 
            this.txtConfirmPin.Location = new System.Drawing.Point(236, 235);
            this.txtConfirmPin.Name = "txtConfirmPin";
            this.txtConfirmPin.PasswordChar = '*';
            this.txtConfirmPin.Size = new System.Drawing.Size(220, 26);
            this.txtConfirmPin.TabIndex = 1;
            // 
            // btnChange
            // 
            this.btnChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnChange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChange.ForeColor = System.Drawing.Color.White;
            this.btnChange.Location = new System.Drawing.Point(201, 308);
            this.btnChange.Name = "btnChange";
            this.btnChange.Size = new System.Drawing.Size(239, 62);
            this.btnChange.TabIndex = 0;
            this.btnChange.Text = "UPDATE PIN";
            this.btnChange.UseVisualStyleBackColor = false;
            this.btnChange.Click += new System.EventHandler(this.btnChange_Click);
            // 
            // btnx
            // 
            this.btnx.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnx.Location = new System.Drawing.Point(483, 14);
            this.btnx.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnx.Name = "btnx";
            this.btnx.Size = new System.Drawing.Size(106, 32);
            this.btnx.TabIndex = 6;
            this.btnx.Text = "X";
            this.btnx.UseVisualStyleBackColor = true;
            this.btnx.Click += new System.EventHandler(this.btnx_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::database.Properties.Resources.new_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(76, 164);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(39, 26);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 11;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::database.Properties.Resources.new_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(54, 236);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(39, 26);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // ChangePinForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(602, 480);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnChange);
            this.Controls.Add(this.txtConfirmPin);
            this.Controls.Add(this.txtNewPin);
            this.Controls.Add(this.lblConfirmPin);
            this.Controls.Add(this.lblNewPin);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ChangePinForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

            }
            #endregion
            private System.Windows.Forms.Panel panelHeader;
            private System.Windows.Forms.Label lblHeaderTitle;
            private System.Windows.Forms.Label lblNewPin;
            private System.Windows.Forms.Label lblConfirmPin;
            private System.Windows.Forms.TextBox txtNewPin;
            private System.Windows.Forms.TextBox txtConfirmPin;
            private System.Windows.Forms.Button btnChange;
        private System.Windows.Forms.Button btnx;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
    }