namespace CommonForms
{
    partial class FormConcatenation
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
            this.components = new System.ComponentModel.Container();
            this.getFileControl = new CustomControl.GetFileControl();
            this.putFileControl1 = new CustomControl.PutFileControl();
            this.listBox = new System.Windows.Forms.ListBox();
            this.chkQuote = new System.Windows.Forms.CheckBox();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.btnEnlever = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.lblResultat = new System.Windows.Forms.Label();
            this.lblAjouter = new System.Windows.Forms.Label();
            this.lblDepart = new System.Windows.Forms.Label();
            this.btnLog = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.putFileControl2 = new CustomControl.PutFileControl();
            this.lblRejet = new System.Windows.Forms.Label();
            this.groupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(215, 310);
            this.btnOk.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(295, 310);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // getFileControl
            // 
            this.getFileControl.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.getFileControl.Location = new System.Drawing.Point(160, 85);
            this.getFileControl.Name = "getFileControl";
            this.getFileControl.Size = new System.Drawing.Size(375, 22);
            this.getFileControl.TabIndex = 6;
            this.getFileControl.Validated += new System.EventHandler(this.getFileControl_Validated);
            // 
            // putFileControl1
            // 
            this.putFileControl1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.putFileControl1.Location = new System.Drawing.Point(160, 215);
            this.putFileControl1.Name = "putFileControl1";
            this.putFileControl1.OverwritePrompt = false;
            this.putFileControl1.Size = new System.Drawing.Size(375, 22);
            this.putFileControl1.TabIndex = 12;
            this.putFileControl1.Validating += new System.ComponentModel.CancelEventHandler(this.putFileControl1_Validating);
            // 
            // listBox
            // 
            this.listBox.BackColor = System.Drawing.SystemColors.Control;
            this.listBox.FormattingEnabled = true;
            this.listBox.Location = new System.Drawing.Point(160, 115);
            this.listBox.Name = "listBox";
            this.listBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBox.Size = new System.Drawing.Size(375, 95);
            this.listBox.TabIndex = 10;
            // 
            // chkQuote
            // 
            this.chkQuote.AutoSize = true;
            this.chkQuote.Location = new System.Drawing.Point(160, 275);
            this.chkQuote.Name = "chkQuote";
            this.chkQuote.Size = new System.Drawing.Size(233, 17);
            this.chkQuote.TabIndex = 15;
            this.chkQuote.Text = "Ajouter des guillemets dans le fichier résultat";
            this.chkQuote.UseVisualStyleBackColor = true;
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.radioButton2);
            this.groupBox.Controls.Add(this.radioButton1);
            this.groupBox.Location = new System.Drawing.Point(160, 15);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(375, 65);
            this.groupBox.TabIndex = 4;
            this.groupBox.TabStop = false;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(10, 35);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(284, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "Résultat = Départ plus les ajouts (1 + 2) [Sans doublon]";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(10, 15);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(236, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Résultat = Départ moins les exclusions (1 - 2)\r\n";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // btnEnlever
            // 
            this.btnEnlever.Location = new System.Drawing.Point(70, 175);
            this.btnEnlever.Name = "btnEnlever";
            this.btnEnlever.Size = new System.Drawing.Size(75, 23);
            this.btnEnlever.TabIndex = 9;
            this.btnEnlever.Text = "Enlever <";
            this.toolTip.SetToolTip(this.btnEnlever, "Retirer un fichier à la liste");
            this.btnEnlever.UseVisualStyleBackColor = true;
            this.btnEnlever.Click += new System.EventHandler(this.btnEnlever_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new System.Drawing.Point(70, 145);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(75, 23);
            this.btnAjouter.TabIndex = 8;
            this.btnAjouter.Text = "Ajouter >";
            this.toolTip.SetToolTip(this.btnAjouter, "Ajouter un fichier à la liste");
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // lblResultat
            // 
            this.lblResultat.Location = new System.Drawing.Point(20, 220);
            this.lblResultat.Name = "lblResultat";
            this.lblResultat.Size = new System.Drawing.Size(125, 15);
            this.lblResultat.TabIndex = 11;
            this.lblResultat.Text = "Résultat (1 - 2)";
            this.lblResultat.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblAjouter
            // 
            this.lblAjouter.Location = new System.Drawing.Point(20, 115);
            this.lblAjouter.Name = "lblAjouter";
            this.lblAjouter.Size = new System.Drawing.Size(125, 15);
            this.lblAjouter.TabIndex = 7;
            this.lblAjouter.Text = "Fichiers à exclure (2)";
            this.lblAjouter.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblDepart
            // 
            this.lblDepart.Location = new System.Drawing.Point(20, 90);
            this.lblDepart.Name = "lblDepart";
            this.lblDepart.Size = new System.Drawing.Size(125, 15);
            this.lblDepart.TabIndex = 5;
            this.lblDepart.Text = "Fichier de départ (1)";
            this.lblDepart.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnLog
            // 
            this.btnLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLog.AutoSize = true;
            this.btnLog.Location = new System.Drawing.Point(484, 310);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(51, 23);
            this.btnLog.TabIndex = 2;
            this.btnLog.Text = "Journal";
            this.toolTip.SetToolTip(this.btnLog, "Afficher le journal de suivi du traitement");
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Type de traitement";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // putFileControl2
            // 
            this.putFileControl2.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.putFileControl2.Location = new System.Drawing.Point(160, 245);
            this.putFileControl2.Name = "putFileControl2";
            this.putFileControl2.OverwritePrompt = false;
            this.putFileControl2.Size = new System.Drawing.Size(375, 22);
            this.putFileControl2.TabIndex = 14;
            // 
            // lblRejet
            // 
            this.lblRejet.Location = new System.Drawing.Point(20, 250);
            this.lblRejet.Name = "lblRejet";
            this.lblRejet.Size = new System.Drawing.Size(125, 15);
            this.lblRejet.TabIndex = 13;
            this.lblRejet.Text = "Liste des rejets";
            this.lblRejet.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // FormConcatenation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 347);
            this.Controls.Add(this.putFileControl2);
            this.Controls.Add(this.lblRejet);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLog);
            this.Controls.Add(this.getFileControl);
            this.Controls.Add(this.putFileControl1);
            this.Controls.Add(this.listBox);
            this.Controls.Add(this.chkQuote);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.btnEnlever);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.lblResultat);
            this.Controls.Add(this.lblAjouter);
            this.Controls.Add(this.lblDepart);
            this.Name = "FormConcatenation";
            this.Text = "Jumelage de fichiers textes";
            this.Controls.SetChildIndex(this.lblDepart, 0);
            this.Controls.SetChildIndex(this.lblAjouter, 0);
            this.Controls.SetChildIndex(this.lblResultat, 0);
            this.Controls.SetChildIndex(this.btnAjouter, 0);
            this.Controls.SetChildIndex(this.btnEnlever, 0);
            this.Controls.SetChildIndex(this.groupBox, 0);
            this.Controls.SetChildIndex(this.chkQuote, 0);
            this.Controls.SetChildIndex(this.listBox, 0);
            this.Controls.SetChildIndex(this.putFileControl1, 0);
            this.Controls.SetChildIndex(this.getFileControl, 0);
            this.Controls.SetChildIndex(this.btnLog, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.lblRejet, 0);
            this.Controls.SetChildIndex(this.putFileControl2, 0);
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControl.GetFileControl getFileControl;
        private CustomControl.PutFileControl putFileControl1;
        private System.Windows.Forms.ListBox listBox;
        private System.Windows.Forms.CheckBox chkQuote;
        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Button btnEnlever;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Label lblResultat;
        private System.Windows.Forms.Label lblAjouter;
        private System.Windows.Forms.Label lblDepart;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Label label1;
        private CustomControl.PutFileControl putFileControl2;
        private System.Windows.Forms.Label lblRejet;
    }
}