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
			this.label4 = new System.Windows.Forms.Label();
			this.tbNumLot = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.dtpNoteDeb = new CustomDateTimePicker.DateTimePicker();
			this.dtpAvisRappelAu = new CustomDateTimePicker.DateTimePicker();
			this.dtpAvisRappelDu = new CustomDateTimePicker.DateTimePicker();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.cbChoixImpression = new System.Windows.Forms.ComboBox();
			this.grdDetail = new CGTSIM.DetailGridView();
			this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.tabControl.SuspendLayout();
			this.tabSaisie.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.grdDetail)).BeginInit();
			this.SuspendLayout();
			// 
			// tabListe
			// 
			this.tabListe.Size = new System.Drawing.Size(679, 497);
			// 
			// tabControl
			// 
			this.tabControl.Size = new System.Drawing.Size(687, 523);
			// 
			// tabSaisie
			// 
			this.tabSaisie.Controls.Add(this.grdDetail);
			this.tabSaisie.Controls.Add(this.groupBox2);
			this.tabSaisie.Controls.Add(this.groupBox1);
			this.tabSaisie.Size = new System.Drawing.Size(679, 497);
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.tbNumLot);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.dtpNoteDeb);
			this.groupBox1.Controls.Add(this.dtpAvisRappelAu);
			this.groupBox1.Controls.Add(this.dtpAvisRappelDu);
			this.groupBox1.Location = new System.Drawing.Point(8, 23);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(371, 141);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Avis de rappel";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(41, 76);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(73, 13);
			this.label4.TabIndex = 7;
			this.label4.Text = "Numéro de lot";
			// 
			// tbNumLot
			// 
			this.tbNumLot.Location = new System.Drawing.Point(39, 91);
			this.tbNumLot.Name = "tbNumLot";
			this.tbNumLot.ReadOnly = true;
			this.tbNumLot.Size = new System.Drawing.Size(98, 20);
			this.tbNumLot.TabIndex = 6;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(193, 74);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(85, 13);
			this.label3.TabIndex = 5;
			this.label3.Text = "Notes à partir de";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(194, 31);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(20, 13);
			this.label2.TabIndex = 4;
			this.label2.Text = "Au";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(41, 31);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(21, 13);
			this.label1.TabIndex = 3;
			this.label1.Text = "Du";
			// 
			// dtpNoteDeb
			// 
			this.dtpNoteDeb.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
			this.dtpNoteDeb.Location = new System.Drawing.Point(190, 91);
			this.dtpNoteDeb.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
			this.dtpNoteDeb.MinDate = new System.DateTime(((long)(0)));
			this.dtpNoteDeb.Name = "dtpNoteDeb";
			this.dtpNoteDeb.Size = new System.Drawing.Size(85, 20);
			this.dtpNoteDeb.TabIndex = 2;
			this.dtpNoteDeb.Value = new System.DateTime(((long)(0)));
			// 
			// dtpAvisRappelAu
			// 
			this.dtpAvisRappelAu.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
			this.dtpAvisRappelAu.Location = new System.Drawing.Point(190, 48);
			this.dtpAvisRappelAu.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
			this.dtpAvisRappelAu.MinDate = new System.DateTime(((long)(0)));
			this.dtpAvisRappelAu.Name = "dtpAvisRappelAu";
			this.dtpAvisRappelAu.Size = new System.Drawing.Size(85, 20);
			this.dtpAvisRappelAu.TabIndex = 1;
			this.dtpAvisRappelAu.Value = new System.DateTime(((long)(0)));
			// 
			// dtpAvisRappelDu
			// 
			this.dtpAvisRappelDu.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
			this.dtpAvisRappelDu.Location = new System.Drawing.Point(39, 48);
			this.dtpAvisRappelDu.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
			this.dtpAvisRappelDu.MinDate = new System.DateTime(((long)(0)));
			this.dtpAvisRappelDu.Name = "dtpAvisRappelDu";
			this.dtpAvisRappelDu.Size = new System.Drawing.Size(85, 20);
			this.dtpAvisRappelDu.TabIndex = 0;
			this.dtpAvisRappelDu.Value = new System.DateTime(((long)(0)));
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.cbChoixImpression);
			this.groupBox2.Location = new System.Drawing.Point(385, 23);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(285, 141);
			this.groupBox2.TabIndex = 2;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Editer";
			// 
			// cbChoixImpression
			// 
			this.cbChoixImpression.FormattingEnabled = true;
			this.cbChoixImpression.Items.AddRange(new object[] {
            "Liste des adresses",
            "Analyse des dossiers avec regroupement",
            "Analyse des dossiers avec regroupement et notes"});
			this.cbChoixImpression.Location = new System.Drawing.Point(6, 48);
			this.cbChoixImpression.Name = "cbChoixImpression";
			this.cbChoixImpression.Size = new System.Drawing.Size(273, 21);
			this.cbChoixImpression.TabIndex = 3;
			this.cbChoixImpression.Text = "Liste des adresses";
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
			this.grdDetail.Location = new System.Drawing.Point(8, 170);
			this.grdDetail.Name = "grdDetail";
			this.grdDetail.RowHeadersWidth = 15;
			this.grdDetail.Size = new System.Drawing.Size(662, 319);
			this.grdDetail.TabIndex = 3;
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
			this.Column2.Width = 200;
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
			this.AsReport = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(686, 523);
			this.IsOneToMany = true;
			this.Name = "FormAnalyseDossierRecouvrement";
			this.Text = "Analyse des dossiers en recouvrement";
			this.tabControl.ResumeLayout(false);
			this.tabSaisie.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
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
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.ComboBox cbChoixImpression;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
	}
}