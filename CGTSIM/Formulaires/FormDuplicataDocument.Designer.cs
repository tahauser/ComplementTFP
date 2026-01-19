namespace CGTSIM
{
    partial class FormDuplicataDocument
    {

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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.ftbDossier = new CustomControl.FormattedTextBox();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.lblDossier = new System.Windows.Forms.Label();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.lblIntExt = new System.Windows.Forms.Label();
            this.ntbIntExt = new CustomControl.NumericTextBox();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.lblMontant = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.ntbMontant = new CustomControl.NumericTextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.listAnnee = new CustomControl.CustomListBox();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton7 = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(152, 375);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(232, 375);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(285, 70);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Type";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(15, 40);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(117, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "Relevés de compte";
            this.toolTip.SetToolTip(this.radioButton2, "Choisir le type de document à duplicater");
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(15, 20);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(114, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Factures annuelles";
            this.toolTip.SetToolTip(this.radioButton1, "Choisir le type de document à duplicater");
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButtonType_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButton7);
            this.groupBox2.Controls.Add(this.radioButton6);
            this.groupBox2.Controls.Add(this.radioButton5);
            this.groupBox2.Location = new System.Drawing.Point(5, 75);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(285, 90);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filigrane";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.ftbDossier);
            this.groupBox3.Controls.Add(this.chkAll);
            this.groupBox3.Controls.Add(this.lblDossier);
            this.groupBox3.Controls.Add(this.radioButton4);
            this.groupBox3.Controls.Add(this.lblIntExt);
            this.groupBox3.Controls.Add(this.ntbIntExt);
            this.groupBox3.Controls.Add(this.radioButton3);
            this.groupBox3.Location = new System.Drawing.Point(5, 165);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(285, 125);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            // 
            // ftbDossier
            // 
            this.ftbDossier.AllowPromptAsInput = false;
            this.ftbDossier.BackColor = System.Drawing.SystemColors.Control;
            this.ftbDossier.Culture = new System.Globalization.CultureInfo("en-CA");
            this.ftbDossier.Enabled = false;
            this.ftbDossier.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ftbDossier.HidePromptOnLeave = true;
            this.ftbDossier.Location = new System.Drawing.Point(35, 70);
            this.ftbDossier.Mask = "00-00000000";
            this.ftbDossier.Name = "ftbDossier";
            this.ftbDossier.Size = new System.Drawing.Size(75, 20);
            this.ftbDossier.TabIndex = 5;
            this.ftbDossier.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.toolTip.SetToolTip(this.ftbDossier, "Saisir le numéro de dossier");
            this.ftbDossier.TextChanged += new System.EventHandler(this.selection_TextChanged);
            this.ftbDossier.Validating += new System.ComponentModel.CancelEventHandler(this.selection_Validating);
            // 
            // chkAll
            // 
            this.chkAll.AutoSize = true;
            this.chkAll.Enabled = false;
            this.chkAll.Location = new System.Drawing.Point(38, 95);
            this.chkAll.Name = "chkAll";
            this.chkAll.Size = new System.Drawing.Size(191, 17);
            this.chkAll.TabIndex = 6;
            this.chkAll.Text = "Toutes les factures de l\'intervenant";
            this.chkAll.UseVisualStyleBackColor = true;
            // 
            // lblDossier
            // 
            this.lblDossier.AutoSize = true;
            this.lblDossier.Enabled = false;
            this.lblDossier.Location = new System.Drawing.Point(35, 55);
            this.lblDossier.Name = "lblDossier";
            this.lblDossier.Size = new System.Drawing.Size(95, 13);
            this.lblDossier.TabIndex = 4;
            this.lblDossier.Text = "Numéro de dossier";
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(15, 57);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(14, 13);
            this.radioButton4.TabIndex = 1;
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // lblIntExt
            // 
            this.lblIntExt.AutoSize = true;
            this.lblIntExt.Location = new System.Drawing.Point(35, 15);
            this.lblIntExt.Name = "lblIntExt";
            this.lblIntExt.Size = new System.Drawing.Size(99, 13);
            this.lblIntExt.TabIndex = 2;
            this.lblIntExt.Text = "Intervenant externe";
            // 
            // ntbIntExt
            // 
            this.ntbIntExt.BackColor = System.Drawing.SystemColors.Control;
            this.ntbIntExt.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbIntExt.Location = new System.Drawing.Point(35, 30);
            this.ntbIntExt.Mask = "###0000000";
            this.ntbIntExt.MaxLength = 10;
            this.ntbIntExt.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbIntExt.Name = "ntbIntExt";
            this.ntbIntExt.Size = new System.Drawing.Size(75, 20);
            this.ntbIntExt.TabIndex = 3;
            this.ntbIntExt.Text = "0";
            this.ntbIntExt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.ntbIntExt, "Saisir le numéro d\'intervenant externe");
            this.ntbIntExt.UseGroupSeparator = false;
            this.ntbIntExt.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbIntExt.TextChanged += new System.EventHandler(this.selection_TextChanged);
            this.ntbIntExt.Validating += new System.ComponentModel.CancelEventHandler(this.selection_Validating);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Checked = true;
            this.radioButton3.Location = new System.Drawing.Point(15, 17);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(14, 13);
            this.radioButton3.TabIndex = 0;
            this.radioButton3.TabStop = true;
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // lblMontant
            // 
            this.lblMontant.AutoSize = true;
            this.lblMontant.Location = new System.Drawing.Point(15, 15);
            this.lblMontant.Name = "lblMontant";
            this.lblMontant.Size = new System.Drawing.Size(107, 13);
            this.lblMontant.TabIndex = 0;
            this.lblMontant.Text = "Montant / Versement";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.ntbMontant);
            this.groupBox4.Controls.Add(this.lblMontant);
            this.groupBox4.Location = new System.Drawing.Point(5, 290);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(285, 65);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            // 
            // ntbMontant
            // 
            this.ntbMontant.BackColor = System.Drawing.SystemColors.Control;
            this.ntbMontant.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbMontant.Location = new System.Drawing.Point(15, 30);
            this.ntbMontant.Mask = "#####0.00";
            this.ntbMontant.MaxLength = 9;
            this.ntbMontant.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbMontant.Name = "ntbMontant";
            this.ntbMontant.Size = new System.Drawing.Size(75, 20);
            this.ntbMontant.TabIndex = 1;
            this.ntbMontant.Tag = "";
            this.ntbMontant.Text = "0,00";
            this.ntbMontant.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.ntbMontant, "Saisir le total de la facture ou le montant d\'un des versements");
            this.ntbMontant.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.listAnnee);
            this.groupBox5.Location = new System.Drawing.Point(300, 5);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(145, 350);
            this.groupBox5.TabIndex = 6;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Année";
            // 
            // listAnnee
            // 
            this.listAnnee.BackColor = System.Drawing.SystemColors.Control;
            this.listAnnee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listAnnee.Location = new System.Drawing.Point(15, 30);
            this.listAnnee.Name = "listAnnee";
            this.listAnnee.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listAnnee.Size = new System.Drawing.Size(110, 301);
            this.listAnnee.TabIndex = 0;
            // 
            // radioButton6
            // 
            this.radioButton6.AutoSize = true;
            this.radioButton6.Location = new System.Drawing.Point(15, 40);
            this.radioButton6.Name = "radioButton6";
            this.radioButton6.Size = new System.Drawing.Size(115, 17);
            this.radioButton6.TabIndex = 1;
            this.radioButton6.Text = "Filigrane seulement";
            this.toolTip.SetToolTip(this.radioButton6, "Choisir le filigrane à ajouter sur le document");
            this.radioButton6.UseVisualStyleBackColor = true;
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Checked = true;
            this.radioButton5.Location = new System.Drawing.Point(15, 20);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(95, 17);
            this.radioButton5.TabIndex = 0;
            this.radioButton5.TabStop = true;
            this.radioButton5.Text = "Aucun filigrane";
            this.toolTip.SetToolTip(this.radioButton5, "Choisir le filigrane à ajouter sur le document");
            this.radioButton5.UseVisualStyleBackColor = true;
            // 
            // radioButton7
            // 
            this.radioButton7.AutoSize = true;
            this.radioButton7.Location = new System.Drawing.Point(15, 60);
            this.radioButton7.Name = "radioButton7";
            this.radioButton7.Size = new System.Drawing.Size(100, 17);
            this.radioButton7.TabIndex = 2;
            this.radioButton7.Text = "Logo et filigrane";
            this.toolTip.SetToolTip(this.radioButton7, "Choisir le filigrane à ajouter sur le document");
            this.radioButton7.UseVisualStyleBackColor = true;
            // 
            // FormDuplicataDocument
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(459, 412);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormDuplicataDocument";
            this.Text = "Duplicata des documents archivés";
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.groupBox3, 0);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox4, 0);
            this.Controls.SetChildIndex(this.groupBox5, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.Label lblDossier;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.Label lblIntExt;
        private CustomControl.NumericTextBox ntbIntExt;
        private System.Windows.Forms.CheckBox chkAll;
        private CustomControl.FormattedTextBox ftbDossier;
        private System.Windows.Forms.Label lblMontant;
        private System.Windows.Forms.GroupBox groupBox4;
        private CustomControl.NumericTextBox ntbMontant;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ToolTip toolTip;
        private CustomControl.CustomListBox listAnnee;
        private System.Windows.Forms.RadioButton radioButton7;
        private System.Windows.Forms.RadioButton radioButton6;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.ComponentModel.IContainer components;
    }
}