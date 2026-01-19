using CGTSIM.Entite;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface IExtractionSource
    {
        string ExtractPagesCertificatDuPresidentParNoParent(IndexCertificatPresidentPdf _notaire, PdfDocument _globalDoc, string extractionPath);

    }
}
