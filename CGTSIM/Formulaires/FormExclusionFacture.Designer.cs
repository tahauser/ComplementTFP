namespace CGTSIM
{
    partial class FormExclusionFacture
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
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtpFacturation = new CustomDateTimePicker.DateTimePicker();
            this.dtpVersement = new CustomDateTimePicker.DateTimePicker();
            this.lblFacture = new System.Windows.Forms.Label();
            this.lblVersement = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.getFileControl = new CustomControl.GetFileControl();
            this.lblDepart = new System.Windows.Forms.Label();
            this.lblResultat = new System.Windows.Forms.Label();
            this.putFileControl = new CustomControl.PutFileControl();
            this.btnAide = new System.Windows.Forms.Button();
            this.btnLog = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(182, 330);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(262, 330);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton3);
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(10, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 85);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(15, 55);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(351, 17);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.Text = "Requête 3 - Lorsque la date est avant une nouvelle date d\'échéance";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(15, 35);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(373, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "Requête 2 - Lorsque la date du jour est après les deux dates d\'échéances";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(15, 15);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(411, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Requête 1 - Lorsque la date du jour est comprise entre les deux dates d\'échéance";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtpFacturation);
            this.groupBox2.Controls.Add(this.dtpVersement);
            this.groupBox2.Controls.Add(this.lblFacture);
            this.groupBox2.Controls.Add(this.lblVersement);
            this.groupBox2.Location = new System.Drawing.Point(10, 100);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(500, 90);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Récupérer les unités";
            // 
            // dtpFacturation
            // 
            this.dtpFacturation.BackColor = System.Drawing.SystemColors.Control;
            this.dtpFacturation.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpFacturation.Location = new System.Drawing.Point(400, 50);
            this.dtpFacturation.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpFacturation.MinDate = new System.DateTime(((long)(0)));
            this.dtpFacturation.Name = "dtpFacturation";
            this.dtpFacturation.Size = new System.Drawing.Size(85, 20);
            this.dtpFacturation.TabIndex = 3;
            this.dtpFacturation.Value = new System.DateTime(((long)(0)));
            // 
            // dtpVersement
            // 
            this.dtpVersement.BackColor = System.Drawing.SystemColors.Control;
            this.dtpVersement.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpVersement.Location = new System.Drawing.Point(400, 20);
            this.dtpVersement.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpVersement.MinDate = new System.DateTime(((long)(0)));
            this.dtpVersement.Name = "dtpVersement";
            this.dtpVersement.Size = new System.Drawing.Size(85, 20);
            this.dtpVersement.TabIndex = 1;
            this.dtpVersement.Value = new System.DateTime(((long)(0)));
            // 
            // lblFacture
            // 
            this.lblFacture.AutoSize = true;
            this.lblFacture.Location = new System.Drawing.Point(15, 55);
            this.lblFacture.Name = "lblFacture";
            this.lblFacture.Size = new System.Drawing.Size(370, 13);
            this.lblFacture.TabIndex = 2;
            this.lblFacture.Text = "- Avec une facture supplémentaire dont l\'échéance est supérieure ou égale à";
            // 
            // lblVersement
            // 
            this.lblVersement.AutoSize = true;
            this.lblVersement.Location = new System.Drawing.Point(15, 25);
            this.lblVersement.Name = "lblVersement";
            this.lblVersement.Size = new System.Drawing.Size(324, 13);
            this.lblVersement.TabIndex = 0;
            this.lblVersement.Text = "- Dont le 1er versement de la facture annuelle est échu (solde < 2$)";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.getFileControl);
            this.groupBox3.Controls.Add(this.lblDepart);
            this.groupBox3.Controls.Add(this.lblResultat);
            this.groupBox3.Controls.Add(this.putFileControl);
            this.groupBox3.Location = new System.Drawing.Point(10, 195);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(500, 120);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            // 
            // getFileControl
            // 
            this.getFileControl.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.getFileControl.Location = new System.Drawing.Point(15, 30);
            this.getFileControl.Name = "getFileControl";
            this.getFileControl.Size = new System.Drawing.Size(468, 22);
            this.getFileControl.TabIndex = 1;
            // 
            // lblDepart
            // 
            this.lblDepart.Location = new System.Drawing.Point(15, 15);
            this.lblDepart.Name = "lblDepart";
            this.lblDepart.Size = new System.Drawing.Size(125, 15);
            this.lblDepart.TabIndex = 0;
            this.lblDepart.Text = "Fichier de départ";
            // 
            // lblResultat
            // 
            this.lblResultat.Location = new System.Drawing.Point(15, 60);
            this.lblResultat.Name = "lblResultat";
            this.lblResultat.Size = new System.Drawing.Size(125, 15);
            this.lblResultat.TabIndex = 2;
            this.lblResultat.Text = "Fichier résultat";
            // 
            // putFileControl
            // 
            this.putFileControl.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.putFileControl.Location = new System.Drawing.Point(15, 75);
            this.putFileControl.Name = "putFileControl";
            this.putFileControl.OverwritePrompt = false;
            this.putFileControl.Size = new System.Drawing.Size(468, 22);
            this.putFileControl.TabIndex = 3;
            // 
            // btnAide
            // 
            this.btnAide.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAide.AutoSize = true;
            this.btnAide.Location = new System.Drawing.Point(10, 330);
            this.btnAide.Name = "btnAide";
            this.btnAide.Size = new System.Drawing.Size(25, 23);
            this.btnAide.TabIndex = 2;
            this.btnAide.Text = "?";
            this.btnAide.UseVisualStyleBackColor = true;
            this.btnAide.Click += new System.EventHandler(this.btnAide_Click);
            // 
            // btnLog
            // 
            this.btnLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLog.AutoSize = true;
            this.btnLog.Location = new System.Drawing.Point(433, 330);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(60, 23);
            this.btnLog.TabIndex = 3;
            this.btnLog.Text = "Journal";
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // FormExclusionFacture
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 367);
            this.Controls.Add(this.btnLog);
            this.Controls.Add(this.btnAide);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormExclusionFacture";
            this.Text = "Exclusion des factures pour les avis de rappel";
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.groupBox3, 0);
            this.Controls.SetChildIndex(this.btnAide, 0);
            this.Controls.SetChildIndex(this.btnLog, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomDateTimePicker.DateTimePicker dtpFacturation;
        private CustomDateTimePicker.DateTimePicker dtpVersement;
        private System.Windows.Forms.Label lblFacture;
        private System.Windows.Forms.Label lblVersement;
        private System.Windows.Forms.GroupBox groupBox3;
        private CustomControl.GetFileControl getFileControl;
        private System.Windows.Forms.Label lblDepart;
        private System.Windows.Forms.Label lblResultat;
        private CustomControl.PutFileControl putFileControl;
        private System.Windows.Forms.Button btnAide;
        private System.Windows.Forms.Button btnLog;
    }
}