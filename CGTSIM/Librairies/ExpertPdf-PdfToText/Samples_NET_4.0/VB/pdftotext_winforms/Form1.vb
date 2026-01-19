Imports ExpertPdf

Public Class Form1

    Private Sub btnSelectPDF_Click(sender As System.Object, e As System.EventArgs) Handles btnSelectPDF.Click
        Dim openPdfDialog As New OpenFileDialog()
        openPdfDialog.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*"
        openPdfDialog.Multiselect = False

        If openPdfDialog.ShowDialog() = DialogResult.OK Then
            textBoxPdfDoc.Text = openPdfDialog.FileName
        End If

        openPdfDialog.Dispose()
    End Sub

    Private Sub btnConvert_Click(sender As System.Object, e As System.EventArgs) Handles btnConvert.Click

        If textBoxPdfDoc.Text.Trim().Equals([String].Empty) Then
            MessageBox.Show("Please select a PDF file to convert", "Select PDF file", MessageBoxButtons.OK)
            Return
        End If

        ' the pdf file to converter 
        Dim pdfFileName As String = textBoxPdfDoc.Text.Trim()

        ' get PDF pages range to be extracted. 0 for end page number
        ' means to extract all the pages from start page to the end
        ' of the document    
        Dim startPageNumber As Integer = Integer.Parse(textBoxStartPage.Text.Trim())
        Dim endPageNumber As Integer = Integer.Parse(textBoxEndPage.Text.Trim())

        ' the output text layout
        Dim textLayout__1 As TextLayout = If(radioButtonReadingLayout.Checked, TextLayout.ReadingLayout, TextLayout.OriginalLayout)

        ' the html output options
        Dim htmlEnabled As Boolean = cbHtmlEnabled.Checked
        Dim htmlCharset As String = textBoxHtmlCharset.Text.Trim()

        ' the output text encoding
        Dim textEncoding As System.Text.Encoding = System.Text.Encoding.UTF8
        If radioButtonLatin.Checked Then
            textEncoding = System.Text.Encoding.GetEncoding("iso-8859-1")
        ElseIf radioButtonAscii.Checked Then
            textEncoding = System.Text.Encoding.ASCII
        End If

        ' page breaks
        Dim markPageBreaks As Boolean = cbMarkPageBreaks.Checked

        'optional user password to open the PDF document
        Dim password As String = If(textBoxPassword.Text.Trim().Equals([String].Empty), Nothing, textBoxPassword.Text.Trim())

        ' get the license key
        ' in demo mode only the first 2 pages of the PDF document will be converted
        Dim licenseKey As String = If((textBoxLicenseKey.Text.Trim().Equals([String].Empty) OrElse textBoxLicenseKey.Text.Trim().ToLower().Equals("demo")), Nothing, textBoxLicenseKey.Text.Trim())

        Dim outputPath As String = Application.StartupPath
        Dim outputFileName As String = System.IO.Path.Combine(outputPath, System.IO.Path.GetFileNameWithoutExtension(pdfFileName) + (If(htmlEnabled, ".html", ".txt")))

        ' create the converter object and set the user options

        Dim pdfToTextConverter As New PdfToTextConverter()

        If licenseKey IsNot Nothing Then
            pdfToTextConverter.LicenseKey = licenseKey
        End If

        pdfToTextConverter.Layout = textLayout__1
        pdfToTextConverter.StartPageNumber = startPageNumber
        pdfToTextConverter.EndPageNumber = endPageNumber
        If htmlEnabled Then
            pdfToTextConverter.AddHtmlMetaTags = True
            pdfToTextConverter.HtmlCharset = htmlCharset
        End If
        pdfToTextConverter.MarkPageBreaks = markPageBreaks
        If password IsNot Nothing Then
            pdfToTextConverter.UserPassword = password
        End If

        Try
            ' extract text from PDF
            Dim extractedText As String = pdfToTextConverter.ConvertToText(pdfFileName)
            ' write the resulted string into an output file 
            ' in the application directory using the selected encoding
            System.IO.File.WriteAllText(outputFileName, extractedText, textEncoding)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return
        End Try

        Dim dr As DialogResult = MessageBox.Show([String].Format("Open the file in the default external viewer?", outputFileName), "Open Output File", MessageBoxButtons.YesNo)
        If dr = DialogResult.Yes Then
            Try
                System.Diagnostics.Process.Start(outputFileName)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
                Return
            End Try
        End If

    End Sub


    Private Sub autoSetHtmlCharset()
        If radioButtonUTF8.Checked Then
            textBoxHtmlCharset.Text = "utf-8"
        ElseIf radioButtonLatin.Checked Then
            textBoxHtmlCharset.Text = "iso-8859-1"
        ElseIf radioButtonAscii.Checked Then
            textBoxHtmlCharset.Text = "us-ascii"
        End If
    End Sub

    Private Sub radioButtonUTF8_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles radioButtonUTF8.CheckedChanged
        autoSetHtmlCharset()
    End Sub

    Private Sub radioButtonLatin_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles radioButtonLatin.CheckedChanged
        autoSetHtmlCharset()
    End Sub

    Private Sub radioButtonAscii_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles radioButtonAscii.CheckedChanged
        autoSetHtmlCharset()
    End Sub
End Class
