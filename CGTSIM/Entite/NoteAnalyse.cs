using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class NoteAnalyse
    {
        public string No_Dossier { get; set; }
        public int Id_Note { get; set; }
        public string Adr_Civ { get; set; }
        public string Descr_Note { get; set; }
        public DateTime Creat_Date { get; set; }
        public string Creat_User { get; set; }
        public DateTime Modif_Date { get; set; }
        public string Modif_User { get; set; }
        public string Note { get; set; }

    }
}
