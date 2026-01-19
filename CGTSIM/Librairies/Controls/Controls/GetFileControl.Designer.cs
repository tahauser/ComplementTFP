namespace CustomControl
{
    partial class GetFileControl
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtFichier = new System.Windows.Forms.TextBox();
            this.btnParcourir = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // txtFichier
            // 
            this.txtFichier.BackColor = System.Drawing.SystemColors.Control;
            this.txtFichier.Enabled = false;
            this.txtFichier.Location = new System.Drawing.Point(0, 2);
            this.txtFichier.Name = "txtFichier";
            this.txtFichier.Size = new System.Drawing.Size(240, 20);
            this.txtFichier.TabIndex = 0;
            this.toolTip.SetToolTip(this.txtFichier, "Saisie du nom du fichier incluant le répertoire");
            // 
            // btnParcourir
            // 
            this.btnParcourir.AutoSize = true;
            this.btnParcourir.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnParcourir.Location = new System.Drawing.Point(239, 0);
            this.btnParcourir.Name = "btnParcourir";
            this.btnParcourir.Size = new System.Drawing.Size(60, 23);
            this.btnParcourir.TabIndex = 1;
            this.btnParcourir.TabStop = false;
            this.btnParcourir.Text = "Parcourir";
            this.btnParcourir.Click += new System.EventHandler(this.btnParcourir_Click);
            this.btnParcourir.Validating += new System.ComponentModel.CancelEventHandler(this.btnParcourir_Validating);
            // 
            // openFileDialog
            // 
            this.openFileDialog.CheckFileExists = false;
            this.openFileDialog.FileName = "openFileDialog";
            // 
            // GetFileControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnParcourir);
            this.Controls.Add(this.txtFichier);
            this.Name = "GetFileControl";
            this.Size = new System.Drawing.Size(300, 22);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnParcourir;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        public System.Windows.Forms.TextBox txtFichier;
    }
}
