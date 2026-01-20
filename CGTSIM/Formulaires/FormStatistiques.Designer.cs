namespace CGTSIM
{
    partial class FormStatistiques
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
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtpCreation2 = new CustomDateTimePicker.DateTimePicker();
            this.dtpCreation1 = new CustomDateTimePicker.DateTimePicker();
            this.lblPhysique = new System.Windows.Forms.Label();
            this.lblMorale = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.listNote = new CustomControl.CustomListBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.listUser = new CustomControl.CustomListBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(127, 390);
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(207, 390);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton4);
            this.groupBox1.Controls.Add(this.radioButton3);
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(195, 110);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nombre";
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(15, 80);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(166, 17);
            this.radioButton4.TabIndex = 3;
            this.radioButton4.Text = "Par usagers par types de note";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(15, 60);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(166, 17);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.Text = "Par types de note par usagers";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(15, 40);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(116, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "Par codes d\'usager";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(15, 20);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(108, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Par types de note";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtpCreation2);
            this.groupBox2.Controls.Add(this.dtpCreation1);
            this.groupBox2.Controls.Add(this.lblPhysique);
            this.groupBox2.Controls.Add(this.lblMorale);
            this.groupBox2.Location = new System.Drawing.Point(205, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(195, 110);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Notes de TFP";
            // 
            // dtpCreation2
            // 
            this.dtpCreation2.BackColor = System.Drawing.SystemColors.Control;
            this.dtpCreation2.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpCreation2.Location = new System.Drawing.Point(15, 75);
            this.dtpCreation2.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpCreation2.MinDate = new System.DateTime(((long)(0)));
            this.dtpCreation2.Name = "dtpCreation2";
            this.dtpCreation2.Size = new System.Drawing.Size(85, 20);
            this.dtpCreation2.TabIndex = 3;
            this.dtpCreation2.Value = new System.DateTime(((long)(0)));
            // 
            // dtpCreation1
            // 
            this.dtpCreation1.BackColor = System.Drawing.SystemColors.Control;
            this.dtpCreation1.DateFormat = CustomDateTimePicker.DateTimePicker.FormatType.Date;
            this.dtpCreation1.Location = new System.Drawing.Point(15, 35);
            this.dtpCreation1.MaxDate = new System.DateTime(9999, 12, 31, 23, 59, 59, 999);
            this.dtpCreation1.MinDate = new System.DateTime(((long)(0)));
            this.dtpCreation1.Name = "dtpCreation1";
            this.dtpCreation1.Size = new System.Drawing.Size(85, 20);
            this.dtpCreation1.TabIndex = 1;
            this.dtpCreation1.Value = new System.DateTime(((long)(0)));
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
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.listNote);
            this.groupBox3.Enabled = false;
            this.groupBox3.Location = new System.Drawing.Point(5, 125);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(195, 250);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Types de note";
            // 
            // listNote
            // 
            this.listNote.BackColor = System.Drawing.SystemColors.Control;
            this.listNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listNote.Location = new System.Drawing.Point(15, 25);
            this.listNote.Name = "listNote";
            this.listNote.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listNote.Size = new System.Drawing.Size(165, 210);
            this.listNote.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.listUser);
            this.groupBox4.Location = new System.Drawing.Point(205, 125);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(195, 250);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Utilisateurs";
            // 
            // listUser
            // 
            this.listUser.BackColor = System.Drawing.SystemColors.Control;
            this.listUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listUser.Location = new System.Drawing.Point(15, 25);
            this.listUser.Name = "listUser";
            this.listUser.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listUser.Size = new System.Drawing.Size(165, 210);
            this.listUser.TabIndex = 0;
            // 
            // FormStatistiques
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(409, 427);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormStatistiques";
            this.Text = "Statistiques de TFP";
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.groupBox3, 0);
            this.Controls.SetChildIndex(this.groupBox4, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.GroupBox groupBox2;
        private CustomDateTimePicker.DateTimePicker dtpCreation2;
        private CustomDateTimePicker.DateTimePicker dtpCreation1;
        internal System.Windows.Forms.Label lblPhysique;
        internal System.Windows.Forms.Label lblMorale;
        private System.Windows.Forms.GroupBox groupBox3;
        private CustomControl.CustomListBox listNote;
        private System.Windows.Forms.GroupBox groupBox4;
        private CustomControl.CustomListBox listUser;
    }
}