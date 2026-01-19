using CGTSIM.Abstraite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Concrete
{
    public class TransformPdfToText : ITransformPdfToText
    {
        private string[] extractedText;

        public string[] TransformerPdfToText(string pdfFileSource)
        {

            //WaitWindow.Set("Conversion du fichier global des etats de comptes en texte ", WaitWindow.Action.NoWaitStayUp);
            string externalPathApp = System.IO.Path.GetFullPath(CGTSIM.Properties.Settings.Default.ExternalApp);
            string ciblePathFile = externalPathApp + "\\" + "FACTURES_Extracted.TXT";
            // On instancie la classe
            Process extProg = new Process();

            // Pour un traitement plus rapide, on utilise "Zilla PDF to TXT Converter" plutôt que "Acrobat"
            extProg.StartInfo.FileName = "PdfToText.exe";
            extProg.StartInfo.WorkingDirectory = externalPathApp;
            extProg.StartInfo.UseShellExecute = true;
            extProg.StartInfo.WindowStyle = ProcessWindowStyle.Minimized;

            // On ajoute des guillemets au cas ou il y aurait des espaces dans le nom du fichier
            extProg.StartInfo.Arguments = string.Format("\"{0}\" \"{1}\"", pdfFileSource, ciblePathFile);
            extProg.Start();
            extProg.WaitForExit();

            // On libère les ressources
            extProg.Dispose();
            //WaitWindow.Clear();
            return extractedText = (File.ReadAllLines(ciblePathFile, Encoding.Default)).Where(arg => !string.IsNullOrWhiteSpace(arg)).ToArray();


        }
    }
}
