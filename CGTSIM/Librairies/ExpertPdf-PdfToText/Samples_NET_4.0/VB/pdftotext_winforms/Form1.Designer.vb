<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnConvert = New System.Windows.Forms.Button()
        Me.textBoxStartPage = New System.Windows.Forms.TextBox()
        Me.textBoxEndPage = New System.Windows.Forms.TextBox()
        Me.label5 = New System.Windows.Forms.Label()
        Me.label4 = New System.Windows.Forms.Label()
        Me.label2 = New System.Windows.Forms.Label()
        Me.radioButtonReadingLayout = New System.Windows.Forms.RadioButton()
        Me.radioButtonOriginalLayout = New System.Windows.Forms.RadioButton()
        Me.panel1 = New System.Windows.Forms.Panel()
        Me.label3 = New System.Windows.Forms.Label()
        Me.radioButtonUTF8 = New System.Windows.Forms.RadioButton()
        Me.radioButtonLatin = New System.Windows.Forms.RadioButton()
        Me.radioButtonAscii = New System.Windows.Forms.RadioButton()
        Me.panel2 = New System.Windows.Forms.Panel()
        Me.groupBox2 = New System.Windows.Forms.GroupBox()
        Me.label7 = New System.Windows.Forms.Label()
        Me.groupBox1 = New System.Windows.Forms.GroupBox()
        Me.panel6 = New System.Windows.Forms.Panel()
        Me.textBoxLicenseKey = New System.Windows.Forms.TextBox()
        Me.label10 = New System.Windows.Forms.Label()
        Me.panel5 = New System.Windows.Forms.Panel()
        Me.textBoxPassword = New System.Windows.Forms.TextBox()
        Me.label9 = New System.Windows.Forms.Label()
        Me.panel4 = New System.Windows.Forms.Panel()
        Me.label6 = New System.Windows.Forms.Label()
        Me.label8 = New System.Windows.Forms.Label()
        Me.cbHtmlEnabled = New System.Windows.Forms.CheckBox()
        Me.textBoxHtmlCharset = New System.Windows.Forms.TextBox()
        Me.panel3 = New System.Windows.Forms.Panel()
        Me.cbMarkPageBreaks = New System.Windows.Forms.CheckBox()
        Me.btnSelectPDF = New System.Windows.Forms.Button()
        Me.label1 = New System.Windows.Forms.Label()
        Me.textBoxPdfDoc = New System.Windows.Forms.TextBox()
        Me.panel1.SuspendLayout()
        Me.panel2.SuspendLayout()
        Me.groupBox2.SuspendLayout()
        Me.groupBox1.SuspendLayout()
        Me.panel6.SuspendLayout()
        Me.panel5.SuspendLayout()
        Me.panel4.SuspendLayout()
        Me.panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnConvert
        '
        Me.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.btnConvert.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConvert.Location = New System.Drawing.Point(123, 532)
        Me.btnConvert.Name = "btnConvert"
        Me.btnConvert.Size = New System.Drawing.Size(226, 23)
        Me.btnConvert.TabIndex = 11
        Me.btnConvert.Text = "Convert to Text"
        Me.btnConvert.UseVisualStyleBackColor = True
        '
        'textBoxStartPage
        '
        Me.textBoxStartPage.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.textBoxStartPage.Location = New System.Drawing.Point(103, 32)
        Me.textBoxStartPage.Name = "textBoxStartPage"
        Me.textBoxStartPage.Size = New System.Drawing.Size(53, 20)
        Me.textBoxStartPage.TabIndex = 2
        Me.textBoxStartPage.Text = "1"
        '
        'textBoxEndPage
        '
        Me.textBoxEndPage.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.textBoxEndPage.Location = New System.Drawing.Point(276, 32)
        Me.textBoxEndPage.Name = "textBoxEndPage"
        Me.textBoxEndPage.Size = New System.Drawing.Size(53, 20)
        Me.textBoxEndPage.TabIndex = 2
        Me.textBoxEndPage.Text = "0"
        '
        'label5
        '
        Me.label5.AutoSize = True
        Me.label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label5.Location = New System.Drawing.Point(198, 35)
        Me.label5.Name = "label5"
        Me.label5.Size = New System.Drawing.Size(57, 13)
        Me.label5.TabIndex = 0
        Me.label5.Text = "End Page:"
        '
        'label4
        '
        Me.label4.AutoSize = True
        Me.label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label4.Location = New System.Drawing.Point(26, 32)
        Me.label4.Name = "label4"
        Me.label4.Size = New System.Drawing.Size(60, 13)
        Me.label4.TabIndex = 0
        Me.label4.Text = "Start Page:"
        '
        'label2
        '
        Me.label2.AutoSize = True
        Me.label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label2.Location = New System.Drawing.Point(3, 9)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(101, 13)
        Me.label2.TabIndex = 0
        Me.label2.Text = "Output Text Layout:"
        '
        'radioButtonReadingLayout
        '
        Me.radioButtonReadingLayout.AutoSize = True
        Me.radioButtonReadingLayout.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonReadingLayout.Location = New System.Drawing.Point(120, 30)
        Me.radioButtonReadingLayout.Name = "radioButtonReadingLayout"
        Me.radioButtonReadingLayout.Size = New System.Drawing.Size(65, 17)
        Me.radioButtonReadingLayout.TabIndex = 1
        Me.radioButtonReadingLayout.Text = "Reading"
        Me.radioButtonReadingLayout.UseVisualStyleBackColor = True
        '
        'radioButtonOriginalLayout
        '
        Me.radioButtonOriginalLayout.AutoSize = True
        Me.radioButtonOriginalLayout.Checked = True
        Me.radioButtonOriginalLayout.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonOriginalLayout.Location = New System.Drawing.Point(40, 30)
        Me.radioButtonOriginalLayout.Name = "radioButtonOriginalLayout"
        Me.radioButtonOriginalLayout.Size = New System.Drawing.Size(60, 17)
        Me.radioButtonOriginalLayout.TabIndex = 1
        Me.radioButtonOriginalLayout.TabStop = True
        Me.radioButtonOriginalLayout.Text = "Original"
        Me.radioButtonOriginalLayout.UseVisualStyleBackColor = True
        '
        'panel1
        '
        Me.panel1.Controls.Add(Me.label2)
        Me.panel1.Controls.Add(Me.radioButtonReadingLayout)
        Me.panel1.Controls.Add(Me.radioButtonOriginalLayout)
        Me.panel1.Location = New System.Drawing.Point(29, 19)
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New System.Drawing.Size(433, 49)
        Me.panel1.TabIndex = 4
        '
        'label3
        '
        Me.label3.AutoSize = True
        Me.label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label3.Location = New System.Drawing.Point(3, 9)
        Me.label3.Name = "label3"
        Me.label3.Size = New System.Drawing.Size(114, 13)
        Me.label3.TabIndex = 0
        Me.label3.Text = "Output Text Encoding:"
        '
        'radioButtonUTF8
        '
        Me.radioButtonUTF8.AutoSize = True
        Me.radioButtonUTF8.Checked = True
        Me.radioButtonUTF8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonUTF8.Location = New System.Drawing.Point(40, 30)
        Me.radioButtonUTF8.Name = "radioButtonUTF8"
        Me.radioButtonUTF8.Size = New System.Drawing.Size(55, 17)
        Me.radioButtonUTF8.TabIndex = 1
        Me.radioButtonUTF8.TabStop = True
        Me.radioButtonUTF8.Text = "UTF-8"
        Me.radioButtonUTF8.UseVisualStyleBackColor = True
        '
        'radioButtonLatin
        '
        Me.radioButtonLatin.AutoSize = True
        Me.radioButtonLatin.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonLatin.Location = New System.Drawing.Point(120, 30)
        Me.radioButtonLatin.Name = "radioButtonLatin"
        Me.radioButtonLatin.Size = New System.Drawing.Size(79, 17)
        Me.radioButtonLatin.TabIndex = 1
        Me.radioButtonLatin.Text = "ISO-8859-1"
        Me.radioButtonLatin.UseVisualStyleBackColor = True
        '
        'radioButtonAscii
        '
        Me.radioButtonAscii.AutoSize = True
        Me.radioButtonAscii.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radioButtonAscii.Location = New System.Drawing.Point(223, 30)
        Me.radioButtonAscii.Name = "radioButtonAscii"
        Me.radioButtonAscii.Size = New System.Drawing.Size(52, 17)
        Me.radioButtonAscii.TabIndex = 1
        Me.radioButtonAscii.Text = "ASCII"
        Me.radioButtonAscii.UseVisualStyleBackColor = True
        '
        'panel2
        '
        Me.panel2.Controls.Add(Me.label3)
        Me.panel2.Controls.Add(Me.radioButtonUTF8)
        Me.panel2.Controls.Add(Me.radioButtonLatin)
        Me.panel2.Controls.Add(Me.radioButtonAscii)
        Me.panel2.Location = New System.Drawing.Point(29, 72)
        Me.panel2.Name = "panel2"
        Me.panel2.Size = New System.Drawing.Size(433, 48)
        Me.panel2.TabIndex = 5
        '
        'groupBox2
        '
        Me.groupBox2.Controls.Add(Me.textBoxStartPage)
        Me.groupBox2.Controls.Add(Me.textBoxEndPage)
        Me.groupBox2.Controls.Add(Me.label5)
        Me.groupBox2.Controls.Add(Me.label4)
        Me.groupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupBox2.Location = New System.Drawing.Point(18, 446)
        Me.groupBox2.Name = "groupBox2"
        Me.groupBox2.Size = New System.Drawing.Size(468, 69)
        Me.groupBox2.TabIndex = 10
        Me.groupBox2.TabStop = False
        Me.groupBox2.Text = "Page Range to Convert"
        '
        'label7
        '
        Me.label7.AutoSize = True
        Me.label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label7.Location = New System.Drawing.Point(3, 9)
        Me.label7.Name = "label7"
        Me.label7.Size = New System.Drawing.Size(71, 13)
        Me.label7.TabIndex = 0
        Me.label7.Text = "Page Breaks:"
        '
        'groupBox1
        '
        Me.groupBox1.Controls.Add(Me.panel6)
        Me.groupBox1.Controls.Add(Me.panel5)
        Me.groupBox1.Controls.Add(Me.panel4)
        Me.groupBox1.Controls.Add(Me.panel3)
        Me.groupBox1.Controls.Add(Me.panel2)
        Me.groupBox1.Controls.Add(Me.panel1)
        Me.groupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupBox1.Location = New System.Drawing.Point(18, 73)
        Me.groupBox1.Name = "groupBox1"
        Me.groupBox1.Size = New System.Drawing.Size(468, 367)
        Me.groupBox1.TabIndex = 9
        Me.groupBox1.TabStop = False
        Me.groupBox1.Text = "Converter Options"
        '
        'panel6
        '
        Me.panel6.Controls.Add(Me.textBoxLicenseKey)
        Me.panel6.Controls.Add(Me.label10)
        Me.panel6.Location = New System.Drawing.Point(29, 298)
        Me.panel6.Name = "panel6"
        Me.panel6.Size = New System.Drawing.Size(433, 58)
        Me.panel6.TabIndex = 8
        '
        'textBoxLicenseKey
        '
        Me.textBoxLicenseKey.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.textBoxLicenseKey.Location = New System.Drawing.Point(42, 30)
        Me.textBoxLicenseKey.Name = "textBoxLicenseKey"
        Me.textBoxLicenseKey.Size = New System.Drawing.Size(258, 20)
        Me.textBoxLicenseKey.TabIndex = 1
        Me.textBoxLicenseKey.Text = "Demo"
        '
        'label10
        '
        Me.label10.AutoSize = True
        Me.label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label10.Location = New System.Drawing.Point(5, 9)
        Me.label10.Name = "label10"
        Me.label10.Size = New System.Drawing.Size(129, 13)
        Me.label10.TabIndex = 0
        Me.label10.Text = "Enter License Key String: "
        '
        'panel5
        '
        Me.panel5.Controls.Add(Me.textBoxPassword)
        Me.panel5.Controls.Add(Me.label9)
        Me.panel5.Location = New System.Drawing.Point(29, 234)
        Me.panel5.Name = "panel5"
        Me.panel5.Size = New System.Drawing.Size(433, 58)
        Me.panel5.TabIndex = 8
        '
        'textBoxPassword
        '
        Me.textBoxPassword.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.textBoxPassword.Location = New System.Drawing.Point(42, 30)
        Me.textBoxPassword.Name = "textBoxPassword"
        Me.textBoxPassword.Size = New System.Drawing.Size(258, 20)
        Me.textBoxPassword.TabIndex = 1
        '
        'label9
        '
        Me.label9.AutoSize = True
        Me.label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label9.Location = New System.Drawing.Point(5, 9)
        Me.label9.Name = "label9"
        Me.label9.Size = New System.Drawing.Size(102, 13)
        Me.label9.TabIndex = 0
        Me.label9.Text = "Password (optional):"
        '
        'panel4
        '
        Me.panel4.Controls.Add(Me.label6)
        Me.panel4.Controls.Add(Me.label8)
        Me.panel4.Controls.Add(Me.cbHtmlEnabled)
        Me.panel4.Controls.Add(Me.textBoxHtmlCharset)
        Me.panel4.Location = New System.Drawing.Point(31, 179)
        Me.panel4.Name = "panel4"
        Me.panel4.Size = New System.Drawing.Size(431, 49)
        Me.panel4.TabIndex = 7
        '
        'label6
        '
        Me.label6.AutoSize = True
        Me.label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label6.Location = New System.Drawing.Point(3, 9)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(114, 13)
        Me.label6.TabIndex = 0
        Me.label6.Text = "HTML Output Options:"
        '
        'label8
        '
        Me.label8.AutoSize = True
        Me.label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label8.Location = New System.Drawing.Point(145, 30)
        Me.label8.Name = "label8"
        Me.label8.Size = New System.Drawing.Size(79, 13)
        Me.label8.TabIndex = 0
        Me.label8.Text = "HTML Charset:"
        '
        'cbHtmlEnabled
        '
        Me.cbHtmlEnabled.AutoSize = True
        Me.cbHtmlEnabled.Checked = True
        Me.cbHtmlEnabled.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cbHtmlEnabled.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbHtmlEnabled.Location = New System.Drawing.Point(40, 30)
        Me.cbHtmlEnabled.Name = "cbHtmlEnabled"
        Me.cbHtmlEnabled.Size = New System.Drawing.Size(65, 17)
        Me.cbHtmlEnabled.TabIndex = 2
        Me.cbHtmlEnabled.Text = "Enabled"
        Me.cbHtmlEnabled.UseVisualStyleBackColor = True
        '
        'textBoxHtmlCharset
        '
        Me.textBoxHtmlCharset.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.textBoxHtmlCharset.Location = New System.Drawing.Point(230, 27)
        Me.textBoxHtmlCharset.Name = "textBoxHtmlCharset"
        Me.textBoxHtmlCharset.Size = New System.Drawing.Size(68, 20)
        Me.textBoxHtmlCharset.TabIndex = 3
        Me.textBoxHtmlCharset.Text = "utf-8"
        '
        'panel3
        '
        Me.panel3.Controls.Add(Me.label7)
        Me.panel3.Controls.Add(Me.cbMarkPageBreaks)
        Me.panel3.Location = New System.Drawing.Point(31, 126)
        Me.panel3.Name = "panel3"
        Me.panel3.Size = New System.Drawing.Size(431, 50)
        Me.panel3.TabIndex = 6
        '
        'cbMarkPageBreaks
        '
        Me.cbMarkPageBreaks.AutoSize = True
        Me.cbMarkPageBreaks.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbMarkPageBreaks.Location = New System.Drawing.Point(40, 30)
        Me.cbMarkPageBreaks.Name = "cbMarkPageBreaks"
        Me.cbMarkPageBreaks.Size = New System.Drawing.Size(114, 17)
        Me.cbMarkPageBreaks.TabIndex = 2
        Me.cbMarkPageBreaks.Text = "Mark Page Breaks"
        Me.cbMarkPageBreaks.UseVisualStyleBackColor = True
        '
        'btnSelectPDF
        '
        Me.btnSelectPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSelectPDF.Location = New System.Drawing.Point(411, 33)
        Me.btnSelectPDF.Name = "btnSelectPDF"
        Me.btnSelectPDF.Size = New System.Drawing.Size(75, 23)
        Me.btnSelectPDF.TabIndex = 8
        Me.btnSelectPDF.Text = "Browse"
        Me.btnSelectPDF.UseVisualStyleBackColor = True
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Location = New System.Drawing.Point(15, 19)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(132, 13)
        Me.label1.TabIndex = 7
        Me.label1.Text = "PDF document to convert:"
        '
        'textBoxPdfDoc
        '
        Me.textBoxPdfDoc.Location = New System.Drawing.Point(18, 35)
        Me.textBoxPdfDoc.Name = "textBoxPdfDoc"
        Me.textBoxPdfDoc.Size = New System.Drawing.Size(387, 20)
        Me.textBoxPdfDoc.TabIndex = 6
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(500, 576)
        Me.Controls.Add(Me.btnConvert)
        Me.Controls.Add(Me.groupBox2)
        Me.Controls.Add(Me.groupBox1)
        Me.Controls.Add(Me.btnSelectPDF)
        Me.Controls.Add(Me.label1)
        Me.Controls.Add(Me.textBoxPdfDoc)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PDF to Text Converter Demo"
        Me.panel1.ResumeLayout(False)
        Me.panel1.PerformLayout()
        Me.panel2.ResumeLayout(False)
        Me.panel2.PerformLayout()
        Me.groupBox2.ResumeLayout(False)
        Me.groupBox2.PerformLayout()
        Me.groupBox1.ResumeLayout(False)
        Me.panel6.ResumeLayout(False)
        Me.panel6.PerformLayout()
        Me.panel5.ResumeLayout(False)
        Me.panel5.PerformLayout()
        Me.panel4.ResumeLayout(False)
        Me.panel4.PerformLayout()
        Me.panel3.ResumeLayout(False)
        Me.panel3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Private WithEvents btnConvert As System.Windows.Forms.Button
    Private WithEvents textBoxStartPage As System.Windows.Forms.TextBox
    Private WithEvents textBoxEndPage As System.Windows.Forms.TextBox
    Private WithEvents label5 As System.Windows.Forms.Label
    Private WithEvents label4 As System.Windows.Forms.Label
    Private WithEvents label2 As System.Windows.Forms.Label
    Private WithEvents radioButtonReadingLayout As System.Windows.Forms.RadioButton
    Private WithEvents radioButtonOriginalLayout As System.Windows.Forms.RadioButton
    Private WithEvents panel1 As System.Windows.Forms.Panel
    Private WithEvents label3 As System.Windows.Forms.Label
    Private WithEvents radioButtonUTF8 As System.Windows.Forms.RadioButton
    Private WithEvents radioButtonLatin As System.Windows.Forms.RadioButton
    Private WithEvents radioButtonAscii As System.Windows.Forms.RadioButton
    Private WithEvents panel2 As System.Windows.Forms.Panel
    Private WithEvents groupBox2 As System.Windows.Forms.GroupBox
    Private WithEvents label7 As System.Windows.Forms.Label
    Private WithEvents groupBox1 As System.Windows.Forms.GroupBox
    Private WithEvents panel6 As System.Windows.Forms.Panel
    Private WithEvents textBoxLicenseKey As System.Windows.Forms.TextBox
    Private WithEvents label10 As System.Windows.Forms.Label
    Private WithEvents panel5 As System.Windows.Forms.Panel
    Private WithEvents textBoxPassword As System.Windows.Forms.TextBox
    Private WithEvents label9 As System.Windows.Forms.Label
    Private WithEvents panel4 As System.Windows.Forms.Panel
    Private WithEvents label6 As System.Windows.Forms.Label
    Private WithEvents label8 As System.Windows.Forms.Label
    Private WithEvents cbHtmlEnabled As System.Windows.Forms.CheckBox
    Private WithEvents textBoxHtmlCharset As System.Windows.Forms.TextBox
    Private WithEvents panel3 As System.Windows.Forms.Panel
    Private WithEvents cbMarkPageBreaks As System.Windows.Forms.CheckBox
    Private WithEvents btnSelectPDF As System.Windows.Forms.Button
    Private WithEvents label1 As System.Windows.Forms.Label
    Private WithEvents textBoxPdfDoc As System.Windows.Forms.TextBox

End Class
