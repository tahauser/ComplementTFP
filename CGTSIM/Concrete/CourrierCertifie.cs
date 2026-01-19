using CGTSIM.Abstraite;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CGTSIM.Concrete
{
    public class CourrierCertifie:ICourrierCertifie
    {

        public DataTable CreerDataTableApartirFichierTxt(HashSet<string> _numerosDossiers)
        {
            DataTable _dtDossier = new DataTable();
            _dtDossier.Columns.Add("No_dossier");
            foreach (string line in _numerosDossiers)
            {
                DataRow drDossier = _dtDossier.NewRow();
                drDossier[0] = Regex.Replace(line, "[^0-9]", "");
                _dtDossier.Rows.Add(drDossier);
            }
            return _dtDossier;
        }

        public List<string> TransformerDataTableEnListeGenerique(DataTable dtListeCourrierCertifie)
        {
            return (from DataRow dr in dtListeCourrierCertifie.Rows
                    select new CGTSIM.Entite.CourrierCertifie()
                    {
                        Disposition = dr["Disposition"].ToString(),
                        Date_Ndoss_Netape = dr["Date_Ndoss_Netape"].ToString(),
                        Filler1 = dr["Filler1"].ToString(),
                        Filler2 = dr["Filler2"].ToString(),
                        Prenom_Proprio = dr["Prenom_Proprio"].ToString(),
                        Nom_Proprio = dr["Nom_Proprio"].ToString(),
                        Filler3 = dr["Filler3"].ToString(),
                        PrenomNom_Coproprio = dr["PrenomNom_Coproprio"].ToString(),
                        AuSoinDe = dr["AuSoinDe"].ToString(),
                        Adresse = dr["Adresse"].ToString(),
                        Filler4 = dr["Filler4"].ToString(),
                        Ville = dr["Ville"].ToString(),
                        Province = dr["Province"].ToString(),
                        CodePostal = dr["CodePostal"].ToString(),
                        Pays = dr["Pays"].ToString(),
                        Filler5 = dr["Filler5"].ToString(),
                        Filler6 = dr["Filler6"].ToString(),
                        Filler7 = dr["Filler7"].ToString(),
                        Poid = dr["Poid"].ToString(),

                    }.ToString()).ToList();
        }

        public void CopierListDossierSurDisque(List<string> listdossier, string pathDirectory, string fileName)
        {
            if (listdossier != null && listdossier.Count > 0)
            {
                try
                {
                    File.WriteAllLines(pathDirectory + "\\" + fileName, listdossier, Encoding.ASCII);
                }
                catch (DirectoryNotFoundException )
                {
                    MessageBox.Show("Dossier de destination introuvable", "Courrier certifié", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Courrier certifié", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
