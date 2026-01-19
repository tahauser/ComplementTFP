namespace CGTSIM
{
    partial class FormTrouverDossier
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
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.txtCourriel = new CustomControl.CustomTextBox();
			this.txtNom = new CustomControl.CustomTextBox();
			this.lblCourriel = new System.Windows.Forms.Label();
			this.lblNom = new System.Windows.Forms.Label();
			this.toolTip = new System.Windows.Forms.ToolTip(this.components);
			this.txtAdresse = new CustomControl.CustomTextBox();
			this.txtInternet = new CustomControl.CustomTextBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.lblAdresse = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.lblInternet = new System.Windows.Forms.Label();
			this.groupBox3.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// btnOk
			// 
			this.btnOk.Location = new System.Drawing.Point(140, 329);
			this.btnOk.TabIndex = 3;
			this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(220, 329);
			this.btnCancel.TabIndex = 4;
			// 
			// groupBox3
			// 
			this.groupBox3.Controls.Add(this.txtCourriel);
			this.groupBox3.Controls.Add(this.txtNom);
			this.groupBox3.Controls.Add(this.lblCourriel);
			this.groupBox3.Controls.Add(this.lblNom);
			this.groupBox3.Location = new System.Drawing.Point(5, 185);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(425, 130);
			this.groupBox3.TabIndex = 2;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Intervenant externe";
			// 
			// txtCourriel
			// 
			this.txtCourriel.BackColor = System.Drawing.SystemColors.Control;
			this.txtCourriel.Location = new System.Drawing.Point(10, 85);
			this.txtCourriel.Name = "txtCourriel";
			this.txtCourriel.Size = new System.Drawing.Size(400, 20);
			this.txtCourriel.TabIndex = 3;
			this.toolTip.SetToolTip(this.txtCourriel, "Utilisez le \'%\' au début et/ou à la fin de votre filtre");
			this.txtCourriel.TextChanged += new System.EventHandler(this.txtCourriel_TextChanged);
			// 
			// txtNom
			// 
			this.txtNom.BackColor = System.Drawing.SystemColors.Control;
			this.txtNom.Location = new System.Drawing.Point(10, 40);
			this.txtNom.Name = "txtNom";
			this.txtNom.Size = new System.Drawing.Size(400, 20);
			this.txtNom.TabIndex = 1;
			this.toolTip.SetToolTip(this.txtNom, "Utilisez le \'%\' au début et/ou à la fin de votre filtre");
			this.txtNom.TextChanged += new System.EventHandler(this.txtNom_TextChanged);
			// 
			// lblCourriel
			// 
			this.lblCourriel.AutoSize = true;
			this.lblCourriel.Location = new System.Drawing.Point(10, 70);
			this.lblCourriel.Name = "lblCourriel";
			this.lblCourriel.Size = new System.Drawing.Size(82, 13);
			this.lblCourriel.TabIndex = 2;
			this.lblCourriel.Text = "Adresse courriel";
			// 
			// lblNom
			// 
			this.lblNom.AutoSize = true;
			this.lblNom.Location = new System.Drawing.Point(10, 25);
			this.lblNom.Name = "lblNom";
			this.lblNom.Size = new System.Drawing.Size(71, 13);
			this.lblNom.TabIndex = 0;
			this.lblNom.Text = "Nom, Prénom";
			// 
			// txtAdresse
			// 
			this.txtAdresse.BackColor = System.Drawing.SystemColors.Control;
			this.txtAdresse.Location = new System.Drawing.Point(10, 40);
			this.txtAdresse.Name = "txtAdresse";
			this.txtAdresse.Size = new System.Drawing.Size(400, 20);
			this.txtAdresse.TabIndex = 0;
			this.toolTip.SetToolTip(this.txtAdresse, "Utilisez le \'%\' au début et/ou à la fin de votre filtre");
			this.txtAdresse.TextChanged += new System.EventHandler(this.txtAdresse_TextChanged);
			// 
			// txtInternet
			// 
			this.txtInternet.BackColor = System.Drawing.SystemColors.Control;
			this.txtInternet.Location = new System.Drawing.Point(10, 40);
			this.txtInternet.Name = "txtInternet";
			this.txtInternet.Size = new System.Drawing.Size(400, 20);
			this.txtInternet.TabIndex = 1;
			this.toolTip.SetToolTip(this.txtInternet, "Indiquez le code d\'accès à TFP-Internet");
			this.txtInternet.TextChanged += new System.EventHandler(this.txtInternet_TextChanged);
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.txtAdresse);
			this.groupBox2.Controls.Add(this.lblAdresse);
			this.groupBox2.Location = new System.Drawing.Point(5, 95);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(425, 80);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Dossier";
			// 
			// lblAdresse
			// 
			this.lblAdresse.AutoSize = true;
			this.lblAdresse.Location = new System.Drawing.Point(10, 25);
			this.lblAdresse.Name = "lblAdresse";
			this.lblAdresse.Size = new System.Drawing.Size(135, 13);
			this.lblAdresse.TabIndex = 1;
			this.lblAdresse.Text = "No civique, Nom de la voie";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.txtInternet);
			this.groupBox1.Controls.Add(this.lblInternet);
			this.groupBox1.Location = new System.Drawing.Point(5, 5);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(425, 80);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Internet";
			// 
			// lblInternet
			// 
			this.lblInternet.AutoSize = true;
			this.lblInternet.Location = new System.Drawing.Point(10, 25);
			this.lblInternet.Name = "lblInternet";
			this.lblInternet.Size = new System.Drawing.Size(72, 13);
			this.lblInternet.TabIndex = 0;
			this.lblInternet.Text = "Code d\'accès";
			// 
			// FormTrouverDossier
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(434, 366);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox3);
			this.Name = "FormTrouverDossier";
			this.Text = "Trouver dossier/intervenant";
			this.Controls.SetChildIndex(this.groupBox3, 0);
			this.Controls.SetChildIndex(this.groupBox2, 0);
			this.Controls.SetChildIndex(this.btnOk, 0);
			this.Controls.SetChildIndex(this.btnCancel, 0);
			this.Controls.SetChildIndex(this.groupBox1, 0);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblCourriel;
        private CustomControl.CustomTextBox txtNom;
        private CustomControl.CustomTextBox txtCourriel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomControl.CustomTextBox txtAdresse;
        private System.Windows.Forms.Label lblAdresse;
		private System.Windows.Forms.GroupBox groupBox1;
		private CustomControl.CustomTextBox txtInternet;
		private System.Windows.Forms.Label lblInternet;
	}
}