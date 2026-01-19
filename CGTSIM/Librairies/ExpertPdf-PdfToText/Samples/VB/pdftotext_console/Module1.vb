Imports ExpertPdf

Module Module1

    Sub Main(args As String())
        If args.Length = 0 Then
            InvalidArguments()
            Return
        End If

        ' the source PDF document
        Dim srcPdfFile As String = Nothing
        ' set the output text layout
        Dim layout As TextLayout = TextLayout.OriginalLayout
        ' mark page breaks with the PdfToTextConverter.PAGE_BREAK_MARK character
        Dim markPageBreaks As Boolean = False
        ' output the text in a HTML file and 
        ' add meta tags with PDF document description
        Dim addHtmlMetaTags As Boolean = False
        ' the user password to open the PDF document 
        Dim userPassword As String = Nothing

        ' parse arguments
        For argIdx As Integer = 0 To args.Length - 1
            Dim argument As String = args(argIdx)

            ' get the input PDF document
            If argument.StartsWith("/pdf:") Then
                Dim pdfFilePath As String = argument.Substring("/pdf:".Length, argument.Length - "/pdf:".Length)
                pdfFilePath = RemoveQuotes(pdfFilePath).Trim()
                If pdfFilePath IsNot Nothing AndAlso pdfFilePath.Length > 0 Then
                    srcPdfFile = pdfFilePath
                Else
                    Console.WriteLine("Invalid source pdf file name.")
                    InvalidArguments()
                    Return
                End If
            End If

            ' get the PDF document password
            If argument.StartsWith("/userpswd:") Then
                Dim userPasswordStr As String = argument.Substring("/userpswd:".Length, argument.Length - "/userpswd:".Length)


                If userPasswordStr IsNot Nothing Then
                    userPassword = userPasswordStr
                End If
            End If

            ' get the output text layout
            If argument.StartsWith("/layout:") Then
                Dim layoutStr As String = argument.Substring("/layout:".Length, argument.Length - "/layout:".Length)


                If layoutStr.ToLower().Equals("reading") Then
                    layout = TextLayout.ReadingLayout
                ElseIf layoutStr.ToLower().Equals("original") Then
                    layout = TextLayout.OriginalLayout
                Else
                    Console.WriteLine("Invalid layout format.")
                    InvalidArguments()
                    Return
                End If
            End If

            ' check if mark page breaks option
            If argument = "/pagebreaks" Then
                markPageBreaks = True
            End If

            ' check if the output text is in a html format
            If argument = "/html" Then
                addHtmlMetaTags = True
            End If
        Next

        If srcPdfFile Is Nothing Then
            Console.WriteLine("The source pdf file is not specified.")
            InvalidArguments()
            Return
        End If

        ' create pdf to text converter
        Dim pdfToTextConverter As New PdfToTextConverter()
        ' set converter options
        pdfToTextConverter.Layout = layout
        pdfToTextConverter.MarkPageBreaks = markPageBreaks
        pdfToTextConverter.AddHtmlMetaTags = addHtmlMetaTags
        pdfToTextConverter.UserPassword = userPassword

        ' Note: If the license key is not set or a demo license key is set 
        ' only the first page from the document is converted to text.
        ' In order to get a full version for a limited period please set the 
        ' license key received after the product download

        'pdfToTextConverter.LicenseKey = "put your license key here";

        Dim outFileName As String = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(srcPdfFile), System.IO.Path.GetFileNameWithoutExtension(srcPdfFile))

        If addHtmlMetaTags Then
            outFileName += ".html"
        Else
            outFileName += ".txt"
        End If

        Try
            ' extract text from PDF
            Dim extractedText As String = pdfToTextConverter.ConvertToText(srcPdfFile)
            ' write the resulted string into an output file in the working directory using UTF-8 encoding
            System.IO.File.WriteAllText(outFileName, extractedText, System.Text.Encoding.UTF8)
        Catch ex As Exception
            Console.WriteLine(ex.Message)
        End Try
    End Sub

    Public Function RemoveQuotes(quotedString As String) As String
        Dim res As String = quotedString
        If res.StartsWith("""") Then
            res = res.Substring(1, res.Length - 1)
        End If
        If res.EndsWith("""") Then
            res = res.Substring(0, res.Length - 1)
        End If

        Return res
    End Function

    Private Sub InvalidArguments()
        Console.WriteLine("Usage: pdftotextcmd.exe /pdf:source_pdf_file [/layout:reading|original] [/pagebreaks] [/html] [/userpswd:user_password]")
        Console.WriteLine([String].Format("Example: pdftotextcmd.exe /pdf:source_file.pdf"))
    End Sub

End Module
