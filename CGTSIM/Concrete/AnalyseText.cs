using CGTSIM.Abstraite;
using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CGTSIM.Concrete
{
    public class AnalyseText : IAnalyseText
    {
        //private string previous = "";
        public Dictionary<Int64, IndexCertificatPresidentPdf> RetournerIndexPdfCertificatPresident(string[] _extractedText)
        {
            int debut, compteur, nombreDePage;  // position, fin, longueur;
            string noParent;    //previousParent;
            //decimal total;
            //int toto = 0;
            IndexCertificatPresidentPdf releve = null;
            //IndexCertificatPresidentPdf releveComplet = null;
            Dictionary<Int64, IndexCertificatPresidentPdf> listReleve = new Dictionary<Int64, IndexCertificatPresidentPdf>();
            compteur = 0;
            nombreDePage = 0;
            HashSet<string> ensembleNoParent = new HashSet<string>();
            foreach (string line in _extractedText.ToList())
            {

                if (line.Trim().StartsWith("Parent:"))
                {
                    compteur++;
                    debut = compteur;
                    noParent = line.Substring(line.IndexOf(":") + 1).Trim();
                    if (noParent == "5003013347" || noParent == "5004023432" || noParent == "5004044635")
                    {
                        //toto = 0;
                    }
                    if(!ensembleNoParent.Contains(noParent))
                    {
                        nombreDePage=1;
                        releve = new IndexCertificatPresidentPdf()
                        {
                            No_DossierParent = noParent,//Int32.Parse(previous.Trim()),
                            PageDeb = compteur,
                            PageFin = compteur + nombreDePage - 1
                        };
                        listReleve.Add((Int64.Parse(releve.No_DossierParent)), releve);
                    }
                    else
                    {
                        nombreDePage++;
                        listReleve[Int64.Parse(noParent)].PageFin = compteur;
                    }

                    //previousParent = noParent;

                    //    nombreDePage = Int16.Parse(line.Trim().Substring(debut, longueur));
                    ensembleNoParent.Add(noParent);
                }
 
            }

            return listReleve;
        }

        public List<int> RetournerListeExclusion(string fileName)
        {
            HashSet<string> lignes = new HashSet<string>(File.ReadAllLines(fileName));
            HashSet<int> lignesNettoyes = new HashSet<int>();
            foreach (string ligne in lignes)
            {
                lignesNettoyes.Add(Int32.Parse(Regex.Replace(ligne, "[^0-9]", "")));
            }
            return lignesNettoyes.ToList();
        }
    }
}
