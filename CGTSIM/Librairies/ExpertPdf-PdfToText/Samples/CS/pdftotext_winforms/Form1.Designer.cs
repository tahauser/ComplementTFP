namespace pdftotext_winforms
{
    partial class Form1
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
            this.textBoxPdfDoc = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSelectPDF = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.textBoxLicenseKey = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cbHtmlEnabled = new System.Windows.Forms.CheckBox();
            this.textBoxHtmlCharset = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.cbMarkPageBreaks = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.radioButtonUTF8 = new System.Windows.Forms.RadioButton();
            this.radioButtonLatin = new System.Windows.Forms.RadioButton();
            this.radioButtonAscii = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.radioButtonReadingLayout = new System.Windows.Forms.RadioButton();
            this.radioButtonOriginalLayout = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxStartPage = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxEndPage = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnConvert = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxPdfDoc
            // 
            this.textBoxPdfDoc.Location = new System.Drawing.Point(15, 25);
            this.textBoxPdfDoc.Name = "textBoxPdfDoc";
            this.textBoxPdfDoc.Size = new System.Drawing.Size(387, 20);
            this.textBoxPdfDoc.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "PDF document to convert:";
            // 
            // btnSelectPDF
            // 
            this.btnSelectPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectPDF.Location = new System.Drawing.Point(408, 23);
            this.btnSelectPDF.Name = "btnSelectPDF";
            this.btnSelectPDF.Size = new System.Drawing.Size(75, 23);
            this.btnSelectPDF.TabIndex = 2;
            this.btnSelectPDF.Text = "Browse";
            this.btnSelectPDF.UseVisualStyleBackColor = true;
            this.btnSelectPDF.Click += new System.EventHandler(this.btnSelectPDF_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panel6);
            this.groupBox1.Controls.Add(this.panel5);
            this.groupBox1.Controls.Add(this.panel4);
            this.groupBox1.Controls.Add(this.panel3);
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(15, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(468, 367);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Converter Options";
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.textBoxLicenseKey);
            this.panel6.Controls.Add(this.label10);
            this.panel6.Location = new System.Drawing.Point(29, 298);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(433, 58);
            this.panel6.TabIndex = 8;
            // 
            // textBoxLicenseKey
            // 
            this.textBoxLicenseKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxLicenseKey.Location = new System.Drawing.Point(42, 30);
            this.textBoxLicenseKey.Name = "textBoxLicenseKey";
            this.textBoxLicenseKey.Size = new System.Drawing.Size(258, 20);
            this.textBoxLicenseKey.TabIndex = 1;
            this.textBoxLicenseKey.Text = "Demo";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(5, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(129, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "Enter License Key String: ";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.textBoxPassword);
            this.panel5.Controls.Add(this.label9);
            this.panel5.Location = new System.Drawing.Point(29, 234);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(433, 58);
            this.panel5.TabIndex = 8;
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPassword.Location = new System.Drawing.Point(42, 30);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(258, 20);
            this.textBoxPassword.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(5, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(102, 13);
            this.label9.TabIndex = 0;
            this.label9.Text = "Password (optional):";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Controls.Add(this.cbHtmlEnabled);
            this.panel4.Controls.Add(this.textBoxHtmlCharset);
            this.panel4.Location = new System.Drawing.Point(31, 179);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(431, 49);
            this.panel4.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "HTML Output Options:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(145, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "HTML Charset:";
            // 
            // cbHtmlEnabled
            // 
            this.cbHtmlEnabled.AutoSize = true;
            this.cbHtmlEnabled.Checked = true;
            this.cbHtmlEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbHtmlEnabled.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbHtmlEnabled.Location = new System.Drawing.Point(40, 30);
            this.cbHtmlEnabled.Name = "cbHtmlEnabled";
            this.cbHtmlEnabled.Size = new System.Drawing.Size(65, 17);
            this.cbHtmlEnabled.TabIndex = 2;
            this.cbHtmlEnabled.Text = "Enabled";
            this.cbHtmlEnabled.UseVisualStyleBackColor = true;
            // 
            // textBoxHtmlCharset
            // 
            this.textBoxHtmlCharset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxHtmlCharset.Location = new System.Drawing.Point(230, 27);
            this.textBoxHtmlCharset.Name = "textBoxHtmlCharset";
            this.textBoxHtmlCharset.Size = new System.Drawing.Size(68, 20);
            this.textBoxHtmlCharset.TabIndex = 3;
            this.textBoxHtmlCharset.Text = "utf-8";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.cbMarkPageBreaks);
            this.panel3.Location = new System.Drawing.Point(31, 126);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(431, 50);
            this.panel3.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Page Breaks:";
            // 
            // cbMarkPageBreaks
            // 
            this.cbMarkPageBreaks.AutoSize = true;
            this.cbMarkPageBreaks.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMarkPageBreaks.Location = new System.Drawing.Point(40, 30);
            this.cbMarkPageBreaks.Name = "cbMarkPageBreaks";
            this.cbMarkPageBreaks.Size = new System.Drawing.Size(114, 17);
            this.cbMarkPageBreaks.TabIndex = 2;
            this.cbMarkPageBreaks.Text = "Mark Page Breaks";
            this.cbMarkPageBreaks.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.radioButtonUTF8);
            this.panel2.Controls.Add(this.radioButtonLatin);
            this.panel2.Controls.Add(this.radioButtonAscii);
            this.panel2.Location = new System.Drawing.Point(29, 72);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(433, 48);
            this.panel2.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Output Text Encoding:";
            // 
            // radioButtonUTF8
            // 
            this.radioButtonUTF8.AutoSize = true;
            this.radioButtonUTF8.Checked = true;
            this.radioButtonUTF8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonUTF8.Location = new System.Drawing.Point(40, 30);
            this.radioButtonUTF8.Name = "radioButtonUTF8";
            this.radioButtonUTF8.Size = new System.Drawing.Size(55, 17);
            this.radioButtonUTF8.TabIndex = 1;
            this.radioButtonUTF8.TabStop = true;
            this.radioButtonUTF8.Text = "UTF-8";
            this.radioButtonUTF8.UseVisualStyleBackColor = true;
            this.radioButtonUTF8.CheckedChanged += new System.EventHandler(this.radioButtonUTF8_CheckedChanged);
            // 
            // radioButtonLatin
            // 
            this.radioButtonLatin.AutoSize = true;
            this.radioButtonLatin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonLatin.Location = new System.Drawing.Point(120, 30);
            this.radioButtonLatin.Name = "radioButtonLatin";
            this.radioButtonLatin.Size = new System.Drawing.Size(79, 17);
            this.radioButtonLatin.TabIndex = 1;
            this.radioButtonLatin.Text = "ISO-8859-1";
            this.radioButtonLatin.UseVisualStyleBackColor = true;
            this.radioButtonLatin.CheckedChanged += new System.EventHandler(this.radioButtonLatin_CheckedChanged);
            // 
            // radioButtonAscii
            // 
            this.radioButtonAscii.AutoSize = true;
            this.radioButtonAscii.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonAscii.Location = new System.Drawing.Point(223, 30);
            this.radioButtonAscii.Name = "radioButtonAscii";
            this.radioButtonAscii.Size = new System.Drawing.Size(52, 17);
            this.radioButtonAscii.TabIndex = 1;
            this.radioButtonAscii.Text = "ASCII";
            this.radioButtonAscii.UseVisualStyleBackColor = true;
            this.radioButtonAscii.CheckedChanged += new System.EventHandler(this.radioButtonAscii_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.radioButtonReadingLayout);
            this.panel1.Controls.Add(this.radioButtonOriginalLayout);
            this.panel1.Location = new System.Drawing.Point(29, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(433, 49);
            this.panel1.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Output Text Layout:";
            // 
            // radioButtonReadingLayout
            // 
            this.radioButtonReadingLayout.AutoSize = true;
            this.radioButtonReadingLayout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonReadingLayout.Location = new System.Drawing.Point(120, 30);
            this.radioButtonReadingLayout.Name = "radioButtonReadingLayout";
            this.radioButtonReadingLayout.Size = new System.Drawing.Size(65, 17);
            this.radioButtonReadingLayout.TabIndex = 1;
            this.radioButtonReadingLayout.Text = "Reading";
            this.radioButtonReadingLayout.UseVisualStyleBackColor = true;
            // 
            // radioButtonOriginalLayout
            // 
            this.radioButtonOriginalLayout.AutoSize = true;
            this.radioButtonOriginalLayout.Checked = true;
            this.radioButtonOriginalLayout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButtonOriginalLayout.Location = new System.Drawing.Point(40, 30);
            this.radioButtonOriginalLayout.Name = "radioButtonOriginalLayout";
            this.radioButtonOriginalLayout.Size = new System.Drawing.Size(60, 17);
            this.radioButtonOriginalLayout.TabIndex = 1;
            this.radioButtonOriginalLayout.TabStop = true;
            this.radioButtonOriginalLayout.Text = "Original";
            this.radioButtonOriginalLayout.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(26, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Start Page:";
            // 
            // textBoxStartPage
            // 
            this.textBoxStartPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxStartPage.Location = new System.Drawing.Point(103, 32);
            this.textBoxStartPage.Name = "textBoxStartPage";
            this.textBoxStartPage.Size = new System.Drawing.Size(53, 20);
            this.textBoxStartPage.TabIndex = 2;
            this.textBoxStartPage.Text = "1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(198, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "End Page:";
            // 
            // textBoxEndPage
            // 
            this.textBoxEndPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxEndPage.Location = new System.Drawing.Point(276, 32);
            this.textBoxEndPage.Name = "textBoxEndPage";
            this.textBoxEndPage.Size = new System.Drawing.Size(53, 20);
            this.textBoxEndPage.TabIndex = 2;
            this.textBoxEndPage.Text = "0";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.textBoxStartPage);
            this.groupBox2.Controls.Add(this.textBoxEndPage);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(15, 436);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(468, 69);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Page Range to Convert";
            // 
            // btnConvert
            // 
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnConvert.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvert.Location = new System.Drawing.Point(120, 522);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(226, 23);
            this.btnConvert.TabIndex = 5;
            this.btnConvert.Text = "Convert to Text";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(497, 569);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSelectPDF);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxPdfDoc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PDF to Text Converter Demo";
            this.groupBox1.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxPdfDoc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSelectPDF;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButtonLatin;
        private System.Windows.Forms.RadioButton radioButtonOriginalLayout;
        private System.Windows.Forms.RadioButton radioButtonUTF8;
        private System.Windows.Forms.RadioButton radioButtonReadingLayout;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radioButtonAscii;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxStartPage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxEndPage;
        private System.Windows.Forms.CheckBox cbMarkPageBreaks;
        private System.Windows.Forms.CheckBox cbHtmlEnabled;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBoxHtmlCharset;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.TextBox textBoxLicenseKey;
        private System.Windows.Forms.Label label10;
    }
}

