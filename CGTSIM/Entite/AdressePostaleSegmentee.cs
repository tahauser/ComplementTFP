using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class AdressePostaleSegmentee
    {
        public string NO_DOSS { get; set; }
        public int? NO_CIV { get; set; }
        public string FRAC { get; set; }
        public string NO_UNIT { get; set; }
        public string CODE_TYPE_UNIT { get; set; }
        public string CODE_POST { get; set; }
        public int? CODE_VOIE { get; set; }
        public string LANG_CORR_IE { get; set; }
        public string CODE_TYPE_VOIE_IE { get; set; }
        public string CODE_TYPE_LIEN_IE { get; set; }
        public string NOM_VOIE_IE { get; set; }
        public string NOM_MUN_IE { get; set; }
        public string PAYS_IE { get; set; }
        public string LANG_CORR_CV { get; set; }
        public string CODE_TYPE_VOIE_CV { get; set; }
        public string CODE_TYPE_LIEN_CV { get; set; }
        public string NOM_VOIE_CV { get; set; }
        public string NOM_MUN_CV { get; set; }

    }
}
