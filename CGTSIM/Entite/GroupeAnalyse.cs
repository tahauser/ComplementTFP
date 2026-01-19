using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class GroupeAnalyse
    {
        public string No_Parent { get; set; }
        public string No_Dossier { get; set; }
        public string Proprio { get; set; }
        public string Coproprio { get; set; }
        public string Adr_Pos { get; set; }
        public string Libelle { get; set; }
        public decimal Montant { get; set; }
        public decimal Solde { get; set; }
        public int No_Etape { get; set; }
        public bool Exclut { get; set; }

    }
}
