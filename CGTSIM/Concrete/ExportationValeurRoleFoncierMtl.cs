using CGTSIM.Abstraite;
using CGTSIM.Entite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Concrete
{
    public class ExportationValeurRoleFoncierMtl : IExportationValeurRoleFoncierMtl
    {
        //private Dictionary<string, TypeUnite> TypeUniteDic;
        //// On crée la connexion
        //private SqlConnection con = Connection.ConnectApplication.CreateConnection(false);
        
        //public ExportationValeurRoleFoncierMtl()
        //{
        //    TypeUniteDic = GetTypeUniteDic();
        //}

        //private Dictionary<string, TypeUnite> GetTypeUniteDic()
        //{
        //    Dictionary<string, TypeUnite> resultat = new Dictionary<string, TypeUnite>();
        //    // On identifie la procédure stockée
        //    SqlCommand sql = new SqlCommand("rvTypeUnite", con);

        //    // On configure les paramètres de la commande SQL
        //    sql.CommandType = CommandType.StoredProcedure;
        //    sql.CommandTimeout = 1000;

        //    // On identifie le paramètre de retour
        //    SqlParameter par = new SqlParameter();
        //    par.Direction = ParameterDirection.ReturnValue;

        //    // On configure les paramètres de la procédure stockée
            
        //    sql.Parameters.AddWithValue("@LienCourant", Properties.Settings.Default.LienCourant);
        //    sql.Parameters.Add(par);

        //    // On exécute la procédure stockée
        //    sql.Connection.Open();
        //    SqlDataReader reader = sql.ExecuteReader();
           
        //    while (reader.Read())
        //    {
        //        TypeUnite obj = new TypeUnite();
        //        obj.Code = reader["Code"].ToString();
        //        obj.CF_Descr_Abreg = reader["CF_Descr_Abreg"].ToString();
        //        obj.US_Descr_Abreg = (String.IsNullOrWhiteSpace(reader["US_Descr_Abreg"].ToString())?"":reader["US_Descr_Abreg"].ToString());
        //        resultat.Add(obj.Code.Trim(), obj);
        //    }
        //    sql.Connection.Close();
        //    sql.Dispose();

        //    return resultat;
            
            
        //}


        public void WriteListRoleToCsv(List<Role> listDesRoles,string pathDirectory)
        {
            List<string> Lignes = new List<string>();
            //Insertion des entetes
            Lignes.Add("NO_DOSSIER;ADRESSE;VAL_TER;VAL_BAT;VAL_IMM;");
            foreach (Role obj in listDesRoles)
            {
                Lignes.Add(obj.ToString());
            }

            if (Lignes.Count > 1)
            {
                File.WriteAllLines(pathDirectory + "\\" + "ValeurRole.CSV", Lignes,Encoding.ASCII);
            }

        }

        //public string BuildAdresse(string tcLangue,
        //                            string tcSeparateur,
        //                            string[] gaAdresse)
        //{
        //    //Construction de l'adresse fractionnée du tableau public "gaAdresse"
        //    //La langue de concatenation est determinée par tcLangue

        //    string lcTypeUnite, lcAdresse, dernierCarTypeLien;
        //    int longTypeLien;
        //    gaAdresse[0] = (String.IsNullOrWhiteSpace(gaAdresse[0]) ? "" : gaAdresse[0].Trim()); // Civique début
        //    gaAdresse[1] = (String.IsNullOrWhiteSpace(gaAdresse[1]) ? "" : gaAdresse[1].Trim()); // Civique fin
        //    gaAdresse[2] = (String.IsNullOrWhiteSpace(gaAdresse[2]) ? "" : gaAdresse[2].Trim()); // Fraction début
        //    gaAdresse[3] = (String.IsNullOrWhiteSpace(gaAdresse[3]) ? "" : gaAdresse[3].Trim()); // Fraction fin
        //    gaAdresse[4] = (String.IsNullOrWhiteSpace(gaAdresse[4]) ? "" : gaAdresse[4].Trim()); // Unité début
        //    gaAdresse[5] = (String.IsNullOrWhiteSpace(gaAdresse[5]) ? "" : gaAdresse[5].Trim()); // unité fin
        //    gaAdresse[6] = (String.IsNullOrWhiteSpace(gaAdresse[6]) ? "" : gaAdresse[6].Trim()); // Type Unité
        //    gaAdresse[7] = (String.IsNullOrWhiteSpace(gaAdresse[7]) ? "" : gaAdresse[7].Trim()); // Type voie
        //    gaAdresse[8] = (String.IsNullOrWhiteSpace(gaAdresse[8]) ? "" : gaAdresse[8].Trim()); // Type lien
        //    gaAdresse[9] = (String.IsNullOrWhiteSpace(gaAdresse[9]) ? "" : gaAdresse[9].Trim()); // Nom voie
        //    gaAdresse[10] = (String.IsNullOrWhiteSpace(gaAdresse[10]) ? "" : gaAdresse[10].Trim()); //Municipalité
        //    gaAdresse[11] = (String.IsNullOrWhiteSpace(gaAdresse[11]) ? "" : gaAdresse[11].Trim()); // Code postal
        //    gaAdresse[12] = (String.IsNullOrWhiteSpace(gaAdresse[12]) ? "" : gaAdresse[12].Trim()); // Pays

        //    if (gaAdresse[11].Length == 6) gaAdresse[11] = gaAdresse[11].Insert(3, " ");
        //    lcTypeUnite = gaAdresse[6];
        //    TypeUnite tu = new TypeUnite();
        //    if (!TypeUniteDic.TryGetValue(lcTypeUnite, out tu) )
        //    {
        //        lcTypeUnite = "01";
        //        tu = TypeUniteDic[lcTypeUnite];
        //    }

        //    longTypeLien = gaAdresse[8].Length;
        //    if (longTypeLien > 0) dernierCarTypeLien = gaAdresse[8].Substring(longTypeLien - 1, 1);
        //    else dernierCarTypeLien = "";

        //    lcAdresse = gaAdresse[0] + gaAdresse[2];
        //    lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[1] + gaAdresse[3]) ? "" : "-" + gaAdresse[1] + gaAdresse[3]);
        //    lcAdresse = lcAdresse + (string.IsNullOrEmpty(lcAdresse) ? "" : " ");


        //    if (String.Compare(tcLangue, "F") == 0)
        //    {
        //        lcAdresse = lcAdresse + (string.IsNullOrEmpty(gaAdresse[7]) ? "" : gaAdresse[7] + " ");
        //        lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[8]) ? "" : gaAdresse[8] + (String.Compare(dernierCarTypeLien, "'") == 0 ? "" : " ")) + gaAdresse[9];
        //    }
        //    else
        //    {
        //        lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[8]) ? "" : gaAdresse[8] + ((String.Compare(dernierCarTypeLien, "'") == 0) ? "" : " "));
        //        lcAdresse = lcAdresse + gaAdresse[9] + (string.IsNullOrEmpty(gaAdresse[7]) ? "" : gaAdresse[7] + " ");
        //    }

        //    lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[4]) ? "" : " " + ((String.Compare(tcLangue, "F") == 0) ? tu.CF_Descr_Abreg.Trim() : tu.US_Descr_Abreg.Trim())) + " " + gaAdresse[4];
        //    lcAdresse = lcAdresse + (String.IsNullOrEmpty(gaAdresse[5]) ? "" : "-" + gaAdresse[5]);

        //    lcAdresse = lcAdresse.Trim() + (string.IsNullOrEmpty(tcSeparateur) ? " " : tcSeparateur) + gaAdresse[10] + (String.IsNullOrEmpty(gaAdresse[11]) ? "" : " " + gaAdresse[11]);
        //    lcAdresse = lcAdresse + (string.IsNullOrEmpty(gaAdresse[12]) ? "" : " " + gaAdresse[12]);
        //    return lcAdresse.Trim();

        //}
    }
}
