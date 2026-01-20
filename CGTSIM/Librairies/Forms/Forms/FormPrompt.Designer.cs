namespace CGTSIM
{
	partial class FormPrompt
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
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.dtpFrom = new CustomDateTimePicker.DateTimePicker();
            this.ntbFrom = new CustomControl.NumericTextBox();
            this.dtpTo = new CustomDateTimePicker.DateTimePicker();
            this.cboFrom = new System.Windows.Forms.ComboBox();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.ntbTo = new CustomControl.NumericTextBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.groupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnOk.Location = new System.Drawing.Point(126, 125);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(207, 125);
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.dtpFrom);
            this.groupBox.Controls.Add(this.ntbFrom);
            this.groupBox.Controls.Add(this.dtpTo);
            this.groupBox.Controls.Add(this.cboFrom);
            this.groupBox.Controls.Add(this.txtFrom);
            this.groupBox.Controls.Add(this.lblFrom);
            this.groupBox.Controls.Add(this.ntbTo);
            this.groupBox.Controls.Add(this.lblTo);
            this.groupBox.Location = new System.Drawing.Point(5, 0);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(400, 110);
            this.groupBox.TabIndex = 2;
            this.groupBox.TabStop = false;
            // 
            // dtpFrom
            // 
            this.dtpFrom.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpFrom.Location = new System.Drawing.Point(20, 30);
            this.dtpFrom.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpFrom.MinDate = new System.DateTime(((long)(0)));
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(85, 20);
            this.dtpFrom.TabIndex = 1;
            this.dtpFrom.Value = new System.DateTime(((long)(0)));
            // 
            // ntbFrom
            // 
            this.ntbFrom.BackColor = System.Drawing.SystemColors.Control;
            this.ntbFrom.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbFrom.Location = new System.Drawing.Point(20, 30);
            this.ntbFrom.MaxLength = 10;
            this.ntbFrom.Name = "ntbFrom";
            this.ntbFrom.Size = new System.Drawing.Size(100, 20);
            this.ntbFrom.TabIndex = 2;
            this.ntbFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // dtpTo
            // 
            this.dtpTo.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpTo.Location = new System.Drawing.Point(20, 75);
            this.dtpTo.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpTo.MinDate = new System.DateTime(((long)(0)));
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(85, 20);
            this.dtpTo.TabIndex = 6;
            this.dtpTo.Value = new System.DateTime(((long)(0)));
            // 
            // cboFrom
            // 
            this.cboFrom.BackColor = System.Drawing.SystemColors.Control;
            this.cboFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFrom.Location = new System.Drawing.Point(20, 30);
            this.cboFrom.Name = "cboFrom";
            this.cboFrom.Size = new System.Drawing.Size(360, 21);
            this.cboFrom.TabIndex = 3;
            // 
            // txtFrom
            // 
            this.txtFrom.BackColor = System.Drawing.SystemColors.Control;
            this.txtFrom.Location = new System.Drawing.Point(20, 30);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(360, 20);
            this.txtFrom.TabIndex = 4;
            this.txtFrom.Tag = "";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.BackColor = System.Drawing.SystemColors.Window;
            this.lblFrom.Location = new System.Drawing.Point(20, 15);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(21, 13);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "De";
            // 
            // ntbTo
            // 
            this.ntbTo.BackColor = System.Drawing.SystemColors.Control;
            this.ntbTo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbTo.Location = new System.Drawing.Point(20, 75);
            this.ntbTo.MaxLength = 10;
            this.ntbTo.Name = "ntbTo";
            this.ntbTo.Size = new System.Drawing.Size(100, 20);
            this.ntbTo.TabIndex = 7;
            this.ntbTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = System.Drawing.SystemColors.Window;
            this.lblTo.Location = new System.Drawing.Point(20, 60);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(14, 13);
            this.lblTo.TabIndex = 5;
            this.lblTo.Text = "À";
            this.lblTo.Visible = false;
            // 
            // FormPrompt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(409, 162);
            this.Controls.Add(this.groupBox);
            this.Name = "FormPrompt";
            this.Load += new System.EventHandler(this.FormPrompt_Load);
            this.Controls.SetChildIndex(this.groupBox, 0);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

        private System.Windows.Forms.GroupBox groupBox;
		private System.Windows.Forms.ComboBox cboFrom;
		private System.Windows.Forms.TextBox txtFrom;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        public CustomDateTimePicker.DateTimePicker dtpFrom;
        public CustomControl.NumericTextBox ntbFrom;
        public CustomDateTimePicker.DateTimePicker dtpTo;
        public CustomControl.NumericTextBox ntbTo;
	}
}