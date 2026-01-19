namespace CGTSIM
{
    partial class FormExclusionGroupe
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
            this.getFileControl = new CustomControl.GetFileControl();
            this.lblDepart = new System.Windows.Forms.Label();
            this.putFileControl = new CustomControl.PutFileControl();
            this.lblResultat = new System.Windows.Forms.Label();
            this.lblGroupe = new System.Windows.Forms.Label();
            this.spnGroupe = new System.Windows.Forms.NumericUpDown();
            this.btnLog = new System.Windows.Forms.Button();
            this.lblNote = new System.Windows.Forms.Label();
            this.groupBox = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.spnGroupe)).BeginInit();
            this.groupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(215, 190);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(295, 190);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // getFileControl
            // 
            this.getFileControl.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.getFileControl.Location = new System.Drawing.Point(15, 75);
            this.getFileControl.Name = "getFileControl";
            this.getFileControl.Size = new System.Drawing.Size(525, 22);
            this.getFileControl.TabIndex = 4;
            this.getFileControl.Validated += new System.EventHandler(this.getFileControl_Validated);
            // 
            // lblDepart
            // 
            this.lblDepart.Location = new System.Drawing.Point(15, 60);
            this.lblDepart.Name = "lblDepart";
            this.lblDepart.Size = new System.Drawing.Size(125, 15);
            this.lblDepart.TabIndex = 3;
            this.lblDepart.Text = "Fichier de départ";
            // 
            // putFileControl
            // 
            this.putFileControl.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.putFileControl.Location = new System.Drawing.Point(15, 120);
            this.putFileControl.Name = "putFileControl";
            this.putFileControl.OverwritePrompt = false;
            this.putFileControl.Size = new System.Drawing.Size(525, 22);
            this.putFileControl.TabIndex = 6;
            this.putFileControl.Validating += new System.ComponentModel.CancelEventHandler(this.putFileControl_Validating);
            // 
            // lblResultat
            // 
            this.lblResultat.Location = new System.Drawing.Point(15, 105);
            this.lblResultat.Name = "lblResultat";
            this.lblResultat.Size = new System.Drawing.Size(125, 15);
            this.lblResultat.TabIndex = 5;
            this.lblResultat.Text = "Fichier résultat";
            // 
            // lblGroupe
            // 
            this.lblGroupe.Location = new System.Drawing.Point(15, 15);
            this.lblGroupe.Name = "lblGroupe";
            this.lblGroupe.Size = new System.Drawing.Size(125, 15);
            this.lblGroupe.TabIndex = 0;
            this.lblGroupe.Text = "Groupe à exclure";
            // 
            // spnGroupe
            // 
            this.spnGroupe.BackColor = System.Drawing.SystemColors.Control;
            this.spnGroupe.Location = new System.Drawing.Point(15, 32);
            this.spnGroupe.Name = "spnGroupe";
            this.spnGroupe.Size = new System.Drawing.Size(60, 20);
            this.spnGroupe.TabIndex = 1;
            this.spnGroupe.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.spnGroupe.Enter += new System.EventHandler(this.spnGroupe_Enter);
            this.spnGroupe.Validating += new System.ComponentModel.CancelEventHandler(this.spnGroupe_Validating);
            // 
            // btnLog
            // 
            this.btnLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLog.AutoSize = true;
            this.btnLog.Location = new System.Drawing.Point(490, 190);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(60, 23);
            this.btnLog.TabIndex = 2;
            this.btnLog.Text = "Journal";
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Location = new System.Drawing.Point(85, 36);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(78, 13);
            this.lblNote.TabIndex = 2;
            this.lblNote.Text = "(Inclusivement)";
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.spnGroupe);
            this.groupBox.Controls.Add(this.lblNote);
            this.groupBox.Controls.Add(this.lblDepart);
            this.groupBox.Controls.Add(this.getFileControl);
            this.groupBox.Controls.Add(this.lblResultat);
            this.groupBox.Controls.Add(this.lblGroupe);
            this.groupBox.Controls.Add(this.putFileControl);
            this.groupBox.Location = new System.Drawing.Point(10, 10);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(565, 165);
            this.groupBox.TabIndex = 3;
            this.groupBox.TabStop = false;
            // 
            // FormExclusionGroupe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 227);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.btnLog);
            this.Name = "FormExclusionGroupe";
            this.Text = "Exclusion des groupes non intégrés";
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnLog, 0);
            this.Controls.SetChildIndex(this.groupBox, 0);
            ((System.ComponentModel.ISupportInitialize)(this.spnGroupe)).EndInit();
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControl.GetFileControl getFileControl;
        private System.Windows.Forms.Label lblDepart;
        private CustomControl.PutFileControl putFileControl;
        private System.Windows.Forms.Label lblResultat;
        private System.Windows.Forms.Label lblGroupe;
        private System.Windows.Forms.NumericUpDown spnGroupe;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.GroupBox groupBox;
    }
}