using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class CourrierCertifie
    {
        public string Disposition { get; set; }
        public string Date_Ndoss_Netape { get; set; }
        public string Filler1 { get; set; }
        public string Filler2 { get; set; }
        public string Prenom_Proprio { get; set; }
        public string Nom_Proprio { get; set; }
        public string Filler3 { get; set; }
        public string PrenomNom_Coproprio { get; set; }
        public string AuSoinDe { get; set; }

        public string Adresse { get; set; }
        public string Filler4 { get; set; }
        public string Ville { get; set; }
        public string Province { get; set; }
        public string CodePostal { get; set; }
        public string Pays { get; set; }
        public string Filler5 { get; set; }
        public string Filler6 { get; set; }
        public string Filler7 { get; set; }
        public string Poid { get; set; }

        public override string ToString()
        {
            StringBuilder resultat = new StringBuilder();
            return resultat.Append(Disposition).Append(",").Append(Date_Ndoss_Netape).Append(",").Append(Filler1).Append(",")
                           .Append(Filler2).Append(",").Append(Prenom_Proprio).Append(",").Append(Nom_Proprio).Append(",")
                           .Append(Filler3).Append(",").Append(PrenomNom_Coproprio).Append(",").Append(AuSoinDe).Append(",")
                           .Append(Adresse).Append(",").Append(Filler4).Append(",").Append(Ville).Append(",").Append(Province)
                           .Append(",").Append(CodePostal).Append(",").Append(Pays).Append(",").Append(Filler5).Append(",")
                           .Append(Filler6).Append(",").Append(Filler7).Append(",").Append(Poid).ToString();
        }
    }
}
