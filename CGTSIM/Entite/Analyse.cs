using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class Analyse
    {
        public int Id_Lot { get; set; }
        public DateTime Avis_Debut { get; set; }
        public DateTime Avis_Fin { get; set; }
        public DateTime Note { get; set; }
        public string Statut { get; set; }
    }
}
