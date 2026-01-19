using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class Dossier
    {
        public int Id_Lot { get; set; }
        public string No_Dossier { get; set; }
        public decimal No_Unite { get; set; }
        public decimal No_IntExt { get; set; }
        public string Courriel { get; set; }
        public decimal No_Etape { get; set; }
        public string Proprio { get; set; }
        public string Coproprio { get; set; }
        public string Genre { get; set; }
        public string Libelle { get; set; }
        public string Adr_Civique { get; set; }
        public string Adr_Postale { get; set; }
        public string Cadastre { get; set; }
        public string Mun_Proprio { get; set; }
        public string Mun_Libelle { get; set; }
        public string Mun_Adresse { get; set; }
        public DateTime Mun_DatePr { get; set; }
        public decimal Post_Date { get; set; }
        public decimal Avis_Rappel { get; set; }
        public DateTime Date_Effec { get; set; }
        public decimal Solde_Cap { get; set; }
        public decimal Sonlde_Inte { get; set; }
        public decimal Solde_Frai { get; set; }
        public decimal Total_Capi { get; set; }
        public decimal Dernier_En { get; set; }
        public decimal Total_Enc { get; set; }
        public decimal Date_Enc { get; set; }
        public bool Huissier_E { get; set; }
        public decimal Mandat_Enc { get; set; }
        public string Desc_Mandat { get; set; }
        public int Nbr_Dossier { get; set; }
        public bool Article208 { get; set; }
        public bool New_Proprio { get; set; }
        public int Multi_Prop { get; set; }
        public int Autre_Doss { get; set; }
        public bool Keep { get; set; }
        public int _NullFlags { get; set; }



    }
}
