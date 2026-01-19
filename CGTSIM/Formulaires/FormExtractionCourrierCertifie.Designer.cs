namespace CGTSIM
{
    partial class FormExtractionCourrierCertifie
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
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.dtpDateEnvoi = new CustomDateTimePicker.DateTimePicker();
			this.getFileControl1 = new CustomControl.GetFileControl();
			this.NumeroEtape = new CustomControl.NumericTextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnOk
			// 
			this.btnOk.Location = new System.Drawing.Point(197, 189);
			this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(277, 189);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.NumeroEtape);
			this.groupBox1.Controls.Add(this.dtpDateEnvoi);
			this.groupBox1.Controls.Add(this.getFileControl1);
			this.groupBox1.Location = new System.Drawing.Point(10, 10);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(530, 160);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			// 
			// dtpDateEnvoi
			// 
			this.dtpDateEnvoi.BackColor = System.Drawing.SystemColors.Control;
			this.dtpDateEnvoi.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
			this.dtpDateEnvoi.Location = new System.Drawing.Point(15, 75);
			this.dtpDateEnvoi.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
			this.dtpDateEnvoi.MinDate = System.DateTime.Today;
			this.dtpDateEnvoi.Name = "dtpDateEnvoi";
			this.dtpDateEnvoi.Size = new System.Drawing.Size(85, 20);
			this.dtpDateEnvoi.TabIndex = 3;
            //Hatim - 2026-01-07
            this.dtpDateEnvoi.Value = System.DateTime.Today;

            // 
            // getFileControl1
            // 
            this.getFileControl1.Filter = "(*.txt)|*.txt";
			this.getFileControl1.Location = new System.Drawing.Point(15, 30);
			this.getFileControl1.Name = "getFileControl1";
			this.getFileControl1.Size = new System.Drawing.Size(500, 22);
			this.getFileControl1.TabIndex = 1;
			// 
			// NumeroEtape
			// 
			this.NumeroEtape.BackColor = System.Drawing.SystemColors.Control;
			this.NumeroEtape.ForeColor = System.Drawing.SystemColors.ControlText;
			this.NumeroEtape.Location = new System.Drawing.Point(15, 120);
			this.NumeroEtape.Mask = "000";
			this.NumeroEtape.MaxLength = 3;
			this.NumeroEtape.MinValue = new decimal(new int[] {
            100,
            0,
            0,
            0});
			this.NumeroEtape.Name = "NumeroEtape";
			this.NumeroEtape.Size = new System.Drawing.Size(85, 20);
			this.NumeroEtape.TabIndex = 5;
			this.NumeroEtape.Text = "100";
			this.NumeroEtape.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.NumeroEtape.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(15, 15);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(103, 13);
			this.label4.TabIndex = 0;
			this.label4.Text = "Fichier source (TXT)";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(15, 60);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(78, 13);
			this.label1.TabIndex = 2;
			this.label1.Text = "Date de l\'envoi";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(15, 105);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(82, 13);
			this.label2.TabIndex = 4;
			this.label2.Text = "Numéro d\'étape";
			// 
			// FormExtractionCourrierCertifie
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(549, 226);
			this.Controls.Add(this.groupBox1);
			this.Name = "FormExtractionCourrierCertifie";
			this.Text = "Courrier certifié";
			this.Controls.SetChildIndex(this.groupBox1, 0);
			this.Controls.SetChildIndex(this.btnOk, 0);
			this.Controls.SetChildIndex(this.btnCancel, 0);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControl.GetFileControl getFileControl1;
        private CustomDateTimePicker.DateTimePicker dtpDateEnvoi;
		private CustomControl.NumericTextBox NumeroEtape;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}