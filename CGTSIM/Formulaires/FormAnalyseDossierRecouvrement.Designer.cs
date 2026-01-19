namespace CGTSIM
{
	partial class FormAnalyseDossierRecouvrement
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
            this.lblStatut = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbChoixImpression = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbNumLot = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpNoteDeb = new CustomDateTimePicker.DateTimePicker();
            this.dtpAvisRappelAu = new CustomDateTimePicker.DateTimePicker();
            this.dtpAvisRappelDu = new CustomDateTimePicker.DateTimePicker();
            this.grdDetail = new CGTSIM.DetailGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl.SuspendLayout();
            this.tabSaisie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // tabListe
            // 
            this.tabListe.Size = new System.Drawing.Size(827, 495);
            // 
            // tabControl
            // 
            this.tabControl.Size = new System.Drawing.Size(835, 521);
            // 
            // tabSaisie
            // 
            this.tabSaisie.Controls.Add(this.grdDetail);
            this.tabSaisie.Controls.Add(this.groupBox1);
            this.tabSaisie.Size = new System.Drawing.Size(827, 495);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblStatut);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cbChoixImpression);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tbNumLot);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dtpNoteDeb);
            this.groupBox1.Controls.Add(this.dtpAvisRappelAu);
            this.groupBox1.Controls.Add(this.dtpAvisRappelDu);
            this.groupBox1.Location = new System.Drawing.Point(5, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(810, 152);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // lblStatut
            // 
            this.lblStatut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatut.AutoSize = true;
            this.lblStatut.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatut.Location = new System.Drawing.Point(658, 30);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(124, 39);
            this.lblStatut.TabIndex = 10;
            this.lblStatut.Text = "Annulé";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 105);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Liste à imprimer";
            // 
            // cbChoixImpression
            // 
            this.cbChoixImpression.BackColor = System.Drawing.SystemColors.Control;
            this.cbChoixImpression.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChoixImpression.FormattingEnabled = true;
            this.cbChoixImpression.Items.AddRange(new object[] {
            "Analyse des dossiers avec regroupement et notes",
            "Analyse des dossiers avec regroupement",
            "Liste des adresses"});
            this.cbChoixImpression.Location = new System.Drawing.Point(10, 120);
            this.cbChoixImpression.Name = "cbChoixImpression";
            this.cbChoixImpression.Size = new System.Drawing.Size(340, 21);
            this.cbChoixImpression.TabIndex = 9;
            this.toolTip.SetToolTip(this.cbChoixImpression, "Sélectionner le rapport à imprimer");
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Numéro de lot";
            // 
            // tbNumLot
            // 
            this.tbNumLot.Location = new System.Drawing.Point(10, 30);
            this.tbNumLot.Name = "tbNumLot";
            this.tbNumLot.ReadOnly = true;
            this.tbNumLot.Size = new System.Drawing.Size(98, 20);
            this.tbNumLot.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(265, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Notes à partir de";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(115, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Avis rappel - Au";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Avis rappel - Du";
            // 
            // dtpNoteDeb
            // 
            this.dtpNoteDeb.BackColor = System.Drawing.SystemColors.Control;
            this.dtpNoteDeb.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpNoteDeb.Location = new System.Drawing.Point(265, 75);
            this.dtpNoteDeb.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            // Hatim - Start
            this.dtpNoteDeb.MinDate = System.DateTime.Today;
            // Hatim - End
            this.dtpNoteDeb.Name = "dtpNoteDeb";
            this.dtpNoteDeb.Size = new System.Drawing.Size(85, 20);
            this.dtpNoteDeb.TabIndex = 7;
            // Hatim - Start
            this.dtpNoteDeb.Value = System.DateTime.Today;
            // Hatim - End
            // 
            // dtpAvisRappelAu
            // 
            this.dtpAvisRappelAu.BackColor = System.Drawing.SystemColors.Control;
            this.dtpAvisRappelAu.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpAvisRappelAu.Location = new System.Drawing.Point(115, 75);
            this.dtpAvisRappelAu.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            // Hatim - Start
            this.dtpAvisRappelAu.MinDate = System.DateTime.Today;
            // Hatim - End
            this.dtpAvisRappelAu.Name = "dtpAvisRappelAu";
            this.dtpAvisRappelAu.Size = new System.Drawing.Size(85, 20);
            this.dtpAvisRappelAu.TabIndex = 5;
            // Hatim - Start
            this.dtpAvisRappelAu.Value = System.DateTime.Today;
            // Hatim - End
            // 
            // dtpAvisRappelDu
            // 
            this.dtpAvisRappelDu.BackColor = System.Drawing.SystemColors.Control;
            this.dtpAvisRappelDu.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpAvisRappelDu.Location = new System.Drawing.Point(10, 75);
            this.dtpAvisRappelDu.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            // Hatim - Start
            this.dtpAvisRappelDu.MinDate = System.DateTime.Today;
            // Hatim - End
            this.dtpAvisRappelDu.Name = "dtpAvisRappelDu";
            this.dtpAvisRappelDu.Size = new System.Drawing.Size(85, 20);
            this.dtpAvisRappelDu.TabIndex = 3;
            // Hatim - Start
            this.dtpAvisRappelDu.Value = System.DateTime.Today;
            // Hatim - End
            // 
            // grdDetail
            // 
            this.grdDetail.AllowUserToAddRows = false;
            this.grdDetail.AllowUserToDeleteRows = false;
            this.grdDetail.AllowUserToOrderColumns = true;
            this.grdDetail.AllowUserToResizeRows = false;
            this.grdDetail.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.grdDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            this.grdDetail.Location = new System.Drawing.Point(5, 170);
            this.grdDetail.Name = "grdDetail";
            this.grdDetail.RowHeadersWidth = 15;
            this.grdDetail.Size = new System.Drawing.Size(810, 317);
            this.grdDetail.TabIndex = 1;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column1.DataPropertyName = "NO_DOSSIER";
            this.Column1.HeaderText = "No dossier";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column2.DataPropertyName = "Adr_CIVIQUE";
            this.Column2.HeaderText = "Adresse de la propriété";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 380;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Column3.DataPropertyName = "PROPRIO";
            this.Column3.HeaderText = "Propriétaire";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 300;
            // 
            // FormAnalyseDossierRecouvrement
            // 
            this.AllowDelete = false;
            this.AsReport = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 521);
            this.Name = "FormAnalyseDossierRecouvrement";
            this.Text = "Analyse des dossiers en recouvrement";
            this.tabControl.ResumeLayout(false);
            this.tabSaisie.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdDetail)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox groupBox1;
		private CustomDateTimePicker.DateTimePicker dtpAvisRappelDu;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox tbNumLot;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private CustomDateTimePicker.DateTimePicker dtpNoteDeb;
		private CustomDateTimePicker.DateTimePicker dtpAvisRappelAu;
		private DetailGridView grdDetail;
		private System.Windows.Forms.ComboBox cbChoixImpression;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label lblStatut;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
	}
}