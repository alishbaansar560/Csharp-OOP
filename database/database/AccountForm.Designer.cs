namespace database
{
    partial class AccountForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnx = new System.Windows.Forms.Button();

            this.lblAccNum = new System.Windows.Forms.Label();
            this.txtAccNum = new System.Windows.Forms.TextBox();

            this.lblDob = new System.Windows.Forms.Label();
            // FIX: DateTimePicker declared — MinDate/MaxDate/Value set in Load, NOT here
            this.dobPicker = new System.Windows.Forms.DateTimePicker();

            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();

            this.lblEducation = new System.Windows.Forms.Label();
            this.txtEducation = new System.Windows.Forms.TextBox();

            this.lblFname = new System.Windows.Forms.Label();
            this.txtFname = new System.Windows.Forms.TextBox();

            this.lblOccupation = new System.Windows.Forms.Label();
            this.txtOccupation = new System.Windows.Forms.TextBox();

            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();

            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();

            this.lblPin = new System.Windows.Forms.Label();
            this.txtPin = new System.Windows.Forms.TextBox();

            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // ── pnlHeader ────────────────────────────────────────────
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(720, 60);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // ── lblTitle ─────────────────────────────────────────────
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(170, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "NEW ACCOUNT OPENING";

            // ── btnx (X close) ───────────────────────────────────────
            this.btnx.Location = new System.Drawing.Point(655, 12);
            this.btnx.Name = "btnx";
            this.btnx.Size = new System.Drawing.Size(50, 36);
            this.btnx.Text = "X";
            this.btnx.TabIndex = 99;
            this.btnx.UseVisualStyleBackColor = false;
            this.btnx.Click += new System.EventHandler(this.btnx_Click);

            // ── Layout constants ─────────────────────────────────────
            int lx1 = 10, fx1 = 160;   // left column  label / field x
            int lx2 = 380, fx2 = 490;   // right column label / field x
            int fw1 = 200, fw2 = 200;   // field widths
            int fy = 75, rh = 60;    // first row y, row height

            // ── ROW 1: Account Number | DOB ───────────────────────────
            SetLabel(lblAccNum, "Account Number:", lx1, fy + 8);
            SetField(txtAccNum, fx1, fy, fw1);
            txtAccNum.TabIndex = 0;

            SetLabel(lblDob, "DOB:", lx2, fy + 8);
            // CRITICAL FIX: do NOT set .Value here — done safely in Load event
            this.dobPicker.Location = new System.Drawing.Point(fx2, fy);
            this.dobPicker.Name = "dobPicker";
            this.dobPicker.Size = new System.Drawing.Size(fw2, 30);
            this.dobPicker.TabIndex = 1;
            this.dobPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // MinDate / MaxDate / Value are set in AccountForm_Load — NOT here
            // Setting them here before the form fully initialises is what causes
            // "Specified argument was out of the range of valid values"

            // ── ROW 2: Name | Education ───────────────────────────────
            fy += rh;
            SetLabel(lblName, "NAME:", lx1, fy + 8);
            SetField(txtName, fx1, fy, fw1);
            txtName.TabIndex = 2;

            SetLabel(lblEducation, "EDUCATION:", lx2, fy + 8);
            SetField(txtEducation, fx2, fy, fw2);
            txtEducation.TabIndex = 3;

            // ── ROW 3: FatherName | Occupation ───────────────────────
            fy += rh;
            SetLabel(lblFname, "FatherName:", lx1, fy + 8);
            SetField(txtFname, fx1, fy, fw1);
            txtFname.TabIndex = 4;

            SetLabel(lblOccupation, "OCCUPATION:", lx2, fy + 8);
            SetField(txtOccupation, fx2, fy, fw2);
            txtOccupation.TabIndex = 5;

            // ── ROW 4: Phone ──────────────────────────────────────────
            fy += rh;
            SetLabel(lblPhone, "PHONE:", lx1, fy + 8);
            SetField(txtPhone, fx1, fy, fw1);
            txtPhone.TabIndex = 6;

            // ── ROW 5: Address (tall, spans both columns) ─────────────
            fy += rh;
            SetLabel(lblAddress, "ADDRESS:", lx1, fy + 8);
            this.txtAddress.Location = new System.Drawing.Point(fx1, fy);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(fx2 + fw2 - fx1, 70);
            this.txtAddress.Multiline = true;
            this.txtAddress.TabIndex = 7;

            // ── ROW 6: PIN ────────────────────────────────────────────
            fy += 90;
            SetLabel(lblPin, "PIN:", lx1, fy + 8);
            SetField(txtPin, fx1, fy, fw1);
            txtPin.UseSystemPasswordChar = true;
            txtPin.TabIndex = 8;

            // ── Buttons ───────────────────────────────────────────────
            fy += rh;
            this.btnSubmit.Location = new System.Drawing.Point(fx1, fy);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(140, 46);
            this.btnSubmit.TabIndex = 9;
            this.btnSubmit.Text = "REGISTER";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            this.btnClear.Location = new System.Drawing.Point(fx1 + 160, fy);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 46);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // ── Form ──────────────────────────────────────────────────
            int formH = fy + 80;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, formH);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AccountForm";
            this.Text = "New Account";

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.btnx);
            this.Controls.Add(this.lblAccNum);
            this.Controls.Add(this.txtAccNum);
            this.Controls.Add(this.lblDob);
            this.Controls.Add(this.dobPicker);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblEducation);
            this.Controls.Add(this.txtEducation);
            this.Controls.Add(this.lblFname);
            this.Controls.Add(this.txtFname);
            this.Controls.Add(this.lblOccupation);
            this.Controls.Add(this.txtOccupation);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblPin);
            this.Controls.Add(this.txtPin);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnClear);

            this.Load += new System.EventHandler(this.AccountForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // ── Helper: label position ───────────────────────────────────
        private void SetLabel(System.Windows.Forms.Label lbl, string text, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Text = text;
        }

        // ── Helper: textbox position ─────────────────────────────────
        private void SetField(System.Windows.Forms.TextBox tb, int x, int y, int w)
        {
            tb.Location = new System.Drawing.Point(x, y);
            tb.Size = new System.Drawing.Size(w, 30);
        }

        // ── Control declarations ─────────────────────────────────────
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnx;
        private System.Windows.Forms.Label lblAccNum;
        private System.Windows.Forms.TextBox txtAccNum;
        private System.Windows.Forms.Label lblDob;
        private System.Windows.Forms.DateTimePicker dobPicker;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEducation;
        private System.Windows.Forms.TextBox txtEducation;
        private System.Windows.Forms.Label lblFname;
        private System.Windows.Forms.TextBox txtFname;
        private System.Windows.Forms.Label lblOccupation;
        private System.Windows.Forms.TextBox txtOccupation;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblPin;
        private System.Windows.Forms.TextBox txtPin;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnClear;
    }
}
