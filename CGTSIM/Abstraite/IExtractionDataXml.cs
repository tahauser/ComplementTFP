using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CGTSIM.Abstraite
{
    public interface IExtractionDataXml
    {
        List<SommaireRole> RemplirDataXml(XDocument doc, string villeTrouve);
        IEnumerable<XElement> RetournerListeRole(XDocument doc);
        IEnumerable<XElement> ExtraireBlocParNomPourUnRole(XElement role, XName nomElement);
    }
}
