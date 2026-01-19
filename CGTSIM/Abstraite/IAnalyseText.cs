using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface IAnalyseText
    {
        Dictionary<Int64, IndexCertificatPresidentPdf> RetournerIndexPdfCertificatPresident(string[] _extractedText);
        List<int> RetournerListeExclusion(string fileName);
    }
}
