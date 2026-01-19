namespace CGTSIM
{
    partial class FormVenteImmeuble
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
			this.lblEtape = new System.Windows.Forms.Label();
			this.ntbEtape = new CustomControl.NumericTextBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.chkMunicipCP = new System.Windows.Forms.CheckBox();
			this.chkAdresse = new System.Windows.Forms.CheckBox();
			this.chkCadastre = new System.Windows.Forms.CheckBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.groupBox1.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnOk
			// 
			this.btnOk.Location = new System.Drawing.Point(140, 199);
			this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(220, 199);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.lblEtape);
			this.groupBox1.Controls.Add(this.ntbEtape);
			this.groupBox1.Location = new System.Drawing.Point(5, 5);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(205, 75);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Numéro d\'étape";
			// 
			// lblEtape
			// 
			this.lblEtape.AutoSize = true;
			this.lblEtape.Location = new System.Drawing.Point(15, 20);
			this.lblEtape.Name = "lblEtape";
			this.lblEtape.Size = new System.Drawing.Size(35, 13);
			this.lblEtape.TabIndex = 0;
			this.lblEtape.Text = "Étape";
			// 
			// ntbEtape
			// 
			this.ntbEtape.BackColor = System.Drawing.SystemColors.Control;
			this.ntbEtape.ForeColor = System.Drawing.SystemColors.ControlText;
			this.ntbEtape.Location = new System.Drawing.Point(15, 35);
			this.ntbEtape.Mask = "##0";
			this.ntbEtape.MaxLength = 3;
			this.ntbEtape.MaxValue = new decimal(new int[] {
            999,
            0,
            0,
            0});
			this.ntbEtape.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
			this.ntbEtape.Name = "ntbEtape";
			this.ntbEtape.Size = new System.Drawing.Size(50, 20);
			this.ntbEtape.TabIndex = 1;
			this.ntbEtape.Text = "0";
			this.ntbEtape.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.ntbEtape.UseGroupSeparator = false;
			this.ntbEtape.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.chkMunicipCP);
			this.groupBox3.Controls.Add(this.chkAdresse);
			this.groupBox3.Controls.Add(this.chkCadastre);
			this.groupBox3.Location = new System.Drawing.Point(5, 85);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(420, 95);
			this.groupBox3.TabIndex = 4;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Options d\'impression";
			// 
			// chkMunicipCP
			// 
			this.chkMunicipCP.AutoSize = true;
			this.chkMunicipCP.Checked = true;
			this.chkMunicipCP.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkMunicipCP.Location = new System.Drawing.Point(15, 65);
			this.chkMunicipCP.Name = "chkMunicipCP";
			this.chkMunicipCP.Size = new System.Drawing.Size(388, 17);
			this.chkMunicipCP.TabIndex = 2;
			this.chkMunicipCP.Text = "Ajouter deux colonnes pour la municipalité et le code postal (adresse postale)";
			this.chkMunicipCP.UseVisualStyleBackColor = true;
			// 
			// chkAdresse
			// 
			this.chkAdresse.AutoSize = true;
			this.chkAdresse.Checked = true;
			this.chkAdresse.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkAdresse.Location = new System.Drawing.Point(15, 45);
			this.chkAdresse.Name = "chkAdresse";
			this.chkAdresse.Size = new System.Drawing.Size(168, 17);
			this.chkAdresse.TabIndex = 1;
			this.chkAdresse.Text = "Inclure l\'adresse de l\'immeuble";
			this.chkAdresse.UseVisualStyleBackColor = true;
			// 
			// chkCadastre
			// 
			this.chkCadastre.AutoSize = true;
			this.chkCadastre.Checked = true;
			this.chkCadastre.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkCadastre.Location = new System.Drawing.Point(15, 25);
			this.chkCadastre.Name = "chkCadastre";
			this.chkCadastre.Size = new System.Drawing.Size(200, 17);
			this.chkCadastre.TabIndex = 0;
			this.chkCadastre.Text = "Inclure les colonnes lots et cadastres";
			this.chkCadastre.UseVisualStyleBackColor = true;
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.radioButton2);
			this.groupBox2.Controls.Add(this.radioButton1);
			this.groupBox2.Location = new System.Drawing.Point(220, 5);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(205, 75);
			this.groupBox2.TabIndex = 3;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Type d\'intervention";
			// 
			// radioButton2
			// 
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new System.Drawing.Point(10, 40);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(124, 17);
			this.radioButton2.TabIndex = 1;
			this.radioButton2.Text = "Notification - Huissier";
			this.radioButton2.UseVisualStyleBackColor = true;
			// 
			// radioButton1
			// 
			this.radioButton1.AutoSize = true;
			this.radioButton1.Checked = true;
			this.radioButton1.Location = new System.Drawing.Point(10, 20);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(113, 17);
			this.radioButton1.TabIndex = 0;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "Vente d\'immeubles";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
			// 
			// FormVenteImmeuble
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(434, 236);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.groupBox1);
			this.Name = "FormVenteImmeuble";
			this.Text = "Vente d\'immeubles / Notification - Huissier";
			this.Controls.SetChildIndex(this.btnOk, 0);
			this.Controls.SetChildIndex(this.btnCancel, 0);
			this.Controls.SetChildIndex(this.groupBox1, 0);
			this.Controls.SetChildIndex(this.groupBox3, 0);
			this.Controls.SetChildIndex(this.groupBox2, 0);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblEtape;
        private CustomControl.NumericTextBox ntbEtape;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox chkCadastre;
        private System.Windows.Forms.CheckBox chkAdresse;
        private System.Windows.Forms.CheckBox chkMunicipCP;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.RadioButton radioButton2;
		private System.Windows.Forms.RadioButton radioButton1;
	}
}