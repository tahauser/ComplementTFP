namespace CGTSIM
{
    partial class FormMembreInternet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMembreInternet));
            this.grdIntervenant = new System.Windows.Forms.DataGridView();
            this.Code_acces = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tel_residence = new DataGridViewFormattedElements.DataGridViewFormattedColumn();
            this.Tel_bureau = new DataGridViewFormattedElements.DataGridViewFormattedColumn();
            this.Tel_mobile = new DataGridViewFormattedElements.DataGridViewFormattedColumn();
            this.Adr_courriel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Type_emploi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Type_acces = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Statut = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Langue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Maitre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnEffacer = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnEnvoyer = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewFormattedColumn1 = new DataGridViewFormattedElements.DataGridViewFormattedColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grdIntervenant)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.CausesValidation = false;
            this.btnOk.Location = new System.Drawing.Point(540, 425);
            this.btnOk.Visible = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(580, 425);
            this.btnCancel.Text = "Quitter";
            // 
            // grdIntervenant
            // 
            this.grdIntervenant.AllowUserToAddRows = false;
            this.grdIntervenant.AllowUserToDeleteRows = false;
            this.grdIntervenant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdIntervenant.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Code_acces,
            this.Nom,
            this.Tel_residence,
            this.Tel_bureau,
            this.Tel_mobile,
            this.Adr_courriel,
            this.Type_emploi,
            this.Type_acces,
            this.Statut,
            this.Langue,
            this.Maitre});
            this.grdIntervenant.Location = new System.Drawing.Point(20, 20);
            this.grdIntervenant.Name = "grdIntervenant";
            this.grdIntervenant.RowHeadersWidth = 15;
            this.grdIntervenant.Size = new System.Drawing.Size(1190, 385);
            this.grdIntervenant.TabIndex = 5;
            // 
            // Code_acces
            // 
            this.Code_acces.DataPropertyName = "Code_acces";
            this.Code_acces.HeaderText = "Code d\'accès";
            this.Code_acces.Name = "Code_acces";
            this.Code_acces.ReadOnly = true;
            // 
            // Nom
            // 
            this.Nom.DataPropertyName = "Nom";
            this.Nom.HeaderText = "Nom";
            this.Nom.Name = "Nom";
            this.Nom.ReadOnly = true;
            this.Nom.Width = 215;
            // 
            // Tel_residence
            // 
            this.Tel_residence.DataPropertyName = "Tel_residence";
            this.Tel_residence.HeaderText = "Tél. résidence";
            this.Tel_residence.Mask = "000 000-0000";
            this.Tel_residence.Name = "Tel_residence";
            this.Tel_residence.ToolTipText = "Numéro de téléphone résidentiel du membre";
            // 
            // Tel_bureau
            // 
            this.Tel_bureau.DataPropertyName = "Tel_bureau";
            this.Tel_bureau.HeaderText = "Tél. bureau";
            this.Tel_bureau.Mask = "000 000-0000 9999";
            this.Tel_bureau.Name = "Tel_bureau";
            this.Tel_bureau.ToolTipText = "Numéro de téléphone commercial du membre";
            this.Tel_bureau.Width = 110;
            // 
            // Tel_mobile
            // 
            this.Tel_mobile.DataPropertyName = "Tel_mobile";
            this.Tel_mobile.HeaderText = "Tél. mobile";
            this.Tel_mobile.Mask = "000 000-0000";
            this.Tel_mobile.Name = "Tel_mobile";
            this.Tel_mobile.ToolTipText = "Numéro de téléphone mobile du membre";
            // 
            // Adr_courriel
            // 
            this.Adr_courriel.DataPropertyName = "Adr_courriel";
            this.Adr_courriel.HeaderText = "Courriel";
            this.Adr_courriel.Name = "Adr_courriel";
            this.Adr_courriel.ToolTipText = "Adresse courriel du membre";
            this.Adr_courriel.Width = 225;
            // 
            // Type_emploi
            // 
            this.Type_emploi.DataPropertyName = "Type_emploi";
            this.Type_emploi.HeaderText = "Type d\'emploi";
            this.Type_emploi.Name = "Type_emploi";
            this.Type_emploi.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Type_emploi.ToolTipText = "Type d\'emploi du membre";
            this.Type_emploi.Width = 85;
            // 
            // Type_acces
            // 
            this.Type_acces.DataPropertyName = "Type_acces";
            this.Type_acces.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Type_acces.HeaderText = "Type d\'accès";
            this.Type_acces.Items.AddRange(new object[] {
            "Propriétaire",
            "Notaire",
            "Partenaire"});
            this.Type_acces.Name = "Type_acces";
            this.Type_acces.ToolTipText = "Type d\'accès du membre";
            this.Type_acces.Width = 85;
            // 
            // Statut
            // 
            this.Statut.DataPropertyName = "Statut";
            this.Statut.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Statut.HeaderText = "Statut";
            this.Statut.Items.AddRange(new object[] {
            "Valide",
            "Invalide"});
            this.Statut.Name = "Statut";
            this.Statut.ToolTipText = "Statut du membre";
            this.Statut.Width = 75;
            // 
            // Langue
            // 
            this.Langue.DataPropertyName = "Langue";
            this.Langue.HeaderText = "Langue";
            this.Langue.Name = "Langue";
            this.Langue.ReadOnly = true;
            this.Langue.Width = 60;
            // 
            // Maitre
            // 
            this.Maitre.DataPropertyName = "Maitre";
            this.Maitre.HeaderText = "Maitre";
            this.Maitre.Name = "Maitre";
            this.Maitre.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Maitre.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Maitre.Visible = false;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(20, 420);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 13);
            this.lblCount.TabIndex = 6;
            // 
            // btnEffacer
            // 
            this.btnEffacer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEffacer.AutoSize = true;
            this.btnEffacer.Image = ((System.Drawing.Image)(resources.GetObject("btnEffacer.Image")));
            this.btnEffacer.Location = new System.Drawing.Point(1126, 425);
            this.btnEffacer.Name = "btnEffacer";
            this.btnEffacer.Size = new System.Drawing.Size(26, 23);
            this.btnEffacer.TabIndex = 2;
            this.toolTip.SetToolTip(this.btnEffacer, "Efface les comptes sélectionnés");
            this.btnEffacer.UseVisualStyleBackColor = true;
            this.btnEffacer.Click += new System.EventHandler(this.btnEffacer_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnregistrer.AutoSize = true;
            this.btnEnregistrer.Image = ((System.Drawing.Image)(resources.GetObject("btnEnregistrer.Image")));
            this.btnEnregistrer.Location = new System.Drawing.Point(1155, 425);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(26, 23);
            this.btnEnregistrer.TabIndex = 3;
            this.toolTip.SetToolTip(this.btnEnregistrer, "Met à jour les changements de statut");
            this.btnEnregistrer.UseVisualStyleBackColor = true;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // btnEnvoyer
            // 
            this.btnEnvoyer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnvoyer.AutoSize = true;
            this.btnEnvoyer.Image = ((System.Drawing.Image)(resources.GetObject("btnEnvoyer.Image")));
            this.btnEnvoyer.Location = new System.Drawing.Point(1184, 425);
            this.btnEnvoyer.Name = "btnEnvoyer";
            this.btnEnvoyer.Size = new System.Drawing.Size(26, 23);
            this.btnEnvoyer.TabIndex = 4;
            this.toolTip.SetToolTip(this.btnEnvoyer, "Envoi un courriel de confirmation");
            this.btnEnvoyer.UseVisualStyleBackColor = true;
            this.btnEnvoyer.Click += new System.EventHandler(this.btnEnvoyer_Click);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Code_acces";
            this.dataGridViewTextBoxColumn1.HeaderText = "Code d\'accès";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 97;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Nom";
            this.dataGridViewTextBoxColumn2.HeaderText = "Nom";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 54;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Prenom";
            this.dataGridViewTextBoxColumn3.HeaderText = "Prénom";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 68;
            // 
            // dataGridViewFormattedColumn1
            // 
            this.dataGridViewFormattedColumn1.HeaderText = "Tél. résidence";
            this.dataGridViewFormattedColumn1.Mask = "000 000-0000 0000";
            this.dataGridViewFormattedColumn1.Name = "dataGridViewFormattedColumn1";
            this.dataGridViewFormattedColumn1.Width = 80;
            // 
            // FormMembreInternet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1234, 462);
            this.Controls.Add(this.btnEnvoyer);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.btnEffacer);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.grdIntervenant);
            this.Name = "FormMembreInternet";
            this.Text = "Accès TFP Internet";
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.grdIntervenant, 0);
            this.Controls.SetChildIndex(this.lblCount, 0);
            this.Controls.SetChildIndex(this.btnEffacer, 0);
            this.Controls.SetChildIndex(this.btnEnregistrer, 0);
            this.Controls.SetChildIndex(this.btnEnvoyer, 0);
            ((System.ComponentModel.ISupportInitialize)(this.grdIntervenant)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.DataGridView grdIntervenant;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnEffacer;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnEnvoyer;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewFormattedElements.DataGridViewFormattedColumn dataGridViewFormattedColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Code_acces;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nom;
        private DataGridViewFormattedElements.DataGridViewFormattedColumn Tel_residence;
        private DataGridViewFormattedElements.DataGridViewFormattedColumn Tel_bureau;
        private DataGridViewFormattedElements.DataGridViewFormattedColumn Tel_mobile;
        private System.Windows.Forms.DataGridViewTextBoxColumn Adr_courriel;
        private System.Windows.Forms.DataGridViewTextBoxColumn Type_emploi;
        private System.Windows.Forms.DataGridViewComboBoxColumn Type_acces;
        private System.Windows.Forms.DataGridViewComboBoxColumn Statut;
        private System.Windows.Forms.DataGridViewTextBoxColumn Langue;
        private System.Windows.Forms.DataGridViewTextBoxColumn Maitre;
    }
}