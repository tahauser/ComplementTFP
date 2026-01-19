namespace CGTSIM
{
    partial class FormMandatSaisie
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
            this.grdDetail = new CGTSIM.DetailGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbChoixImpression = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbNumLot = new System.Windows.Forms.TextBox();
            this.tabControl.SuspendLayout();
            this.tabSaisie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdDetail)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabListe
            // 
            this.tabListe.Size = new System.Drawing.Size(827, 440);
            // 
            // tabControl
            // 
            this.tabControl.Size = new System.Drawing.Size(835, 466);
            // 
            // tabSaisie
            // 
            this.tabSaisie.Controls.Add(this.groupBox1);
            this.tabSaisie.Controls.Add(this.grdDetail);
            this.tabSaisie.Size = new System.Drawing.Size(827, 440);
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
            this.grdDetail.Location = new System.Drawing.Point(5, 130);
            this.grdDetail.Name = "grdDetail";
            this.grdDetail.RowHeadersWidth = 15;
            this.grdDetail.Size = new System.Drawing.Size(815, 305);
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
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cbChoixImpression);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tbNumLot);
            this.groupBox1.Location = new System.Drawing.Point(5, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(815, 120);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(635, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 39);
            this.label2.TabIndex = 4;
            this.label2.Text = "Courant";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Rapport";
            // 
            // cbChoixImpression
            // 
            this.cbChoixImpression.BackColor = System.Drawing.SystemColors.Control;
            this.cbChoixImpression.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChoixImpression.FormattingEnabled = true;
            this.cbChoixImpression.Items.AddRange(new object[] {
            "Certificat du président",
            "Endos du certificat",
            "Taxes à recevoir",
            "Frais de huissier",
            "Liste pour huissier"});
            this.cbChoixImpression.Location = new System.Drawing.Point(10, 75);
            this.cbChoixImpression.Name = "cbChoixImpression";
            this.cbChoixImpression.Size = new System.Drawing.Size(275, 21);
            this.cbChoixImpression.TabIndex = 3;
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
            this.tbNumLot.Size = new System.Drawing.Size(75, 20);
            this.tbNumLot.TabIndex = 1;
            // 
            // FormMandatSaisie
            // 
            this.AllowDelete = false;
            this.AsReport = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 476);
            this.Name = "FormMandatSaisie";
            this.Text = "Certificats du président";
            this.tabControl.ResumeLayout(false);
            this.tabSaisie.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.enhancedErrorProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdDetail)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DetailGridView grdDetail;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ComboBox cbChoixImpression;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox tbNumLot;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
	}
}