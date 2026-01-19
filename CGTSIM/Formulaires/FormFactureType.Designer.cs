namespace CGTSIM
{
    partial class FormFactureType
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtpCreation2 = new CustomDateTimePicker.DateTimePicker();
            this.dtpCreation1 = new CustomDateTimePicker.DateTimePicker();
            this.lblPhysique = new System.Windows.Forms.Label();
            this.lblMorale = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(77, 200);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(157, 200);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtpCreation2);
            this.groupBox2.Controls.Add(this.dtpCreation1);
            this.groupBox2.Controls.Add(this.lblPhysique);
            this.groupBox2.Controls.Add(this.lblMorale);
            this.groupBox2.Location = new System.Drawing.Point(5, 75);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(295, 110);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Notes de TFP";
            // 
            // dtpCreation2
            // 
            this.dtpCreation2.BackColor = System.Drawing.SystemColors.Control;
            this.dtpCreation2.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpCreation2.Location = new System.Drawing.Point(15, 75);
            this.dtpCreation2.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpCreation2.MinDate = System.DateTime.Today;
            this.dtpCreation2.Name = "dtpCreation2";
            this.dtpCreation2.Size = new System.Drawing.Size(85, 20);
            this.dtpCreation2.TabIndex = 3;
            //Hatim - 2026-01-07 - Start
            this.dtpCreation2.Value = System.DateTime.Today;
            //Hatim - 2026-01-07 - End
            // 
            // dtpCreation1
            // 
            this.dtpCreation1.BackColor = System.Drawing.SystemColors.Control;
            this.dtpCreation1.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpCreation1.Location = new System.Drawing.Point(15, 35);
            this.dtpCreation1.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpCreation1.MinDate = System.DateTime.Today;
            this.dtpCreation1.Name = "dtpCreation1";
            this.dtpCreation1.Size = new System.Drawing.Size(85, 20);
            this.dtpCreation1.TabIndex = 1;
            this.dtpCreation1.Value = System.DateTime.Today;
            // 
            // lblPhysique
            // 
            this.lblPhysique.AutoSize = true;
            this.lblPhysique.Location = new System.Drawing.Point(15, 20);
            this.lblPhysique.Name = "lblPhysique";
            this.lblPhysique.Size = new System.Drawing.Size(43, 13);
            this.lblPhysique.TabIndex = 0;
            this.lblPhysique.Text = "Entre le";
            // 
            // lblMorale
            // 
            this.lblMorale.AutoSize = true;
            this.lblMorale.Location = new System.Drawing.Point(15, 60);
            this.lblMorale.Name = "lblMorale";
            this.lblMorale.Size = new System.Drawing.Size(27, 13);
            this.lblMorale.TabIndex = 2;
            this.lblMorale.Text = "et le";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(295, 65);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(15, 35);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(266, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "Selon les codes utilisés après la date de facturation";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(15, 15);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(267, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Selon les codes utilisés avant la date de facturation";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // FormFactureType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(309, 237);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Name = "FormFactureType";
            this.Text = "Factures selon les types de note";
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private CustomDateTimePicker.DateTimePicker dtpCreation2;
        private CustomDateTimePicker.DateTimePicker dtpCreation1;
        internal System.Windows.Forms.Label lblPhysique;
        internal System.Windows.Forms.Label lblMorale;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
    }
}