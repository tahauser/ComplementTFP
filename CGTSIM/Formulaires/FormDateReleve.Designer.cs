namespace CGTSIM
{
    partial class FormDateReleve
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
			this.dtpDate = new CustomDateTimePicker.DateTimePicker();
			this.lblReference = new System.Windows.Forms.Label();
			this.groupBox.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnOk
			// 
			this.btnOk.Location = new System.Drawing.Point(140, 100);
			this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(220, 100);
			// 
			// groupBox
			// 
			this.groupBox.Controls.Add(this.dtpDate);
			this.groupBox.Controls.Add(this.lblReference);
			this.groupBox.Location = new System.Drawing.Point(5, 5);
			this.groupBox.Name = "groupBox";
			this.groupBox.Size = new System.Drawing.Size(420, 75);
			this.groupBox.TabIndex = 2;
			this.groupBox.TabStop = false;
			// 
			// dtpDate
			// 
			this.dtpDate.BackColor = System.Drawing.SystemColors.Control;
			this.dtpDate.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
			this.dtpDate.Location = new System.Drawing.Point(15, 35);
			this.dtpDate.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            // Hatim - Strat
            this.dtpDate.MinDate = System.DateTime.Today;
            // Hatim - End
            this.dtpDate.Name = "dtpDate";
			this.dtpDate.Size = new System.Drawing.Size(85, 20);
			this.dtpDate.TabIndex = 1;
            // Hatim - Start
            this.dtpDate.Value = System.DateTime.Today;
			// Hatim - End
            // 
            // lblReference
            // 
            this.lblReference.AutoSize = true;
			this.lblReference.Location = new System.Drawing.Point(15, 20);
			this.lblReference.Name = "lblReference";
			this.lblReference.Size = new System.Drawing.Size(77, 13);
			this.lblReference.TabIndex = 0;
			this.lblReference.Text = "Date du relevé";
			// 
			// FormDateReleve
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(434, 137);
			this.Controls.Add(this.groupBox);
			this.Name = "FormDateReleve";
			this.Text = "Effacer la date des derniers relevés";
			this.Controls.SetChildIndex(this.btnOk, 0);
			this.Controls.SetChildIndex(this.btnCancel, 0);
			this.Controls.SetChildIndex(this.groupBox, 0);
			this.groupBox.ResumeLayout(false);
			this.groupBox.PerformLayout();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox;
        private CustomDateTimePicker.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblReference;

    }
}