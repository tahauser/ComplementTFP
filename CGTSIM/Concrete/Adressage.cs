using CGTSIM.Abstraite;
using CGTSIM.Entite;
using CGTSIM.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Concrete
{
    public class Adressage:IAdressage
    {
        private RemoteViewAdressage remoteViewAdressage;
        private Dictionary<string, TypeUnite> typeUniteDic;
        private Dictionary<string, CodeLien> dicCodeLien;
        private Dictionary<string, Generique> dicCodeVoieGenerique;
        //private Dictionary<long, AdrIntExt> adresseCiviqueDic;
        //private Dictionary<long, AdrIntExt> adressePostaleDic;

        public Adressage(RemoteViewAdressage _remoteViewAdressage,
            Dictionary<string, CodeLien> _dicCodeLien,
            Dictionary<string, Generique> _dicCodeVoieGenerique)
        {
            remoteViewAdressage = _remoteViewAdressage;
            typeUniteDic = remoteViewAdressage.RetournerTypeUniteDic();
            dicCodeLien = _dicCodeLien;
            dicCodeVoieGenerique = _dicCodeVoieGenerique;
//adresseCiviqueDic = remoteViewAdressage.RetournerRvDicAdresseCivique();
//adressePostaleDic = remoteViewAdressage.RetournerRvDicAdressePostale();
            
        }
        
        public string BuildAdresse(string tcLangue,
                                   string tcSeparateur,
                                   string[] gaAdresse)
        {
            //Construction de l'adresse fractionnée du tableau public "gaAdresse"
            //La langue de concatenation est determinée par tcLangue

            string lcTypeUnite, lcAdresse, dernierCarTypeLien;
            int longTypeLien;
            gaAdresse[0] = (String.IsNullOrWhiteSpace(gaAdresse[0]) ? "" : gaAdresse[0].Trim()); // Civique début
            gaAdresse[1] = (String.IsNullOrWhiteSpace(gaAdresse[1]) ? "" : gaAdresse[1].Trim()); // Civique fin
            gaAdresse[2] = (String.IsNullOrWhiteSpace(gaAdresse[2]) ? "" : gaAdresse[2].Trim()); // Fraction début
            gaAdresse[3] = (String.IsNullOrWhiteSpace(gaAdresse[3]) ? "" : gaAdresse[3].Trim()); // Fraction fin
            gaAdresse[4] = (String.IsNullOrWhiteSpace(gaAdresse[4]) ? "" : gaAdresse[4].Trim()); // Unité début
            gaAdresse[5] = (String.IsNullOrWhiteSpace(gaAdresse[5]) ? "" : gaAdresse[5].Trim()); // unité fin
            gaAdresse[6] = (String.IsNullOrWhiteSpace(gaAdresse[6]) ? "" : gaAdresse[6].Trim()); // Type Unité
            gaAdresse[7] = (String.IsNullOrWhiteSpace(gaAdresse[7]) ? "" : gaAdresse[7].Trim()); // Type voie
            gaAdresse[8] = (String.IsNullOrWhiteSpace(gaAdresse[8]) ? "" : gaAdresse[8].Trim()); // Type lien
            gaAdresse[9] = (String.IsNullOrWhiteSpace(gaAdresse[9]) ? "" : gaAdresse[9].Trim()); // Nom voie
            gaAdresse[10] = (String.IsNullOrWhiteSpace(gaAdresse[10]) ? "" : gaAdresse[10].Trim()); //Municipalité
            gaAdresse[11] = (String.IsNullOrWhiteSpace(gaAdresse[11]) ? "" : gaAdresse[11].Trim()); // Code postal
            gaAdresse[12] = (String.IsNullOrWhiteSpace(gaAdresse[12]) ? "" : gaAdresse[12].Trim()); // Pays

            if (gaAdresse[11].Length == 6) gaAdresse[11] = gaAdresse[11].Insert(3, " ");
            lcTypeUnite = gaAdresse[6];
            TypeUnite tu = new TypeUnite();
            if (!typeUniteDic.TryGetValue(lcTypeUnite, out tu))
            {
                lcTypeUnite = "01";
                tu = typeUniteDic[lcTypeUnite];
            }

            longTypeLien = gaAdresse[8].Length;
            if (longTypeLien > 0) dernierCarTypeLien = gaAdresse[8].Substring(longTypeLien - 1, 1);
            else dernierCarTypeLien = "";

            lcAdresse = gaAdresse[0] + gaAdresse[2];
            lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[1] + gaAdresse[3]) ? "" : "-" + gaAdresse[1] + gaAdresse[3]);
            lcAdresse = lcAdresse + (string.IsNullOrEmpty(lcAdresse) ? "" : " ");

            string nomVoie = gaAdresse[9];

            if (String.Compare(tcLangue, "F") == 0)
            {
                if (!nomVoie[0].ToString().IsDigitOnly())
                {
                    lcAdresse = lcAdresse + (string.IsNullOrEmpty(gaAdresse[7]) ? "" : gaAdresse[7] + " ");
                    lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[8]) ? "" : gaAdresse[8] + (String.Compare(dernierCarTypeLien, "'") == 0 ? "" : " ")) + gaAdresse[9];
                }
                else
                {
                    lcAdresse = lcAdresse + (string.IsNullOrEmpty(gaAdresse[9]) ? " " : gaAdresse[9] + " ");
                    lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[7]) ? "" : gaAdresse[7]  + " ") ;

                }
            }
            else
            {
                lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[8]) ? "" : gaAdresse[8] + ((String.Compare(dernierCarTypeLien, "'") == 0) ? "" : " "));
                lcAdresse = lcAdresse + gaAdresse[9] + (string.IsNullOrEmpty(gaAdresse[7]) ? "" : gaAdresse[7] + " ");
            }

            lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[4]) ? "" : " " + ((String.Compare(tcLangue, "F") == 0) ? tu.CF_Descr_Abreg.Trim() : tu.US_Descr_Abreg.Trim())) + " " + gaAdresse[4];
            lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[5]) ? "" : "-" + gaAdresse[5]);

            lcAdresse = lcAdresse.Trim() + (string.IsNullOrEmpty(tcSeparateur) ? " " : tcSeparateur) + gaAdresse[10] + (String.IsNullOrEmpty(gaAdresse[11]) ? "" : " " + gaAdresse[11]);
            lcAdresse = lcAdresse + (string.IsNullOrEmpty(gaAdresse[12]) ? "" : " " + gaAdresse[12]);
            return lcAdresse.Trim();

        }

        public string AdressePostale(string tcDossier,
                                     string tcSeparateur)
        {   // retourne l'adresse civique du dossier tcDossier
            String[] gaAdresse = new String[13];
            string lcLangue, lcAdresse = "", lcDossier;
            lcDossier = tcDossier;//tcDossier correspond au No_dossier
            AdrIntExt adr;
            if (remoteViewAdressage.RetournerRvDicAdressePostale().TryGetValue(Int64.Parse(lcDossier), out adr))
            {


                gaAdresse[0] = adr.NO_CIV.ToString();
                gaAdresse[1] = ""; // civique Fin
                gaAdresse[2] = adr.FRAC;
                gaAdresse[3] = ""; // FRAC_FIN;
                gaAdresse[4] = adr.NO_UNIT;
                gaAdresse[5] = "";//NO_UNIT_FIN;
                gaAdresse[6] = adr.CODE_TYPE_UNIT;
                gaAdresse[11] = adr.CODE_POST;

                if (adr.CODE_VOIE == 0)
                {
                    lcLangue = (String.Compare(adr.lang_corr_ie, "0") == 0 ? "F" : "A");
                    gaAdresse[7] = adr.code_type_voie_ie;
                    gaAdresse[8] = adr.code_type_lien_ie;
                    gaAdresse[9] = adr.nom_voie_ie;
                    gaAdresse[10] = adr.nom_mun_ie;
                    gaAdresse[12] = adr.pays_ie;//Pays
                }
                else
                {
                    lcLangue = (String.Compare(adr.lang_corr_cv, "0") == 0 ? "F" : "A");
                    gaAdresse[7] = adr.code_type_voie_cv;
                    gaAdresse[8] = adr.code_type_lien_cv;
                    gaAdresse[9] = adr.nom_voie_cv;
                    gaAdresse[10] = adr.nom_mun_cv;
                    gaAdresse[12] = "";//Pays
                }

                lcAdresse = BuildAdresse(lcLangue, tcSeparateur, gaAdresse);
            }



            return lcAdresse;
        }

        public string AdresseCivique(string tcDossier,
                                     string tcSeparateur)
        {
            // Retourne l'adresse postale du proprio principal du dossier
            String[] gaAdresse = new String[13];
            string lcLangue, lcAdresse = "", lcDossier;
            lcDossier = tcDossier;
            AdrIntExt adr = new AdrIntExt();
            if (remoteViewAdressage.RetournerRvDicAdresseCivique().TryGetValue(Int64.Parse(lcDossier), out adr))
            {
                lcLangue = (String.Compare(adr.LANG_CORR, "0") == 0 ? "F" : "A");

                gaAdresse[0] = adr.NO_CIV.ToString();
                gaAdresse[1] = adr.NO_CIV_FIN.ToString();
                gaAdresse[2] = adr.FRAC;
                gaAdresse[3] = adr.FRAC_FIN;
                gaAdresse[4] = adr.NO_UNIT;
                gaAdresse[5] = adr.NO_UNIT_FIN;
                gaAdresse[6] = adr.CODE_TYPE_UNIT;
                gaAdresse[7] = adr.CODE_TYPE_VOIE;
                gaAdresse[8] = adr.CODE_TYPE_LIEN;
                gaAdresse[9] = adr.NOM_VOIE_PUBL;
                gaAdresse[10] = adr.NOM_MUN;
                gaAdresse[11] = "";//Code postal
                gaAdresse[12] = "";//Pays

                lcAdresse = BuildAdresse(lcLangue, tcSeparateur, gaAdresse);
            }

            return lcAdresse;

        }

        public string Decoder_TypeLien(string codeLien)
        {
            // U --> SUR L' 
            //string typeLien ="";
            string typeLien = codeLien;
            CodeLien cl = dicCodeLien.Values.Where(x => x.MamRot.Trim().ToUpper() == codeLien).FirstOrDefault();
            if (cl != null) typeLien = cl.Nom.Trim().ToUpper();

            return typeLien.Trim();
        }
        public string Decoder_TypeVoie(string codeVoie)
        {
            //BO --> BOULEVARD 
            //string typeVoie = "";
            string typeVoie = codeVoie;
            Generique ctv = dicCodeVoieGenerique.Values.Where(x => x.MamRot.Trim().ToUpper() == codeVoie.Trim().ToUpper()).FirstOrDefault();
            if (ctv != null) typeVoie = (!string.IsNullOrEmpty(ctv.Abreviation) ? ctv.Abreviation.Trim() : ctv.Nom.Trim());
            return typeVoie.Trim();
        }
    }
}
