using CGTSIM.Abstraite;
using CGTSIM.Entite;
using CustomLibrary;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGTSIM.Concrete
{
    public class ExtractionRole:IExtractionRole
    {
        private Dictionary<string, Generique> GeneriqueDic;
        private Dictionary<string, CodeLien> CodeLienDic;
        private Dictionary<string, DepotRole> depotRoleDic;

        public ExtractionRole()
        {
            GeneriqueDic = RetournerDicCodeVoieGenerique();
            CodeLienDic = RetournerDicCodeLien();
        }

        public Dictionary<string, Generique> RetournerDicCodeVoieGenerique()
        {

            Dictionary<string, Generique> resultat = new Dictionary<string, Generique>();
            SqlCommand sql = new SqlCommand();

            sql.Connection = Connection.ConnectApplication.CreateConnection(false);
            sql.Connection.Open();

            sql.CommandText = "SELECT Code, Nom,  MamRot, Abreviation FROM Generiques ";

            SqlDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                Generique obj = new Generique();
                obj.Code = reader["Code"].ToString();
                obj.Nom = reader["Nom"].ToString();
                obj.MamRot = reader["MamRot"].ToString();
                obj.Abreviation = reader["Abreviation"].ToString();
                resultat.Add(obj.MamRot.Trim(), obj);
            }
            sql.Connection.Close();
            sql.Dispose();

            return resultat;

        }

        public Dictionary<string, CodeLien> RetournerDicCodeLien()
        {

            Dictionary<string, CodeLien> resultat = new Dictionary<string, CodeLien>();
            SqlCommand sql = new SqlCommand();

            sql.Connection = Connection.ConnectApplication.CreateConnection(false);
            sql.Connection.Open();

            sql.CommandText = "SELECT Code, Nom, MamRot FROM CodeLiens ";

            SqlDataReader reader = sql.ExecuteReader();
            while (reader.Read())
            {
                CodeLien obj = new CodeLien();
                obj.Code = reader["Code"].ToString();
                obj.Nom = reader["Nom"].ToString();
                obj.MamRot = reader["MamRot"].ToString();
                resultat.Add(obj.MamRot.Trim(), obj);
            }
            sql.Connection.Close();
            sql.Dispose();

            return resultat;

        }

        public System.Data.DataTable ConstruireDataTable(Dictionary<string, DepotRole> depotRoleDic, ref System.Data.DataTable dataTable)
        {

            dataTable = new System.Data.DataTable();
            dataTable.Columns.Add("Matricule");
            dataTable.Columns.Add("Adresse");
            dataTable.Columns.Add("Proprietaire");
            foreach (var obj in depotRoleDic)
            {
                var row = dataTable.NewRow();
                row["Matricule"] = obj.Value.Matricule;
                row["Adresse"] = obj.Value.Adresse;
                row["Proprietaire"] = obj.Value.Proprio;
                dataTable.Rows.Add(row);


            }
            return dataTable;
        }

        public Dictionary<string, DepotRole> TraiterFichierRole(string lcRoleFile)
        {
            string lcString, chaineDeRemplacement;
            string lcAdresse, lcMatricule, lcProprio, lcUnite, lcCode, lcLien, lcVille;
            lcAdresse = lcMatricule = lcProprio = lcUnite = lcCode = lcLien = chaineDeRemplacement = "";
            Generique gen = null;
            CodeLien codeLien = null;
            DepotRole depotRole = null;

            string NomfichierSansExtention = Path.GetFileNameWithoutExtension(lcRoleFile);
            //pathDirectory = Path.GetDirectoryName(lcRoleFile);
            lcVille = NomfichierSansExtention.Substring(2, 5);
            //Dictionary<string, DepotRole> depotRoleDic = new Dictionary<string, DepotRole>();
            depotRoleDic = new Dictionary<string, DepotRole>();

            var fileStream = new FileStream(lcRoleFile, FileMode.Open, FileAccess.Read);

            WaitWindow.Set("Extraction des données du role de Harwood");
            using (var streamReader = new StreamReader(fileStream, Encoding.UTF8))
            {
                string line;

                while ((line = streamReader.ReadLine()) != null)
                {
                    //1. Reconstituer l'adresse civique de l'unité d'évaluation
                    //2. Reconstituer le matricule
                    //3. Reconstituer le proprietaire principal
                    lcString = line.Trim();
                    if (lcString.Trim().StartsWith("<RLUEx>"))
                    {
                        lcAdresse = "";
                        lcMatricule = "";

                    }
                    else
                        if (lcString.Trim().StartsWith("<RL0101Ax>"))
                        {
                            int i = lcString.Trim().IndexOf("</");
                            lcAdresse = lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10) + " ";
                        }
                        else
                            if (lcString.Trim().StartsWith("<RL0101Bx>"))
                            {
                                int i = lcString.Trim().IndexOf("</");
                                lcAdresse = lcAdresse.Trim() + lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10);
                            }
                            else
                                if (lcString.Trim().StartsWith("<RL0101Ex>"))
                                {
                                    lcCode = lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10);

                                    if (GeneriqueDic.TryGetValue(lcCode, out gen))
                                    {
                                        lcCode = gen.Nom.Trim();
                                        lcAdresse = lcAdresse + lcCode.Trim() + " ";
                                    }


                                }
                                else
                                    if (lcString.Trim().StartsWith("<RL0101Fx>"))
                                    {
                                        lcLien = lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10);

                                        if (CodeLienDic.TryGetValue(lcLien, out codeLien))
                                        {
                                            lcLien = codeLien.Nom.Trim();
                                            string dernierChar = lcLien.Trim().Substring(lcLien.Trim().Length - 1, 1);
                                            lcAdresse = lcAdresse + lcLien.Trim() + (String.Compare(dernierChar, "'") == 0 ? "" : " ");
                                        }


                                    }
                                    else
                                        if (lcString.Trim().StartsWith("<RL0101Gx>"))
                                        {
                                            lcAdresse = lcAdresse + lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10) + " ";
                                        }
                                        else
                                            if (lcString.Trim().StartsWith("<RL0101Hx>"))
                                            {
                                                lcAdresse = lcAdresse + lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10) + " ";
                                            }
                                            else
                                                if (lcString.Trim().StartsWith("<RL0101Ix>"))
                                                {
                                                    lcAdresse = lcAdresse + lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10);
                                                }
                                                else
                                                    if (lcString.Trim().StartsWith("<RL0101Jx>"))
                                                    {
                                                        lcAdresse = lcAdresse + lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10);
                                                    }
                                                    else
                                                        if (lcString.Trim().StartsWith("<RL0104A>"))
                                                        {
                                                            lcMatricule = lcString.Trim().Substring(9, lcString.Trim().IndexOf("</") - 9);
                                                        }
                                                        else
                                                            if (lcString.Trim().StartsWith("<RL0104B>"))
                                                            {
                                                                lcMatricule = lcMatricule + lcString.Trim().Substring(9, lcString.Trim().IndexOf("</") - 9);
                                                            }
                                                            else
                                                                if (lcString.Trim().StartsWith("<RL0104C>"))
                                                                {
                                                                    lcMatricule = lcMatricule + lcString.Trim().Substring(9, lcString.Trim().IndexOf("</") - 9) + "00000000";
                                                                }
                                                                else
                                                                    if (lcString.Trim().StartsWith("<RL0104E>"))
                                                                    {
                                                                        chaineDeRemplacement = lcString.Trim().Substring(9, lcString.Trim().IndexOf("</") - 9);
                                                                        lcMatricule = lcMatricule.Remove(10, 3);
                                                                        lcMatricule = lcMatricule.Insert(10, chaineDeRemplacement);
                                                                        //lcMatricule = lcMatricule + lcString.Trim().Substring(9, lcString.Trim().IndexOf("</") - 9) + "00000000";
                                                                    }
                                                                    else
                                                                        if (lcString.Trim().StartsWith("<RL0104F>"))
                                                                        {
                                                                            chaineDeRemplacement = lcString.Trim().Substring(9, lcString.Trim().IndexOf("</") - 9);
                                                                            lcMatricule = lcMatricule.Remove(13, 4);
                                                                            lcMatricule = lcMatricule.Insert(13, chaineDeRemplacement);
                                                                            //lcMatricule = lcMatricule + lcString.Trim().Substring(9, lcString.Trim().IndexOf("</") - 9) + "00000000";
                                                                        }
                                                                        else
                                                                            if (lcString.Trim().StartsWith("</RL0104>"))
                                                                            {
                                                                                lcMatricule = (lcVille + lcMatricule).PadRight(23, '0');
                                                                                depotRole = new DepotRole()
                                                                                {
                                                                                    Matricule = lcMatricule,
                                                                                    Adresse = lcAdresse,
                                                                                    Proprio = ""
                                                                                };
                                                                            }
                                                                            else
                                                                                if (lcString.Trim().StartsWith("<RL0201Ax>"))
                                                                                {
                                                                                    lcProprio = lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10);
                                                                                }
                                                                                else
                                                                                    if (lcString.Trim().StartsWith("<RL0201Bx>"))
                                                                                    {
                                                                                        lcProprio = lcString.Trim().Substring(10, lcString.Trim().IndexOf("</") - 10) + " " + lcProprio;
                                                                                    }
                                                                                    else
                                                                                        if (lcString.Trim().StartsWith("</RL0201x>"))
                                                                                        {
                                                                                            if (String.IsNullOrEmpty(depotRole.Proprio))
                                                                                            {
                                                                                                depotRole.Proprio = lcProprio;

                                                                                                if (!depotRoleDic.ContainsKey(depotRole.Matricule))
                                                                                                {
                                                                                                    depotRoleDic.Add(depotRole.Matricule, depotRole);
                                                                                                }
                                                                                            }

                                                                                        }


                }
            }
            WaitWindow.Clear();

            return depotRoleDic;
        }
    }
}
