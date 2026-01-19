namespace CGTSIM
{
    partial class FormHorsCanada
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
            this.putFileControl2 = new CustomControl.PutFileControl();
            this.lblRejet = new System.Windows.Forms.Label();
            this.getFileControl = new CustomControl.GetFileControl();
            this.putFileControl1 = new CustomControl.PutFileControl();
            this.lblResultat = new System.Windows.Forms.Label();
            this.lblDepart = new System.Windows.Forms.Label();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.btnLog = new System.Windows.Forms.Button();
            this.groupBox = new System.Windows.Forms.GroupBox();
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
            // 
            // putFileControl2
            // 
            this.putFileControl2.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.putFileControl2.Location = new System.Drawing.Point(15, 120);
            this.putFileControl2.Name = "putFileControl2";
            this.putFileControl2.OverwritePrompt = false;
            this.putFileControl2.Size = new System.Drawing.Size(525, 22);
            this.putFileControl2.TabIndex = 5;
            this.putFileControl2.Validating += new System.ComponentModel.CancelEventHandler(this.putFileControl_Validating);
            // 
            // lblRejet
            // 
            this.lblRejet.Location = new System.Drawing.Point(15, 105);
            this.lblRejet.Name = "lblRejet";
            this.lblRejet.Size = new System.Drawing.Size(125, 15);
            this.lblRejet.TabIndex = 4;
            this.lblRejet.Text = "Résultat (Canada)";
            // 
            // getFileControl
            // 
            this.getFileControl.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.getFileControl.Location = new System.Drawing.Point(15, 30);
            this.getFileControl.Name = "getFileControl";
            this.getFileControl.Size = new System.Drawing.Size(525, 22);
            this.getFileControl.TabIndex = 1;
            this.getFileControl.Validated += new System.EventHandler(this.getFileControl_Validated);
            // 
            // putFileControl1
            // 
            this.putFileControl1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.putFileControl1.Location = new System.Drawing.Point(15, 75);
            this.putFileControl1.Name = "putFileControl1";
            this.putFileControl1.OverwritePrompt = false;
            this.putFileControl1.Size = new System.Drawing.Size(525, 22);
            this.putFileControl1.TabIndex = 3;
            this.putFileControl1.Validating += new System.ComponentModel.CancelEventHandler(this.putFileControl_Validating);
            // 
            // lblResultat
            // 
            this.lblResultat.Location = new System.Drawing.Point(15, 60);
            this.lblResultat.Name = "lblResultat";
            this.lblResultat.Size = new System.Drawing.Size(125, 15);
            this.lblResultat.TabIndex = 2;
            this.lblResultat.Text = "Résultat (Hors Canada)";
            // 
            // lblDepart
            // 
            this.lblDepart.Location = new System.Drawing.Point(15, 15);
            this.lblDepart.Name = "lblDepart";
            this.lblDepart.Size = new System.Drawing.Size(125, 15);
            this.lblDepart.TabIndex = 0;
            this.lblDepart.Text = "Fichier de départ";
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
            this.toolTip.SetToolTip(this.btnLog, "Afficher le journal de suivi du traitement");
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.getFileControl);
            this.groupBox.Controls.Add(this.lblDepart);
            this.groupBox.Controls.Add(this.putFileControl2);
            this.groupBox.Controls.Add(this.lblResultat);
            this.groupBox.Controls.Add(this.lblRejet);
            this.groupBox.Controls.Add(this.putFileControl1);
            this.groupBox.Location = new System.Drawing.Point(10, 10);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(565, 165);
            this.groupBox.TabIndex = 3;
            this.groupBox.TabStop = false;
            // 
            // FormHorsCanada
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 227);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.btnLog);
            this.Name = "FormHorsCanada";
            this.Text = "Extraction des dossiers hors Canada";
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnLog, 0);
            this.Controls.SetChildIndex(this.groupBox, 0);
            this.groupBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomControl.PutFileControl putFileControl2;
        private System.Windows.Forms.Label lblRejet;
        private CustomControl.GetFileControl getFileControl;
        private CustomControl.PutFileControl putFileControl1;
        private System.Windows.Forms.Label lblResultat;
        private System.Windows.Forms.Label lblDepart;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.GroupBox groupBox;
    }
}