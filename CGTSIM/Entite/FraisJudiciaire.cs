using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class FraisJudiciaire
    {
        public string No_Parent { get; set; }
        public string No_Dossier { get; set; }
        public string Proprio { get; set; }
        public decimal Total { get; set; }
        public decimal Frais { get; set; }
        public decimal MtRegroupement { get; set; }
        public decimal MtFraisRegroupement { get; set; }
        public decimal MtIndividuel { get; set; }
        public decimal MtFraisIndividuel { get; set; }
        public bool IsCertificatUnique { get; set; }
        public int NbDossierIndividuel { get; set; }
        public int NbRegroupement { get; set; }
        public int NbDossiersRegroupes { get; set; }
        public int NbDossiersMandat { get; set; }
        public int NbMandat { get; set; }
        public decimal TotFraisRegroupement { get; set; }
        public decimal TotalRegroupement { get; set; }
        
    }
}
