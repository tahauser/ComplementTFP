using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Abstraite
{
    public interface IAdressage
    {
        string BuildAdresse(string tcLangue,string tcSeparateur,string[] gaAdresse);
        string AdressePostale(string tcDossier, string tcSeparateur);
        string AdresseCivique(string tcDossier, string tcSeparateur);
        string Decoder_TypeLien(string codeLien);
        string Decoder_TypeVoie(string codeVoie);

    }
}
