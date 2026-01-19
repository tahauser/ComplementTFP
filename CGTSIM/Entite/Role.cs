using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Entite
{
    public class Role
    {
        public string No_Dossier { get; set; }//10
        public string Adresse { get; set; } //60
        public decimal Val_Ter { get; set; } //10
        public decimal Val_Bat { get; set; } //10
        public decimal Val_Imm { get; set; } //10
        
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(No_Dossier).Append(";").Append(Adresse).Append(";")
              .Append(Val_Ter).Append(";").Append(Val_Bat).Append(";").Append(Val_Imm);

            return sb.ToString();
        }
    }
}
