using CGTSIM.Abstraite;
using CGTSIM.Entite;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Concrete
{
    public class ExtractionSource : IExtractionSource
    {
        public string ExtractPagesCertificatDuPresidentParNoParent(IndexCertificatPresidentPdf _indexCertifPresident, PdfDocument _globalDoc, string extractionPath)
        {
            StringBuilder nomCompletFichierPdf = new StringBuilder("CP").Append("_")
                                                                                                   .Append("_")
                                                                                                   .Append(_indexCertifPresident.No_DossierParent)
                                                                                                   .Append(".pdf");

            string tempDir = System.IO.Path.GetTempPath();

            string fileSurDisque = Path.Combine(extractionPath, nomCompletFichierPdf.ToString());

            int extractDe = _indexCertifPresident.PageDeb;
            int extractA = _indexCertifPresident.PageFin;
            int nbPage = extractA - extractDe + 1;
            //Créer un nouvel etat de compte pour ce notaire
            PdfDocument newEtatDeComptePdf = new PdfDocument();

            //Extraire les pages une par une et copier chacune dans un fichier
            for (int i = extractDe - 1; i < extractA; i++)
            {
                PdfPage page1 = _globalDoc.Pages[i];
                //ajouter la page au document créee
                newEtatDeComptePdf.AddPage(page1);
            }
            newEtatDeComptePdf.Save(fileSurDisque);
            return fileSurDisque;
        }
    }
}
