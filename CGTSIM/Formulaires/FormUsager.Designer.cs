namespace CGTSIM
{
	partial class FormUsager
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
            this.txtAlias = new CustomControl.CustomTextBox();
            this.txtNom = new CustomControl.CustomTextBox();
            this.txtCode = new CustomControl.CustomTextBox();
            this.lblAlias = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.tabControl.SuspendLayout();
            this.tabSaisie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).BeginInit();
            this.groupBox.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabSaisie
            // 
            this.tabSaisie.Controls.Add(this.groupBox);
            // 
            // txtAlias
            // 
            this.txtAlias.BackColor = System.Drawing.SystemColors.Control;
            this.txtAlias.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAlias.Location = new System.Drawing.Point(10, 120);
            this.txtAlias.MaxLength = 8;
            this.txtAlias.Name = "txtAlias";
            this.txtAlias.Size = new System.Drawing.Size(75, 20);
            this.txtAlias.TabIndex = 5;
            this.txtAlias.Tag = "";
            this.toolTip.SetToolTip(this.txtAlias, "Saisie du code à imprimer sur les rapports (optionnel)");
            // 
            // txtNom
            // 
            this.txtNom.BackColor = System.Drawing.SystemColors.Control;
            this.txtNom.Location = new System.Drawing.Point(10, 75);
            this.txtNom.MaxLength = 30;
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(250, 20);
            this.txtNom.TabIndex = 3;
            this.txtNom.Tag = "lblNom";
            this.toolTip.SetToolTip(this.txtNom, "Saisie du nom de l\'utilisateur");
            this.txtNom.Validating += new System.ComponentModel.CancelEventHandler(this.NameValidating);
            // 
            // txtCode
            // 
            this.txtCode.BackColor = System.Drawing.SystemColors.Control;
            this.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCode.Enabled = false;
            this.txtCode.Location = new System.Drawing.Point(10, 30);
            this.txtCode.MaxLength = 8;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(75, 20);
            this.txtCode.TabIndex = 1;
            this.txtCode.Tag = "lblCode";
            this.toolTip.SetToolTip(this.txtCode, "Saisie du code d\'utilisateur qui a droit d\'accès à l\'application");
            this.txtCode.Validating += new System.ComponentModel.CancelEventHandler(this.CodeValidating);
            // 
            // lblAlias
            // 
            this.lblAlias.AutoSize = true;
            this.lblAlias.Location = new System.Drawing.Point(10, 105);
            this.lblAlias.Name = "lblAlias";
            this.lblAlias.Size = new System.Drawing.Size(29, 13);
            this.lblAlias.TabIndex = 4;
            this.lblAlias.Text = "Alias";
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(10, 60);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(29, 13);
            this.lblNom.TabIndex = 2;
            this.lblNom.Text = "Nom";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(10, 15);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(32, 13);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "Code";
            // 
            // groupBox
            // 
            this.groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox.Controls.Add(this.groupBox2);
            this.groupBox.Controls.Add(this.txtAlias);
            this.groupBox.Controls.Add(this.txtNom);
            this.groupBox.Controls.Add(this.txtCode);
            this.groupBox.Controls.Add(this.lblAlias);
            this.groupBox.Controls.Add(this.lblNom);
            this.groupBox.Controls.Add(this.lblCode);
            this.groupBox.Location = new System.Drawing.Point(5, 0);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(515, 280);
            this.groupBox.TabIndex = 0;
            this.groupBox.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButton3);
            this.groupBox2.Controls.Add(this.radioButton2);
            this.groupBox2.Controls.Add(this.radioButton1);
            this.groupBox2.Location = new System.Drawing.Point(10, 155);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 90);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Accès";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(10, 40);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(91, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Administrateur";
            this.toolTip.SetToolTip(this.radioButton2, "Saisie du type d\'accès");
            this.radioButton2.UseVisualStyleBackColor = false;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(10, 20);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(92, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Compte inactif";
            this.toolTip.SetToolTip(this.radioButton1, "Saisie du type d\'accès");
            this.radioButton1.UseVisualStyleBackColor = false;
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(10, 60);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(127, 17);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "Utilisateur du système";
            this.toolTip.SetToolTip(this.radioButton3, "Saisie du type d\'accès");
            this.radioButton3.UseVisualStyleBackColor = false;
            // 
            // FormUsager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 312);
            this.Name = "FormUsager";
            this.Text = "Utilisateurs";
            this.tabControl.ResumeLayout(false);
            this.tabSaisie.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).EndInit();
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private CustomControl.CustomTextBox txtAlias;
		private CustomControl.CustomTextBox txtNom;
		private CustomControl.CustomTextBox txtCode;
		internal System.Windows.Forms.Label lblAlias;
		internal System.Windows.Forms.Label lblNom;
		internal System.Windows.Forms.Label lblCode;
		private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton3;
	}
}