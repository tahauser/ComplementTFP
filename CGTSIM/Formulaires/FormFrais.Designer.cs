namespace CGTSIM
{
    partial class FormFrais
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
            this.lblMorale = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ntbFrais = new CustomControl.NumericTextBox();
            this.lblFrais = new System.Windows.Forms.Label();
            this.lblPhysique = new System.Windows.Forms.Label();
            this.ntbPhysique = new CustomControl.NumericTextBox();
            this.ntbMorale = new CustomControl.NumericTextBox();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(90, 210);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(170, 210);
            // 
            // lblMorale
            // 
            this.lblMorale.AutoSize = true;
            this.lblMorale.Location = new System.Drawing.Point(15, 60);
            this.lblMorale.Name = "lblMorale";
            this.lblMorale.Size = new System.Drawing.Size(65, 13);
            this.lblMorale.TabIndex = 2;
            this.lblMorale.Text = "Pers. morale";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.ntbFrais);
            this.groupBox1.Controls.Add(this.lblFrais);
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(325, 75);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Certificat";
            // 
            // ntbFrais
            // 
            this.ntbFrais.BackColor = System.Drawing.SystemColors.Control;
            this.ntbFrais.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbFrais.Location = new System.Drawing.Point(15, 35);
            this.ntbFrais.MaxLength = 6;
            this.ntbFrais.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbFrais.Multiline = true;
            this.ntbFrais.Name = "ntbFrais";
            this.ntbFrais.Size = new System.Drawing.Size(75, 20);
            this.ntbFrais.TabIndex = 1;
            this.ntbFrais.Text = "0,00";
            this.ntbFrais.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.ntbFrais, "Saisie des frais de certificat");
            this.ntbFrais.UseGroupSeparator = false;
            this.ntbFrais.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lblFrais
            // 
            this.lblFrais.AutoSize = true;
            this.lblFrais.Location = new System.Drawing.Point(15, 20);
            this.lblFrais.Name = "lblFrais";
            this.lblFrais.Size = new System.Drawing.Size(29, 13);
            this.lblFrais.TabIndex = 0;
            this.lblFrais.Text = "Frais";
            // 
            // lblPhysique
            // 
            this.lblPhysique.AutoSize = true;
            this.lblPhysique.Location = new System.Drawing.Point(15, 20);
            this.lblPhysique.Name = "lblPhysique";
            this.lblPhysique.Size = new System.Drawing.Size(76, 13);
            this.lblPhysique.TabIndex = 0;
            this.lblPhysique.Text = "Pers. physique";
            // 
            // ntbPhysique
            // 
            this.ntbPhysique.BackColor = System.Drawing.SystemColors.Control;
            this.ntbPhysique.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbPhysique.Location = new System.Drawing.Point(15, 35);
            this.ntbPhysique.MaxLength = 6;
            this.ntbPhysique.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbPhysique.Name = "ntbPhysique";
            this.ntbPhysique.Size = new System.Drawing.Size(75, 20);
            this.ntbPhysique.TabIndex = 1;
            this.ntbPhysique.Text = "0,00";
            this.ntbPhysique.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.ntbPhysique, "Saisie des frais par personne physique");
            this.ntbPhysique.UseGroupSeparator = false;
            this.ntbPhysique.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // ntbMorale
            // 
            this.ntbMorale.BackColor = System.Drawing.SystemColors.Control;
            this.ntbMorale.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbMorale.Location = new System.Drawing.Point(15, 75);
            this.ntbMorale.MaxLength = 6;
            this.ntbMorale.MinValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbMorale.Name = "ntbMorale";
            this.ntbMorale.Size = new System.Drawing.Size(75, 20);
            this.ntbMorale.TabIndex = 3;
            this.ntbMorale.Text = "0,00";
            this.ntbMorale.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip.SetToolTip(this.ntbMorale, "Saisie des frais par personne morale");
            this.ntbMorale.UseGroupSeparator = false;
            this.ntbMorale.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.lblPhysique);
            this.groupBox2.Controls.Add(this.ntbPhysique);
            this.groupBox2.Controls.Add(this.ntbMorale);
            this.groupBox2.Controls.Add(this.lblMorale);
            this.groupBox2.Location = new System.Drawing.Point(5, 85);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(325, 110);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Avis d\'exécution";
            // 
            // FormFrais
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 247);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormFrais";
            this.Text = "Coûts et frais des certificats";
            this.Load += new System.EventHandler(this.FormParametre_Load);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Label lblMorale;
        private System.Windows.Forms.GroupBox groupBox1;
        private CustomControl.NumericTextBox ntbPhysique;
        private CustomControl.NumericTextBox ntbMorale;
        private CustomControl.NumericTextBox ntbFrais;
        internal System.Windows.Forms.Label lblFrais;
        internal System.Windows.Forms.Label lblPhysique;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}