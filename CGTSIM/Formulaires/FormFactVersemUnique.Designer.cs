
namespace CGTSIM
{
    partial class FormFactVersemUnique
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
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.getFileControl = new CustomControl.GetFileControl();
            this.lblSource = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.ntbAnnee = new CustomControl.NumericTextBox();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(140, 174);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(220, 174);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.getFileControl);
            this.groupBox4.Controls.Add(this.lblSource);
            this.groupBox4.Location = new System.Drawing.Point(5, 5);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(420, 75);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Unités à vérifier";
            // 
            // getFileControl
            // 
            this.getFileControl.Filter = null;
            this.getFileControl.Location = new System.Drawing.Point(15, 35);
            this.getFileControl.Name = "getFileControl";
            this.getFileControl.Size = new System.Drawing.Size(387, 22);
            this.getFileControl.TabIndex = 1;
            // 
            // lblSource
            // 
            this.lblSource.AutoSize = true;
            this.lblSource.Location = new System.Drawing.Point(15, 20);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(64, 13);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Fichier texte";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblDate);
            this.groupBox2.Controls.Add(this.lblAnnee);
            this.groupBox2.Controls.Add(this.ntbAnnee);
            this.groupBox2.Location = new System.Drawing.Point(5, 85);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(420, 75);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Date de facturation";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(70, 38);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(65, 13);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "9999/99/99";
            // 
            // lblAnnee
            // 
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.Location = new System.Drawing.Point(15, 20);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(38, 13);
            this.lblAnnee.TabIndex = 0;
            this.lblAnnee.Text = "Année";
            // 
            // ntbAnnee
            // 
            this.ntbAnnee.BackColor = System.Drawing.SystemColors.Control;
            this.ntbAnnee.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ntbAnnee.Location = new System.Drawing.Point(15, 35);
            this.ntbAnnee.Mask = "0000";
            this.ntbAnnee.MaxLength = 4;
            this.ntbAnnee.MaxValue = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.ntbAnnee.MinValue = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.ntbAnnee.Name = "ntbAnnee";
            this.ntbAnnee.Size = new System.Drawing.Size(50, 20);
            this.ntbAnnee.TabIndex = 1;
            this.ntbAnnee.Text = "0";
            this.ntbAnnee.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ntbAnnee.UseGroupSeparator = false;
            this.ntbAnnee.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.ntbAnnee.Validated += new System.EventHandler(this.ntbAnnee_Validated);
            // 
            // FormFactVersemUnique
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 211);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox4);
            this.Name = "FormFactVersemUnique";
            this.Text = "Dossiers avec versement unique";
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox4, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox4;
        private CustomControl.GetFileControl getFileControl;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblAnnee;
        private CustomControl.NumericTextBox ntbAnnee;
    }
}